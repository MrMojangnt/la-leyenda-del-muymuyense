using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Tilemaps;




public class SistemaTormentaElectrica : MonoBehaviour
{
    //objetivo alrededor del cual caeran los rayos
    public Transform objectivoCentral;
    public LayerMask capaObjetivosDanables;
    public LayerMask capaAtractoresRayos; //como los arboles o metales
    public LayerMask capaTechosRefugio; // Zona cubierta donde no caen rayos

    //area y seleccion de objetivo
    [Min(2f)] public float radioAparicion = 14f;
    [Min(0.5f)] public float distanciaMinimaAlJugador = 3f;
    [Min(1f)] public float distanciaMinimaEntreRayos = 3f;
    [Range(0f, 1f)] public float probabilidadAtraccion = 0.45f;
    [Min(1f)] public float radioBusquedaAtractores = 4f;  

    //escalan con la categoria los tiempos
    public float intervaloMinBase = 4f;    public float intervaloMaxBase = 9f;
    public float TiempoAvisoBase = 1.4f;

    // prefabs visuales opcionales
    public GameObject prefabAvisoSuelo;
    public GameObject prefabEfectoRayo;
    public GameObject prefabSueloQuemado;
    public GameObject prefabFuego;

    //impacto, dano y fuego
    [Min(0.5f)] public float radioImpactoBase = 2.2f;
    public float danoBase = 25f;
    [Range(0.1f, 1f)] public float danoMinimoEnBorde = 0.35f;
    public float fuerzaEmpuje = 8f; 
    [Range(0f, 1f)] public float probabilidadFuegoBase = 0.6f;
    [Range(0f, 1f)] public float reduccionFuegoPorLluvia = 0.5f;

    //arcos electricos (cat3 o mas) y trueno
    [Min(1f)] public float radioSaltoArco = 4.5f;
    [Range(0.1f, 1f)] public float multiplicadorDanoArco = 0.5f;
    public float retardoTruenoMin = 0.2f;
    public float retardoTruenoMax = 1.6f;

    //estadustuccas de sesion para sololectura
    public int incendiosIniciados = 0;
    public int entidadesAlcanzadas = 0;
    


    //estado actual, solo para lectura
    public bool tormentaActiva = false;
    public float tiempoParaSiguienteRayo;
    public int rayosCaidosEnEstaTormenta = 0;

    // evento base
    public event Action<Vector2, float>OnAvisoRayo;

    public event Action<Vector2, float, bool> OnImpactoRayo;
    public event Action<Collider2D, float> OnEntidadGolpeada;
    public event Action OnRelampagoVisual;
    public event Action<Vector2, Vector2> OnArcoElectrico; // de origen al destino
    public event Action<float> OnTruenoSonoro;

    protected List<Vector2> historialImpactos = new List<Vector2>();
    protected const int MAX_HISTORIAL_IMPACTOS = 10;


    // sincronizacion con director clima
    public bool sincronizarClimaCadaFrame = true;
    public bool forzarActivarEnTormentaPorNombre = true;

    // limites del mapa

    public Tilemap tilemapLimitesMapa;
    [Range(0.2f, 1f)] public float margenInteriorMapa = 0.9f;
    public bool clampearPuntoFinalMapa= true;

    public bool rayosEnTodoElMapa = true;


    private Bounds limitesMundoMapa;
    private bool tieneLimitesMapa = false;


    private bool PerfilPermiteRayos(PerfilClima perfil)
    {
        if (perfil == null) return false;
        if (perfil.puedegenerarRayos) return true;

        if (forzarActivarEnTormentaPorNombre)
        {
            string nombre = perfil.name.ToLowerInvariant();
            if ( nombre.Contains("tormenta") || nombre.Contains("electric" )  || nombre.Contains("huracan"))
                return true;
        }
        return false;
    }

    public void SincronizarLimitesMapa()
{
    if (tilemapLimitesMapa == null) return;

    tilemapLimitesMapa.CompressBounds();

    if (tilemapLimitesMapa.TryGetComponent(out TilemapRenderer renderer) && renderer.bounds.size.sqrMagnitude > 0.01f)
    {
        limitesMundoMapa = renderer.bounds;
        tieneLimitesMapa = true;
        return;
    }

    BoundsInt celdas = tilemapLimitesMapa.cellBounds;
    Grid grid = tilemapLimitesMapa.layoutGrid;
    if (grid != null && celdas.size != Vector3Int.zero)
    {
        Vector3 minMundo = tilemapLimitesMapa.CellToWorld(celdas.min);
        Vector3 maxMundo = tilemapLimitesMapa.CellToWorld(celdas.max + Vector3Int.one);
        Vector3 centro = (minMundo + maxMundo) * 0.5f;
        Vector3 tamano = new Vector3(
            Mathf.Abs(maxMundo.x - minMundo.x),
            Mathf.Abs(maxMundo.y - minMundo.y),
            1f
        );
        limitesMundoMapa = new Bounds(centro, tamano);
        tieneLimitesMapa = true;
    }
}

private Vector2 ClampearDentroDelMapa(Vector2 punto)
{
    if (!tieneLimitesMapa) return punto;

    float medioX = limitesMundoMapa.extents.x * margenInteriorMapa;
    float medioY = limitesMundoMapa.extents.y * margenInteriorMapa;

    return new Vector2(
        Mathf.Clamp(punto.x, limitesMundoMapa.center.x - medioX, limitesMundoMapa.center.x + medioX),
        Mathf.Clamp(punto.y, limitesMundoMapa.center.y - medioY, limitesMundoMapa.center.y + medioY)
    );
}

protected bool IntentarCalcularPuntoDeImpacto(out Vector2 puntoElegido)
{
    Vector2 centro = objectivoCentral != null ? (Vector2)objectivoCentral.position : Vector2.zero;
    puntoElegido = centro;

    float medioX = tieneLimitesMapa ? limitesMundoMapa.extents.x * margenInteriorMapa : radioAparicion;
    float medioY = tieneLimitesMapa ? limitesMundoMapa.extents.y * margenInteriorMapa : radioAparicion;
    Vector2 centroMapa = tieneLimitesMapa ? (Vector2)limitesMundoMapa.center : centro;

    for (int intento = 0; intento < 20; intento++)
    {
        Vector2 candidato = (rayosEnTodoElMapa && tieneLimitesMapa)
            ? new Vector2(
                UnityEngine.Random.Range(centroMapa.x - medioX, centroMapa.x + medioX),
                UnityEngine.Random.Range(centroMapa.y - medioY, centroMapa.y + medioY)
            )
            : centro + (UnityEngine.Random.insideUnitCircle * radioAparicion);

        if (!rayosEnTodoElMapa && Vector2.Distance(candidato, centro) < distanciaMinimaAlJugador)
            continue;

        if (clampearPuntoFinalMapa)
            candidato = ClampearDentroDelMapa(candidato);

        if (capaTechosRefugio.value != 0 && Physics2D.OverlapPoint(candidato, capaTechosRefugio) != null)
            continue;

        if (EstaMuyCercaDeImpactoReciente(candidato))
            continue;

        if (capaAtractoresRayos.value != 0 && UnityEngine.Random.value <= probabilidadAtraccion)
        {
            Collider2D atractor = Physics2D.OverlapCircle(candidato, radioBusquedaAtractores, capaAtractoresRayos);
            if (atractor != null)
                candidato = clampearPuntoFinalMapa ? ClampearDentroDelMapa(atractor.transform.position) : (Vector2)atractor.transform.position;
        }

        puntoElegido = candidato;
        return true;
    }

    if (tieneLimitesMapa)
    {
        puntoElegido = new Vector2(
            UnityEngine.Random.Range(centroMapa.x - medioX * 0.7f, centroMapa.x + medioX * 0.7f),
            UnityEngine.Random.Range(centroMapa.y - medioY * 0.7f, centroMapa.y + medioY * 0.7f)
        );
        return true;
    }

    return false;
}




    private void Start()
    {

        SincronizarLimitesMapa();

        if (DirectorClima.Instancia != null)
        {
            DirectorClima.Instancia.OnCambioClima += EvaluarClima;
            EvaluarClima(DirectorClima.Instancia.climaActual);
        }
        else
        {
            Debug.LogWarning("[SistemaTormentaElectrica] No se encontro DirectorClima en la escena.");
        }
    }

    private void OnDestroy()
    {
        if (DirectorClima.Instancia != null)
        {
            DirectorClima.Instancia.OnCambioClima -= EvaluarClima;
        }
    }

    private void Update()
    {
        if (DirectorClima.Instancia != null && DirectorClima.Instancia.climaPausado) return;

        if (sincronizarClimaCadaFrame && DirectorClima.Instancia != null)
        {
            EvaluarClima(DirectorClima.Instancia.climaActual);
        }


        if (!tormentaActiva || objectivoCentral == null) return;
        if (DirectorClima.Instancia != null && DirectorClima.Instancia.climaPausado) return;

        tiempoParaSiguienteRayo -= Time.deltaTime;

        if (tiempoParaSiguienteRayo <= 0f)
        {
            if (IntentarCalcularPuntoDeImpacto(out Vector2 puntoObjetivo))
            {
                IniciarSecuenciaRayo(puntoObjetivo);
            }
            ProgramarSiguienteRayo();
        }
    }

    private void EvaluarClima(PerfilClima perfil)
    {

        bool debeActivarse = PerfilPermiteRayos(perfil);

        if (debeActivarse && !tormentaActiva)
        {
            tormentaActiva = true;
            rayosCaidosEnEstaTormenta = 0;
            historialImpactos.Clear();
            ProgramarSiguienteRayo();
            Debug.Log($"[TormentaElectrica] Iniciada ({perfil.categoria})."); 
        }

        else if(!debeActivarse && tormentaActiva)
        {
            tormentaActiva = false;
            Debug.Log($"[TormentaElectrica] Finalizada. Rayos registrados: {rayosCaidosEnEstaTormenta}");
        }
    }

    protected float ObtenerMultiplicadorCategoria()
    {
        if (DirectorClima.Instancia == null || DirectorClima.Instancia.climaActual == null)
            return 1f;
        int nivel = (int)DirectorClima.Instancia.climaActual.categoria;
        return 1f + Mathf.Max(0, nivel -1) * 0.3f;
    }

    protected void ProgramarSiguienteRayo()
    {
        float mult = ObtenerMultiplicadorCategoria();
        float min = Mathf.Max(0.25f, (intervaloMinBase * 0.5f) / mult);
        float max = Math.Max(min + 0.35f, (intervaloMaxBase * 0.5f)/ mult);
        tiempoParaSiguienteRayo = UnityEngine.Random.Range(min, max);
    }

    private bool EstaMuyCercaDeImpactoReciente(Vector2 candidato)
    {
        foreach (Vector2 pos in historialImpactos)
        {
            if (Vector2.Distance(candidato, pos) < distanciaMinimaEntreRayos)
                return true; 
        }
        return false;
    }

    protected void RegistrarImpactoHistorial(Vector2 posicion)
    {
        historialImpactos.Add(posicion);
        if (historialImpactos.Count > MAX_HISTORIAL_IMPACTOS)
        {
            historialImpactos.RemoveAt(0);
        }
    }
    
    protected virtual void IniciarSecuenciaRayo(Vector2 posicion)
    {
        StartCoroutine(SecuenciaRayo(posicion));
    }

    public void ForzarRayoEnPosicion(Vector2 posicion)
    {
        StartCoroutine(SecuenciaRayo(posicion));
    }

    private IEnumerator SecuenciaRayo(Vector2 posicion)
    {
        float mult = ObtenerMultiplicadorCategoria();
        float tiempoAviso = Mathf.Max(0.35f, TiempoAvisoBase / mult);
        float radioImpacto = radioImpactoBase * (1f + (mult - 1f) * 0.4f);

        //aviso previo en el suelo
        GameObject instanciaAviso = null;
        if (prefabAvisoSuelo != null)
        {
            instanciaAviso = Instantiate(prefabAvisoSuelo, posicion, Quaternion.identity);
            instanciaAviso.transform.localScale = Vector3.one * (radioImpacto * 2f);
        }

        GameObject marcadorAviso = null;
        if (prefabAvisoSuelo == null)
        {
            marcadorAviso = MarcadorVisualEntorno.Crear(
                posicion,
                Vector2.one * (radioImpacto * 2f),
                new Color(1f, 0.9f, 0.2f, 0.28f),
                duracion: tiempoAviso,
                sortingOrder: 1,
                desvanecer: false
            );
        }

        OnAvisoRayo?.Invoke(posicion, tiempoAviso);
        yield return new WaitForSeconds(tiempoAviso);

        if(instanciaAviso != null)
        {
            Destroy(instanciaAviso);
        }
        
        // impacto real
        EjecutarImpacto(posicion, radioImpacto, mult);

    }

    protected virtual void EjecutarImpacto(Vector2 posicion, float radio, float multCategoria)
    {
        rayosCaidosEnEstaTormenta++;
        RegistrarImpactoHistorial(posicion);

        if (prefabEfectoRayo != null)
        {
            GameObject vfx = Instantiate(prefabEfectoRayo, posicion, Quaternion.identity);
            Destroy(vfx, 1.5f);
        }

        MarcadorVisualEntorno.Crear(
            posicion,
            new Vector2(radio * 0.9f, radio * 0.9f),
            new Color(0.95f, 1f, 0.25f, 0.85f),
            duracion: 0.45f,
            sortingOrder: 6,
            desvanecer: true
        );

        if (prefabSueloQuemado != null)
        {
            Instantiate(prefabSueloQuemado, posicion, Quaternion.identity);
        }

        MarcadorVisualEntorno.Crear(
            posicion,
            new Vector2(radio * 1.1f, radio * 1.1f),
            new Color(0.12f, 0.12f, 0.16f, 0.7f),
            duracion: 10f,
            sortingOrder: 1,
            desvanecer: true
        );

        //probabilidad de fieho afect por la lluvia
        float lluviaActual = DirectorClima.Instancia != null ? DirectorClima.Instancia.intensidadLluviaActual : 0f;
        float probFuegoFinal = Mathf.Clamp01(probabilidadFuegoBase - (lluviaActual * reduccionFuegoPorLluvia));
        bool generoFuego = UnityEngine.Random.value <= probFuegoFinal;

        if (generoFuego)
        {
            if (prefabFuego != null)
            {
                Instantiate(prefabFuego, posicion, Quaternion.identity);
            }
            else
            {
                MarcadorVisualEntorno.Crear(
                    posicion,
                    new Vector2(radio * 0.85f, radio * 0.85f),
                    new Color(1f, 0.32f, 0.05f, 0.75f),
                    duracion: 6f,
                    sortingOrder: 4,
                    desvanecer: true
                );
            }
        }

        // danio con caida por distancia y empuje fisico
        float danoMaximo = danoBase * multCategoria;
        Collider2D[] afectados = Physics2D.OverlapCircleAll(posicion, radio, capaObjetivosDanables);

        foreach (Collider2D col in afectados)
        {
            if (col == null) continue;

            float dist = Vector2.Distance(posicion, col.transform.position);
            float factorCercania = 1f - Mathf.Clamp01(dist / radio);
            float danoFinal = danoMaximo * Mathf.Lerp(danoMinimoEnBorde, 1f, factorCercania);

            Rigidbody2D rb = col.attachedRigidbody;
            if (rb != null)
            {
                Vector2 dirEmpuje = ((Vector2)col.transform.position - posicion).normalized;
                if (dirEmpuje == Vector2.zero) dirEmpuje = Vector2.up;
                rb.AddForce(dirEmpuje * fuerzaEmpuje * factorCercania, ForceMode2D.Impulse);

            }
            OnEntidadGolpeada?.Invoke(col, danoFinal);
        }

        Debug.Log($"[TormentaElectrica] rayo! Pos: {posicion} | Radio: {radio:F1} | Fuego: {generoFuego} | afectados: {afectados.Length}");

        OnRelampagoVisual?.Invoke();
        OnImpactoRayo?.Invoke(posicion, radio, generoFuego);

        if (generoFuego) incendiosIniciados++;
        entidadesAlcanzadas += afectados.Length;

        EvaluarArcoSecundario(posicion, afectados, danoMaximo);
        StartCoroutine(EmitirTruenoConRetardo(posicion));
    }

    private void EvaluarArcoSecundario(Vector2 origen, Collider2D[] yaAfectados, float danoBaseImpacto)
    {
        if (DirectorClima.Instancia == null || DirectorClima. Instancia.climaActual == null) return;
        if ((int)DirectorClima.Instancia.climaActual.categoria < 3) return;

        Collider2D[] cercanos = Physics2D. OverlapCircleAll(origen, radioSaltoArco, capaObjetivosDanables);
        foreach (Collider2D candidato in cercanos)
        {
            if (candidato == null) continue;
            if (Array.IndexOf(yaAfectados, candidato) >= 0) continue;

            float danoArco = danoBaseImpacto * multiplicadorDanoArco;
            OnArcoElectrico?.Invoke(origen, candidato.transform.position);
            OnEntidadGolpeada?.Invoke(candidato, danoArco);
            entidadesAlcanzadas++;
            break; 
        }

    }

    private IEnumerator EmitirTruenoConRetardo(Vector2 posicionImpacto)
    {
        float distancia = objectivoCentral != null
            ? Vector2.Distance(objectivoCentral.position, posicionImpacto)
            : 0f;

        float factorDistancia = Mathf.Clamp01(distancia / radioAparicion);
        float retardo = Mathf.Lerp(retardoTruenoMin, retardoTruenoMax, factorDistancia);
        float intensidadSonido = 1f - (factorDistancia * 0.5f);

        yield return new WaitForSeconds(retardo);
        OnTruenoSonoro?.Invoke(intensidadSonido);
    }
    public void DetenerTormentaDeEmergencia()
    {
        tormentaActiva = false;
        StopAllCoroutines();
        Debug.Log("[TormentaElectrica] Detencion de emergencia aplicada");
    }




    private void OnDrawGizmosSelected()
    {
        if (objectivoCentral == null) return;

        Gizmos.color = new Color(1f, 0.9f, 0.2f, 0.35f);
        Gizmos.DrawWireSphere(objectivoCentral.position, distanciaMinimaAlJugador);

        Gizmos.color = new Color(0.2f, 0.8f, 1f, 0.4f);
        Gizmos.DrawWireSphere(objectivoCentral.position, radioAparicion);

        Gizmos.color = Color.red;
        foreach (Vector2 pos in historialImpactos)
        {
            Gizmos.DrawWireSphere(pos, radioImpactoBase);
        }
    }
}



