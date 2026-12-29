using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;


public enum EstadoFuego
{
    Iniciando,
    Activo,
    Intenso,
    Extinguiendose
}

public enum TipoFuego
{
    Normal,
    Infernal
}

public enum TipoCombustible
{
    Pasto,
    Madera,
    Azufre
}

[Serializable]
public class NodoFuego
{
    public int id;
    public Vector2 posicion; 
    public float intensidad; // 0 a 1
    public float combustibleActual; // segunds aproximandos de vida restante
    public float combustibleMaximo;
    public float tiempoVivo;
    public float temporizadorPropagacion;
    public float temporizadorDano;
    public EstadoFuego estado;
    public GameObject objetoVisual;

    public TipoFuego tipoFuego;
    public TipoCombustible tipoCombustible;
    public float resistenciaLluvia;
    public float mutltiplicadorConsumo;
    public float temportizadorCorrupcion;

    public float temporizadorBrasas;
    public float temporizadorCalor; 
    public bool yaExploto; 

    public NodoFuego(
        int id,
        Vector2 posicion,
        float combustibleInicial,
        float intensidadInicial,
        TipoFuego tipoFuego = TipoFuego.Normal,
        TipoCombustible tipoCombustible = TipoCombustible.Pasto)
    
    {
        
        this.id = id;
        this.posicion = posicion;
        this.combustibleMaximo = Mathf.Max(1f, combustibleInicial);
        this.combustibleActual = this.combustibleMaximo;
        this.intensidad = Mathf.Clamp01(intensidadInicial);
        this.tiempoVivo = 0f;
        this.temporizadorPropagacion = 0f;
        this.temporizadorDano = 0f;
        this.estado = EstadoFuego.Iniciando;
        this.objetoVisual = null;

        this.tipoFuego = tipoFuego;
        this.tipoCombustible = tipoCombustible;
        this.resistenciaLluvia = 0f;
        this.mutltiplicadorConsumo = 1f;
        this.temportizadorCorrupcion = 0f;

        this.temporizadorBrasas = 0f;
        this.temporizadorCalor = 0f;
        this.yaExploto = false;
    }

}

public class SistemaFuego : MonoBehaviour
{   
    public static SistemaFuego Instancia {get; private set; }

    //referencias de sistemas

    public SistemaTormentaElectrica sistemaTormenta;

    public Transform oyenteAudio; // si queda vacio este usara lacam principal
    public AudioSource fuenteAudioNormal;
    public AudioSource fuenteAudioInfernal;

    //prefabsvisuales, ests son  opcionales
    public GameObject prefabLlama;
    public GameObject prefabSueloQuemado;

    public GameObject prefabLlamaInfernal;

    public GameObject prefabBrasa;
    public GameObject prefabExplosion;

    public GameObject prefabVapor;

    //limites y rejila espacial
    [Min(5)] public int maxNodosActivos = 80;
    [Min(0.5f)] public float tamanoCelda = 1.5f;
    [Min(0.5f)] public float distanciaMinimaEntreFuegos = 1.2f;

    // cicol de vida y combustib
    [Min(2f)] public float combustibleBaseMin = 12f;
    [Min(4f)] public float combustibleBaseMax = 24f;
    [Min(0.1f)] public float tasaConsumoBase = 1f;
    [Min(0.1f)] public float velocidadCrecimiento = 0.45f;
    [Min(0.1f)] public float multiplicadorConsumoLluvia = 3.5f; 

    //humedad del terreno para cuando sea tormenta seca o humeda
    [Range(0f, 1f)] public float humedadTerreno = 0.1f;
    [Min(0.01f)] public float tasaHumectacionLluvia = 0.25f;
    [Min(0.005f)] public float tasaSecadoViento = 0.015f;
    [Range(0.5f, 1f)] public float umbralHumedadBloqueo = 0.85f;
    [Min(0.005f)] public float tasaSecadoSol = 0.04f;

     //fuego infernal, este es eterno  
    [Min(1f)] public float radioCorrupcionInfernal = 3.5f;
    [Min(0.5f)] public float intervaloCorrupcion = 2.5f;
    [Range(0f,1f)] public float probabilidadCorrupcion = 0.35f;

    //capas de interaccion fisica
    public LayerMask capaInflamable;
    public LayerMask capaCortafuegos; // cpmo agua, puedra o muros
    public LayerMask capaEntidades;
    public LayerMask capaEstructuras;

    //propag direccional 
    [Min(0.5f)] public float intervaloPropagacionBase = 2.2f;
    [Min(0.5f)] public float  distanciaPropagacion = 1.8f;
    [Range(0f, 1f)] public float probabilidadPropagacionBase = 0.45f;
    [Range(0f, 1f)] public float influenciaVientoPropagacion = 0.65f;
    [Range(0.1f, 1f)] public float umbralIntensidadPropagacion = 0.45f;


    //danio termico continuo
     public float intervaloDano = 0.5f;
     public float radioDanosBase = 1.3f;
     public float danoentidadesBase= 8f;
     public float danoEstructurasBase = 5f;
     public float multiplicadorDanoinfernal = 2.0f;

    // el aura q emite el calor  y el humo

    [Min(1f)] public float radioAuraCalor = 3.8f;
    [Min(0.2f)] public float intervaloAuraCalor = 1.0f;
    [Range(0.2f, 1f)] public float umbralIntensidadAura = 0.65f;
    [Min(0.1f)] public float desgasteCalorBase = 2.5f;

    //brasas voladoras, estas saltan con viento fuerte
    [Min(1f)] public float umbralVientoBrasas = 6f;
    [Min(1f)] public float intervaloBrasasBase = 4.0f;
    [Min(1f)] public float alcanceMinBrasa = 3.0f;
    [Min(2f)] public float alcanceMaxBrasa = 6.5f;
    [Range(0f, 1f)] public float probabilidadIgnicionBrasa = 0.45f;

    // reaccion explosiva
    [Min(1f)] public float radioExplosionAzufre = 3.2f;
    [Min(5f)] public float danoExplosionAzufre = 25f;
    [Min(1)] public int fuegosSecundariosExplosion = 3;

    //extincion con agua normal para el fuego no infernal
    [Min(1f)] public float reduccionCombustibleAgua = 10f;
    [Range(0.1f, 1f)] public float reduccionIntensidadAgua = 0.45f;
    [Min(0.01f)] public float bonusHumedadPorAgua = 0.06f;
    [Min(0.5f)] public float tiempoVidaVapor = 2.0f;

    //audio ambiengzl por proximidad
    [Min(2f)] public float radioAudicionFuego = 14f;
    [Min(0.5f)] public float velocidadSuavizadoAudio = 4f;
    [Range(0f, 1f)] public float volumenMaximoNormal = 0.85f;
    [Range(0f, 1f)] public float volumenMaximoInfernal = 0.95f;
    [Range(0.5f, 1.5f)] public float pitchMinimoFuego = 0.85f;
    [Range(0.5f, 2f)] public float pitchMaximoFuego = 1.25f;

    // depuracion visual (gizmos)
    public bool mostrarGizmosFuego = true;
    public bool mostrarRadioCalor = false;
    public bool mostrarRadioCorrupcion = true;
    public bool mostrarRadioAudicion = false;
    public bool mostrarDireccionViento = true;

    //estado actual para lectura unicamente
    public int nodosActivosCount = 0;
    public int totalFuegosIniciados = 0;
    public int totalFuegosExtinguidos = 0;
    public float intensidadGlobalPromedio = 0f;

    public int fuegosInfernalesActivos = 0;
    public int fuegosCorrompidosTotal = 0;
    public bool esTormentaSeca = false;

    public int propagacionesExitosas = 0;
    public int entidadesQuemadasTotal = 0;
    public int estructurasDanadasTotal = 0;

    public int brasasLanzadasTotal = 0;
    public int explosionesAzufreTotal = 0;

    public int fuegosapagadosConAgua = 0;
    public int vaporGeneradoTotal = 0;

    public float volumenActualNormal = 0f;
    public float volumenActualInfernal = 0f;
    public float distanciaFuegoMasCercano = float.MaxValue;

    //eventos para conectar como el audio, vfx, estructs y ui
    public event Action<NodoFuego> OnFuegoIniciado;
    public event Action<NodoFuego> OnFuegoExtinguido;
    public event Action<int> OnCambioCantidadFuegos;

    public event Action<NodoFuego> OnfuegoCorrompido;
    public event Action<float> OnCambioHumedadTerreno;

    public event Action<NodoFuego, Vector2> OnFuegoPropagado;
    public event Action<Collider2D, float, TipoFuego> OnEntidadQuemada;
    public event Action<Collider2D, float, TipoFuego> OnEstructuraDanadaPorFuego;

    public event Action<Collider2D, float> OnExposicionCalorHumo;
    public event Action<Vector2, Vector2> OnBrasaVoladoraLanzada;
    public event Action<Vector2, float, float> OnExplosionFuego;

    public event Action<NodoFuego>OnFuegoApagadoConAgua;
    public event Action<Vector2, float> OnVaporGenerado;

    public event Action<float, float> OnActualizacionAudioFuego; // noraml e infernal


    protected List<NodoFuego> nodosActivos = new List<NodoFuego>();
    protected HashSet<Vector2Int> celdasOcupadas = new HashSet<Vector2Int>();
    protected int siguienteIdNodo = 1;


    //Limites del mapa
    public Tilemap tilemapLimitesMapa;
    [Range(0.2f, 1f)] public float margenInteriorMapa = 0.85f;
    public bool clampearFuegosAlMapa = true;


    private Bounds limitesMundoMapa;
    private bool tieneLimitesMapa = false;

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
            limitesMundoMapa = new Bounds((minMundo + maxMundo) * 0.5f, new Vector3(
                Mathf.Abs(maxMundo.x - minMundo.x),
                Mathf.Abs(maxMundo.y - minMundo.y),
                1f
            ));
            tieneLimitesMapa = true;
        }
        }

    private bool EstaDentroDelMapa(Vector2 pos)
    {
        if (!clampearFuegosAlMapa || !tieneLimitesMapa) return true;
        float mx = limitesMundoMapa.extents.x * margenInteriorMapa;
        float my = limitesMundoMapa.extents.y * margenInteriorMapa;
        return pos.x >= limitesMundoMapa.center.x - mx && pos.x <= limitesMundoMapa.center.x + mx &&
           pos.y >= limitesMundoMapa.center.y - my && pos.y <= limitesMundoMapa.center.y + my;
    }



    private void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }
        Instancia = this;

    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {

        SincronizarLimitesMapa();

        if (sistemaTormenta != null)
        {
            sistemaTormenta.OnImpactoRayo += ManejarImpactoRayo;
        }
    }

    private void OnDestroy()
    {
        if (sistemaTormenta != null)
        {
            sistemaTormenta.OnImpactoRayo -= ManejarImpactoRayo;
        }
        if (Instancia == this)
        {
            Instancia = null;
        }
    }

    // Update is called once per frame
    private void Update()
    {
        if (DirectorClima.Instancia != null && DirectorClima.Instancia.climaPausado) return;

        ActualizarHumedadTerreno(Time.deltaTime);
        ActualizarAudioAmbiental(Time.deltaTime);

        if (nodosActivos.Count == 0)
        {
            intensidadGlobalPromedio = 0f;
            fuegosInfernalesActivos = 0;
            return;
        }

        ActualizarNodosDeFuego(Time.deltaTime);
    }
    private void ManejarImpactoRayo(Vector2 posicion, float radio, bool generoFuego)
    {
        if (!generoFuego) return;
        
        float intensidadRayo = esTormentaSeca ? 0.95f : 0.65f;
        IntentarIniciarFuego(posicion, intensidadRayo, -1f, TipoFuego.Normal, TipoCombustible.Pasto);

    }

    public bool IntentarIniciarFuego(
        Vector2 posicion,
        float intensidadInicial = 0.5f,
        float combustiblePersonalizado = -1f,
        TipoFuego tipoFuego = TipoFuego.Normal,
        TipoCombustible tipoCombustible = TipoCombustible.Pasto)
    {
        if (nodosActivos.Count >= maxNodosActivos) return false;

        Vector2Int celda = ObtenerCoordenadaCelda(posicion);
        if (celdasOcupadas.Contains(celda)) return false;

        if (ExisteFuegoMuyCerca(posicion)) return false;

        if (!EstaDentroDelMapa(posicion)) return false;

        //El fuego infernal ignoral lluvia y humedad del terreno
        if (tipoFuego == TipoFuego.Normal)
        {
            float lluvia = DirectorClima.Instancia != null ? DirectorClima.Instancia.intensidadLluviaActual : 0f;
            float resistencia = ObtenerResistenciaLluviaCombustible(tipoCombustible);
            float bloqueoEfectivo = Mathf.Max(lluvia, humedadTerreno) * (1f - resistencia);

            if (bloqueoEfectivo > umbralHumedadBloqueo && UnityEngine.Random.value < 0.75f)
                return false;
        }

        float combustibleBase = combustiblePersonalizado > 0f ? combustiblePersonalizado : UnityEngine.Random.Range(combustibleBaseMin, combustibleBaseMax);

        float combustibleFinal = combustibleBase * ObtenerMultiplicadorDuracionCombustible(tipoCombustible);

        NodoFuego nuevoNodo = new NodoFuego(
            siguienteIdNodo++,
            posicion, 
            combustibleFinal,
            tipoFuego == TipoFuego.Infernal ? Mathf.Max(0.8f, intensidadInicial) : intensidadInicial,
            tipoFuego,
            tipoCombustible);
        
        nuevoNodo.resistenciaLluvia = ObtenerResistenciaLluviaCombustible(tipoCombustible);
        nuevoNodo.mutltiplicadorConsumo = ObtenerMultiplicadorConsumoCombustible(tipoCombustible);

        GameObject prefabUsar = (tipoFuego == TipoFuego.Infernal && prefabLlamaInfernal != null) ? prefabLlamaInfernal : prefabLlama;

        if (prefabUsar != null)
        {
            nuevoNodo.objetoVisual = Instantiate(prefabUsar, posicion, Quaternion.identity, transform);
            ActualizarEscalaVisual(nuevoNodo);
        }

        nodosActivos.Add(nuevoNodo);
        celdasOcupadas.Add(celda);
        nodosActivosCount = nodosActivos.Count;
        totalFuegosIniciados++;
        if (tipoFuego == TipoFuego.Infernal) fuegosInfernalesActivos++;

        OnFuegoIniciado?.Invoke(nuevoNodo);
        OnCambioCantidadFuegos?.Invoke(nodosActivosCount);

        Color colorFuego = tipoFuego == TipoFuego.Infernal ? new Color(0.65f, 0.1f, 0.9f, 0.65f) : new Color(1f, 0.35f, 0.05f, 0.60f);

        MarcadorVisualEntorno.Crear(
            posicion,
            new Vector2(tamanoCelda, tamanoCelda),
            colorFuego,
            duracion: 2.5f,
            sortingOrder: 2,
            desvanecer: true
        );

        return true;
        
    }
    

    protected virtual void ActualizarNodosDeFuego(float dt)
    {
        float lluviaActual = DirectorClima.Instancia != null ? DirectorClima.Instancia.intensidadLluviaActual : 0f;
        float vientoActual = DirectorClima.Instancia != null ? DirectorClima.Instancia.fuerzaVientoactual : 0f;

        float sumaIntensidad = 0f;
        int infernalesContados = 0;

        for (int i = nodosActivos.Count - 1; i >= 0; i--)
        {
            NodoFuego nodo = nodosActivos[i];
            nodo.tiempoVivo += dt;

            if (nodo.tipoFuego == TipoFuego.Infernal)
            {
                // el fuego infernal nunca se puede apagar por nada
                infernalesContados++;
                nodo.intensidad = Mathf.MoveTowards(nodo.intensidad, 1f, velocidadCrecimiento * dt);
                nodo.estado = EstadoFuego.Intenso;
                EvaluarCorrupcionInfernal(nodo, dt);
            }
            else
            {
                float efectoLluvia = lluviaActual * multiplicadorConsumoLluvia * (1f - nodo.resistenciaLluvia);
                float efectoHumedad = humedadTerreno * 0.6f * (1f - nodo.resistenciaLluvia);
                float consumoEfectivo = (tasaConsumoBase * nodo.mutltiplicadorConsumo) + efectoLluvia + efectoHumedad + (vientoActual * 0.03f);

                nodo.combustibleActual -= consumoEfectivo * dt;
                ActualizarIntensidadYEstado(nodo, lluviaActual, vientoActual, dt); 
            }

            ActualizarEscalaVisual(nodo);
            EvaluarPropagacionNodo(nodo, vientoActual, dt);
            AplicarDanoTermicoNodo(nodo, dt);

            EvaluarAuraCalorYHumo(nodo, dt);
            EvaluarBrasasVoladoras(nodo,vientoActual, dt);
            EvaluarExplosionAzufre(nodo);

            sumaIntensidad += nodo.intensidad;

            if (nodo.tipoFuego == TipoFuego.Normal && (nodo.combustibleActual <= 0f || nodo.intensidad <= 0.02f))
            {
                ExtinguirNodoPorIndice(i);
            }
        }

        nodosActivosCount = nodosActivos.Count;
        fuegosInfernalesActivos = infernalesContados;
        intensidadGlobalPromedio = nodosActivosCount > 0 ? sumaIntensidad / nodosActivosCount : 0f;
    }

    private void ActualizarIntensidadYEstado(NodoFuego nodo, float lluvia, float viento, float dt)
    {
        float proporcionCompustible = Mathf.Clamp01(nodo.combustibleActual / nodo.combustibleMaximo);
        float lluviaEfectiva = lluvia  * (1f - nodo.resistenciaLluvia);

        if (proporcionCompustible < 0.25f || lluviaEfectiva > 0.6f)
        {
            float reduccion = (0.35f + lluviaEfectiva * 0.8f) * dt;
            nodo.intensidad = Mathf.Max(0f, nodo.intensidad - reduccion);
            nodo.estado = EstadoFuego.Extinguiendose;
        }

        else
        {
            float bonusSequedad = (1f - humedadTerreno) * 0.15f;
            float objetivoIntensidad = Mathf.Clamp01(0.70f + bonusSequedad + (viento *  0.02f));
            nodo.intensidad = Mathf.MoveTowards(nodo.intensidad, objetivoIntensidad, velocidadCrecimiento * dt);

            if (nodo.intensidad < 0.4f) nodo.estado = EstadoFuego.Iniciando;
            else if (nodo.intensidad < 0.8f) nodo.estado = EstadoFuego.Activo;
            else nodo.estado = EstadoFuego.Intenso;
        }
    }

    protected void ExtinguirNodoPorIndice(int indice)
    {
        NodoFuego nodo = nodosActivos[indice];
        Vector2Int celda = ObtenerCoordenadaCelda(nodo.posicion);
        celdasOcupadas.Remove(celda);

        if  (nodo.objetoVisual != null)
        {
            Destroy(nodo.objetoVisual);
        }

        if ( prefabSueloQuemado != null && nodo.tiempoVivo > 2f)
        {
            Instantiate(prefabSueloQuemado, nodo.posicion, Quaternion.identity);
        }

        if (nodo.tiempoVivo > 2f)
        {
            MarcadorVisualEntorno.Crear(
                nodo.posicion,
                new Vector2(tamanoCelda, tamanoCelda),
                new Color(0.18f, 0.14f, 0.12f, 0.72f),
                duracion: 8f,
                sortingOrder: 1,
                desvanecer: true
            );
        }

        nodosActivos.RemoveAt(indice);
        totalFuegosExtinguidos++; 
        nodosActivosCount = nodosActivos.Count;

        OnFuegoExtinguido?.Invoke(nodo);
        OnCambioCantidadFuegos?.Invoke(nodosActivosCount);

    }

    protected void ActualizarEscalaVisual(NodoFuego nodo)
    {
        if (nodo.objetoVisual == null) return;
        float escala = Mathf.Lerp(0.35f, 1.35f, nodo.intensidad);
        nodo.objetoVisual.transform.localScale = Vector3.one * escala;
    }

    protected Vector2Int ObtenerCoordenadaCelda(Vector2 posicion)
    {
        int x = Mathf.RoundToInt(posicion.x / tamanoCelda);
        int y = Mathf.RoundToInt(posicion.y / tamanoCelda);
        return new Vector2Int(x, y);
    }

    protected bool ExisteFuegoMuyCerca(Vector2 posicion)
    {
        foreach (NodoFuego nodo in nodosActivos)
        {
            if (Vector2.Distance(nodo.posicion, posicion) < distanciaMinimaEntreFuegos)
                return true;
        }
        return false;
    }

    public bool HayFuegoEnposicion(Vector2 posicion, float radioBusqueda)
    {
        foreach (NodoFuego nodo in nodosActivos)
        {
            if (Vector2.Distance(nodo.posicion, posicion) <= radioBusqueda)
                return true;

        }
        return false;
    }

    private void EvaluarPropagacionNodo(NodoFuego nodo, float vientoActual, float dt)
    {
        if (nodosActivos.Count >= maxNodosActivos) return;
        if (nodo.intensidad <  umbralIntensidadPropagacion) return;
        if (nodo.estado == EstadoFuego.Extinguiendose) return;

        nodo.temporizadorPropagacion += dt;
        float factorVelocidad = 1f + (vientoActual * 0.05f);
        float intervaloEfectivo = Mathf.Max(0.4f, intervaloPropagacionBase / factorVelocidad);

        if (nodo.temporizadorPropagacion < intervaloEfectivo) return;
        nodo.temporizadorPropagacion = 0f;

        //la humedad puede frenar lo q es la propagacion del fuego
        float probFinal = probabilidadPropagacionBase;
        if (nodo.tipoFuego == TipoFuego.Normal)
        {
            probFinal *= (1f - humedadTerreno * 0.7f);
            if (esTormentaSeca) probFinal *= 1.35f;
        }
        else
        {
            probFinal = Mathf.Clamp01(probFinal * 1.4f);
        }

        if (UnityEngine.Random.value > probFinal) return;

        Vector2 dirViento = DirectorClima.Instancia != null ? DirectorClima.Instancia.direccionViento : Vector2.right;
        Vector2 dirAleatoria = UnityEngine.Random.insideUnitCircle.normalized;

        //Direccion de propagacion combinando aleatorio y viento
        Vector2 dirFinal = Vector2.Lerp(dirAleatoria, dirViento, influenciaVientoPropagacion).normalized;
        Vector2 posicionDestino = nodo.posicion + (dirFinal * distanciaPropagacion);


        if (!EsPosicionValidaParaPropagacion(posicionDestino)) return;


        TipoCombustible combustibleDestino = DetectarCombustibleEnPosicion(posicionDestino);
        if (IntentarIniciarFuego(posicionDestino, 0.45f, -1f, nodo.tipoFuego, combustibleDestino))
        {
            propagacionesExitosas++;
            OnFuegoPropagado?.Invoke(nodo, posicionDestino);
        }
    }

    protected bool EsPosicionValidaParaPropagacion(Vector2 posicion)
    {
        if (!EstaDentroDelMapa(posicion)) return false;


        if (capaCortafuegos.value != 0 && Physics2D.OverlapPoint(posicion, capaCortafuegos) != null)
            return false;

        if (capaInflamable.value != 0 && Physics2D.OverlapPoint(posicion, capaInflamable) == null)
            return false;

        return true;
    }

    protected TipoCombustible DetectarCombustibleEnPosicion(Vector2 posicion)
    {
        if (capaEstructuras.value != 0 && Physics2D.OverlapPoint(posicion, capaEstructuras) != null)
            return TipoCombustible.Madera;

        return TipoCombustible.Pasto;
    }


    private void AplicarDanoTermicoNodo(NodoFuego nodo, float dt)
    {
        nodo.temporizadorDano += dt;
        if (nodo.temporizadorDano < intervaloDano) return;
        nodo.temporizadorDano = 0f;

        float radioEfectivo = radioDanosBase * Mathf.Lerp(0.6f, 1.3f, nodo.intensidad);
        float multiTipo = nodo.tipoFuego == TipoFuego.Infernal ? multiplicadorDanoinfernal : 1f;


        if (capaEntidades.value != 0)
        {
            Collider2D[] entidades = Physics2D.OverlapCircleAll(nodo.posicion, radioEfectivo,capaEntidades);
            float danoEntidad = danoentidadesBase * nodo.intensidad * multiTipo;

            foreach (Collider2D col in entidades)
            {
                if (col == null) continue;
                entidadesQuemadasTotal++;
                OnEntidadQuemada?.Invoke(col, danoEntidad, nodo.tipoFuego);
            }
        }


        if (capaEstructuras.value != 0)
        {
            Collider2D[] estructuras = Physics2D.OverlapCircleAll(nodo.posicion, radioEfectivo, capaEstructuras);
            float danoEstructura = danoEstructurasBase * nodo.intensidad * multiTipo;

            foreach (Collider2D col in estructuras)
            {
                if (col == null) continue;
                estructurasDanadasTotal++;
                OnEstructuraDanadaPorFuego?.Invoke(col, danoEstructura, nodo.tipoFuego);
            }
        }

    }

    private void EvaluarAuraCalorYHumo(NodoFuego nodo, float dt)
    {
        if (nodo.intensidad < umbralIntensidadAura) return;
        if (capaEntidades.value == 0) return;

        nodo.temporizadorCalor += dt;
        if (nodo.temporizadorCalor < intervaloAuraCalor) return;
        nodo.temporizadorCalor = 0f;

        float radioEfectivo = radioAuraCalor * nodo.intensidad;
        Collider2D[]entidades = Physics2D.OverlapCircleAll(nodo.posicion, radioEfectivo, capaEntidades);


        foreach (Collider2D col in entidades)
        {
            if (col == null) continue;

            float distancia = Vector2.Distance(nodo.posicion, col.transform.position);

            //solo aplica efectos de aura fuera del radio directo de la llama
            if (distancia <= radioDanosBase) continue;

            float factorCercania = 1f - Mathf.Clamp01(distancia / radioEfectivo);
            float calorEfectivo = desgasteCalorBase * nodo.intensidad*factorCercania;


            if (calorEfectivo > 0.05f)
            {
                OnExposicionCalorHumo?.Invoke(col, calorEfectivo);
            }
        }
        
    }

    private void EvaluarBrasasVoladoras(NodoFuego nodo, float vientoActual, float dt)
    {
        if (nodosActivos.Count >= maxNodosActivos) return;
        if (vientoActual < umbralVientoBrasas) return;
        if (nodo.estado == EstadoFuego.Extinguiendose || nodo.intensidad < 0.5f) return;
        
        nodo.temporizadorBrasas += dt;
        float  factorViento = Mathf.Clamp(vientoActual / umbralVientoBrasas, 1f, 3f);
        float intervaloEfectivo = Mathf.Max(0.8f, intervaloBrasasBase / factorViento);

        if (nodo.temporizadorBrasas < intervaloEfectivo) return;
        nodo.temporizadorBrasas = 0f;

        Vector2 dirViento = DirectorClima.Instancia != null ? DirectorClima.Instancia.direccionViento : Vector2.right;
        float  anguloDesvio = UnityEngine.Random.Range(-25f, 25f) * Mathf.Deg2Rad;
        Vector2 dirBrasa = new Vector2(
            dirViento.x * Mathf.Cos(anguloDesvio) - dirViento.y * Mathf.Sin(anguloDesvio),
            dirViento.x * Mathf.Sin(anguloDesvio) + dirViento.y * Mathf.Cos(anguloDesvio)
        ).normalized;

        float alcance = UnityEngine.Random.Range(alcanceMinBrasa, alcanceMaxBrasa) * Mathf.Clamp(factorViento * 0.7f, 1f, 2f);
        Vector2 destino = nodo.posicion + (dirBrasa * alcance);

        brasasLanzadasTotal++;
        OnBrasaVoladoraLanzada?.Invoke(nodo.posicion, destino);

        if (prefabBrasa != null)
        {
            GameObject brasaVisual = Instantiate(prefabBrasa, nodo.posicion, Quaternion.identity);
            Destroy(brasaVisual, 1.5f);
        }

        // la brasa puede saltar cortafuegos, esta valida si el punto exacto de caida es valido
        if(UnityEngine.Random.value <= probabilidadIgnicionBrasa && EsPosicionValidaParaPropagacion(destino))
        {
            TipoCombustible combustibleDestino = DetectarCombustibleEnPosicion(destino);
            IntentarIniciarFuego(destino, 0.4f, -1f, nodo.tipoFuego, combustibleDestino);

        }


    }

    private void EvaluarExplosionAzufre(NodoFuego nodo)
    {
        if (nodo.yaExploto) return;
        if (nodo.tipoCombustible != TipoCombustible.Azufre) return;
        if (nodo.estado != EstadoFuego.Intenso || nodo.tiempoVivo < 1.5f) return;

        nodo.yaExploto = true;
        explosionesAzufreTotal++;

        if (prefabExplosion != null)
        {
            GameObject fx = Instantiate(prefabExplosion, nodo.posicion, Quaternion.identity);
            Destroy(fx, 2.5f);

        }

        //dano a entidades y/o estructuras ceercanas
        if (capaEntidades.value != 0)
        {
            Collider2D[] entidades = Physics2D.OverlapCircleAll(nodo.posicion, radioExplosionAzufre, capaEntidades);
            

            foreach (Collider2D col in entidades)
            {
                if (col == null) continue;
                OnEntidadQuemada?.Invoke(col, danoExplosionAzufre, nodo.tipoFuego);
            }
        }

        //exparcir focos secund alrededor de la explosion
        for (int i = 0; i < fuegosSecundariosExplosion; i++)
        {
            Vector2 offset = UnityEngine.Random.insideUnitCircle.normalized * UnityEngine.Random.Range(1.5f, radioExplosionAzufre);
            Vector2 puntoSecundario = nodo.posicion + offset;
            if (EsPosicionValidaParaPropagacion(puntoSecundario))
            {
                IntentarIniciarFuego(puntoSecundario, 0.7f, -1f, nodo.tipoFuego, TipoCombustible.Pasto);
            }
        }

        OnExplosionFuego?.Invoke(nodo.posicion, radioExplosionAzufre, danoExplosionAzufre);
    }

    public int AplicarAguaEnArea(Vector2 centro, float radio, float potencia = 1f)
    {
        int nodosApagados = 0;
        float potenciaClamped = Mathf.Clamp(potencia, 0.1f, 3f);

        for (int i = nodosActivos.Count - 1; i >= 0; i--)
        {
            NodoFuego nodo = nodosActivos[i];

            //el fuego infernal es completamente inmune al agua
            if (nodo.tipoFuego == TipoFuego.Infernal) continue;

            float distancia = Vector2.Distance(centro, nodo.posicion);
            if (distancia > radio) continue;


            float factorDistancia = 1f - Mathf.Clamp01(distancia / Mathf.Max(0.01f, radio));
            float efectoFinal = potenciaClamped * Mathf.Lerp(0.4f, 1f, factorDistancia);

            if (EnfriarNodoConAgua(i, efectoFinal))
            {
                nodosApagados++;
            }

        }

        if (nodosApagados > 0)
        {
            humedadTerreno = Mathf.Clamp01(humedadTerreno + (bonusHumedadPorAgua * nodosApagados));
        }

        return nodosApagados;
    }

    public int AplicarAguaEnLinea(Vector2 origen, Vector2 destino, float anchoChorro = 1.2f, float potencia = 1f)
    {
        int nodosApagados = 0;
        float distanciaTotal = Vector2.Distance(origen, destino);
        if (distanciaTotal <= 0.1f) return AplicarAguaEnArea(origen, anchoChorro, potencia);

        int pasos = Mathf.Max(2, Mathf.CeilToInt(distanciaTotal / Mathf.Max(0.5f, anchoChorro * 0.75f)));
       


        for (int p = 0; p <= pasos; p++)
        {
            float t = (float)p / pasos;
            Vector2 puntoMuestra = Vector2.Lerp(origen, destino, t);
            nodosApagados += AplicarAguaEnArea(puntoMuestra, anchoChorro * 0.5f, potencia * 0.7f);
        }

        return nodosApagados;
    }


    protected bool EnfriarNodoConAgua(int indice, float efectoFinal)
    {
        NodoFuego nodo = nodosActivos[indice];
        nodo.combustibleActual -= reduccionCombustibleAgua * efectoFinal;
        nodo.intensidad = Mathf.Max(0f, nodo.intensidad - (reduccionIntensidadAgua * efectoFinal));

        GenerarVaporEnPosicion(nodo.posicion, Mathf.Clamp01(efectoFinal));

        if (nodo.combustibleActual <= 0f || nodo.intensidad <= 0.05f)
        {
            fuegosapagadosConAgua++;
            OnFuegoApagadoConAgua?.Invoke(nodo);
            ExtinguirNodoPorIndice(indice);
            return true;
        }

        return false;
    }

    protected void GenerarVaporEnPosicion(Vector2 posicion, float intensidadVapor)
    {
        vaporGeneradoTotal++;
        OnVaporGenerado?.Invoke(posicion, intensidadVapor);

        if (prefabVapor != null)
        {
            GameObject vapor = Instantiate(prefabVapor, posicion, Quaternion.identity);
            Destroy(vapor, tiempoVidaVapor);
        }
    }

    public void AsignarOyenteAudio(Transform nuevoOyente)
    {
        oyenteAudio = nuevoOyente;
    }

    protected void ActualizarAudioAmbiental(float dt)
    {
        float objetivoNormal = 0f;
        float objetivoInfernal = 0f;
        distanciaFuegoMasCercano = float.MaxValue;

        
        if (nodosActivos.Count > 0)
        {
            Vector2 posOyente = ObtenerPosicionOyente();
            float sumaInfluenciaNormal = 0f;
            float sumaInfluenciaInfernal = 0f;

            foreach (NodoFuego nodo in nodosActivos)
            {
                float dist = Vector2.Distance(posOyente, nodo.posicion);
                if (dist < distanciaFuegoMasCercano)
                {
                    distanciaFuegoMasCercano = dist;
                }
                if (dist >= radioAudicionFuego) continue;


                float factorCercania = 1f - Mathf.Clamp01(dist / radioAudicionFuego);
                float influencia = factorCercania * factorCercania * nodo.intensidad;

                if (nodo.tipoFuego == TipoFuego.Infernal)
                    sumaInfluenciaInfernal += influencia;

                else
                    sumaInfluenciaNormal += influencia;
            }

            objetivoNormal = Mathf.Clamp01(sumaInfluenciaNormal) * volumenMaximoNormal;
            objetivoInfernal = Mathf.Clamp01(sumaInfluenciaInfernal) * volumenMaximoInfernal;
        }

        volumenActualNormal = Mathf.MoveTowards(volumenActualNormal, objetivoNormal, velocidadSuavizadoAudio * dt);
        volumenActualInfernal = Mathf.MoveTowards(volumenActualInfernal, objetivoInfernal, velocidadSuavizadoAudio * dt);

        float vientoActual = DirectorClima.Instancia != null ? DirectorClima.Instancia.fuerzaVientoactual : 0f;
        float factorPitch = Mathf.Clamp01((intensidadGlobalPromedio * 0.7f) + (vientoActual * 0.03f));
        float pitchObjetivo = Mathf.Lerp(pitchMinimoFuego, pitchMaximoFuego, factorPitch);

        AplicarEstadoFuenteAudio(fuenteAudioNormal, volumenActualNormal, pitchObjetivo);
        AplicarEstadoFuenteAudio(fuenteAudioInfernal, volumenActualInfernal, pitchObjetivo * 0.9f);

        OnActualizacionAudioFuego?.Invoke(volumenActualNormal, volumenActualInfernal);
    }

    protected Vector2 ObtenerPosicionOyente()
    {
        if (oyenteAudio != null) return oyenteAudio.position;
        if (Camera.main != null) return Camera.main.transform.position;
        return transform.position;


    }

    protected void AplicarEstadoFuenteAudio(AudioSource fuente, float volumen, float pitch)
    {
        if (fuente == null) return;

        fuente.volume = volumen;
        fuente.pitch = pitch;

        if (volumen  > 0.01)
        {
            if (!fuente.isPlaying) fuente.Play();
        }
        else if (fuente.isPlaying)
        {
            fuente.Stop();
        }
    }

    public NodoFuego ObtenerNodoMasCercano(Vector2 posicion, float radioMaximo = 15f, bool incluirInfernales = true)
    {
        NodoFuego mejorNodo = null;
        float mejorDistancia = float.MaxValue;

        foreach (NodoFuego nodo in nodosActivos)
        {
            if (!incluirInfernales && nodo.tipoFuego == TipoFuego.Infernal) continue;

            float dist = Vector2.Distance(posicion, nodo.posicion);
            if (dist > radioMaximo) continue;

            if (dist < mejorDistancia)
            {
                mejorDistancia = dist;
                mejorNodo = nodo;
            }
        }   
        return mejorNodo;
    }

    public int ContarFuegosEnArea(Vector2 centro, float radio, bool soloInfernales = false)
    {
        int contador = 0;

        foreach (NodoFuego nodo in nodosActivos)
        {
            if (soloInfernales && nodo.tipoFuego != TipoFuego.Infernal) continue;

            if (Vector2.Distance(centro, nodo.posicion) <= radio)
            {
                contador++;
            }
        }
        return contador;
    }

    public float ObtenerNivelPeligroTermico(Vector2 posicion, float radio = 6f)
    {
        if (nodosActivos.Count == 0 || radio <= 0.01f) return 0f;

        float peligroAcumulado = 0f;

        foreach (NodoFuego nodo in nodosActivos)
        {
            float dist = Vector2.Distance(posicion, nodo.posicion);
            if (dist > radio) continue;

            float factorCercania = 1f - Mathf.Clamp01(dist / radio);
            float pesoTipo = nodo.tipoFuego == TipoFuego.Infernal ? 1.5f : 1;
            peligroAcumulado += factorCercania * nodo.intensidad * pesoTipo * 0.45f; 
        
        }

        return Mathf.Clamp01(peligroAcumulado);

    }

    public Vector2 ObtenerDireccionRescapeFuego(Vector2 posicion, float radioDeteccion = 5f)
    {
        Vector2 vectorEscape = Vector2.zero;
        int  focosCercanos = 2;

        foreach (NodoFuego nodo in nodosActivos)
        {
            Vector2 diferencia = posicion - nodo.posicion;
            float dist = diferencia.magnitude;

            if  (dist > radioDeteccion || dist < 0.001f) continue;

            float peso = (1f - (dist / radioDeteccion)) * MathF.Max(0.3f, nodo.intensidad);
            vectorEscape += diferencia.normalized * peso;
            focosCercanos++;
        }

        if (focosCercanos == 0 || vectorEscape.sqrMagnitude < 0.001f)
            return Vector2.zero;

        return vectorEscape.normalized;
    }



    private void OnDrawGizmosSelected()
    {
        if (mostrarRadioAudicion)
        {
            Vector2 posOyente = oyenteAudio != null ? (Vector2)oyenteAudio.position : (Vector2)transform.position;
            Gizmos.color = new Color(0f, 0.85f, 1f, 0.35f);
            Gizmos.DrawWireSphere(posOyente, radioAudicionFuego);
        }

        if (mostrarDireccionViento && Application.isPlaying && DirectorClima.Instancia != null)
        {
            Vector2 origenViento = transform.position;
            Vector2 dir = DirectorClima.Instancia.direccionViento.normalized;
            float largo = Mathf.Clamp(DirectorClima.Instancia.fuerzaVientoactual * 0.4f, 1f, 6f);

            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(origenViento, origenViento + (dir * largo));
            Gizmos.DrawSphere(origenViento + (dir * largo), 0.15f);
        } 
        if (!mostrarGizmosFuego || nodosActivos == null) return;

        foreach (NodoFuego nodo in nodosActivos)
        {
            // el morado es para el infernal, el amarillo, naranja, rojo o girs es para el normal

            if (nodo.tipoFuego == TipoFuego.Infernal)
            {
                Gizmos.color = new Color(0.65f, 0f, 1f, 0.9f);
            }
            else if(nodo.estado == EstadoFuego.Iniciando)
            {
                Gizmos.color = Color.yellow;
            }
            else if (nodo.estado == EstadoFuego.Activo)
            {
                Gizmos.color = new Color(1f, 0.5f, 0f, 0.85f);
            }
            else if (nodo.estado == EstadoFuego.Intenso)
            {
                Gizmos.color = Color.red;
            }
            else
            {
                Gizmos.color = Color.gray;
            }

            float radioVisual = tamanoCelda * 0.5f * Mathf.Max(0.3f, nodo.intensidad);
            Gizmos.DrawWireSphere(nodo.posicion, radioVisual);

            if (mostrarRadioCorrupcion && nodo.tipoFuego == TipoFuego.Infernal)
            {
                Gizmos.color = new Color(0.8f, 0.2f, 1f, 0.25f);
                Gizmos.DrawWireSphere(nodo.posicion, radioCorrupcionInfernal);
            }

            if (mostrarRadioCalor && nodo.intensidad >= umbralIntensidadAura)
            {
                Gizmos.color = new Color(1f, 0.35f, 0f, 0.2f);
                Gizmos.DrawWireSphere(nodo.posicion, radioAuraCalor * nodo.intensidad);
            }

        }
    }

    public int ExtinguirTodosLosFuegos(bool incluirInfernales = false)
    {
        int apagados = 0;

        for (int i = nodosActivos.Count -1; i >= 0; i--)
        {
            if (!incluirInfernales && nodosActivos[i].tipoFuego == TipoFuego.Infernal)
                continue;

            ExtinguirNodoPorIndice(i);
            apagados++;
        }

        if (nodosActivos.Count == 0)
        {
            intensidadGlobalPromedio = 0f;
            fuegosInfernalesActivos = 0;
        }

        return apagados;
    }

    public void ReiniciarSistemaFuego()
    {
        ExtinguirTodosLosFuegos(true);
        celdasOcupadas.Clear();

        siguienteIdNodo = 1;
        humedadTerreno = 0.1f;
        esTormentaSeca = false;


        totalFuegosIniciados = 0;
        totalFuegosExtinguidos = 0;
        fuegosCorrompidosTotal = 0;
        propagacionesExitosas = 0;
        entidadesQuemadasTotal = 0;
        estructurasDanadasTotal = 0;
        brasasLanzadasTotal = 0;
        explosionesAzufreTotal = 0;
        fuegosapagadosConAgua = 0;
        vaporGeneradoTotal = 0;

        volumenActualNormal = 0f;
        volumenActualInfernal = 0f;
        distanciaFuegoMasCercano = float.MaxValue;

        if (fuenteAudioNormal != null && fuenteAudioNormal.isPlaying) fuenteAudioNormal.Stop();
        if (fuenteAudioInfernal != null && fuenteAudioInfernal.isPlaying) fuenteAudioInfernal.Stop();
    }

    public string ObtenerResumenEstado()
    {
        return $"[SistemaFuego] Activo: {nodosActivosCount}/{maxNodosActivos}" +
        $"(Infernales: {fuegosInfernalesActivos}) | " +
        $"Intensidad Prom: {intensidadGlobalPromedio:F2} | " +
        $"Humedad: {humedadTerreno:P0} | " +
        $"Tormenta Seca: {esTormentaSeca} | " +
        $"Audio N/I: {volumenActualNormal:F2}/{volumenActualInfernal:F2}";
    } 


    private void ActualizarHumedadTerreno(float dt)
    {
        float lluvia = DirectorClima.Instancia != null ? DirectorClima.Instancia.intensidadLluviaActual : 0f;
        float viento = DirectorClima.Instancia != null ? DirectorClima.Instancia.fuerzaVientoactual :  0f;
        float humedadAnterior = humedadTerreno;

        if (lluvia > 0.05f)
        {
            humedadTerreno = Mathf.Clamp01(humedadTerreno + (lluvia * tasaHumectacionLluvia * dt));
        }
        else
        {
            float tasaSecado = tasaSecadoSol + (viento * tasaSecadoViento);
            humedadTerreno = Mathf.Clamp01(humedadTerreno - (tasaSecado * dt));
        }

        //detectar tormenta seca, hay rayos activos pero casi nada lluvia ni humedad
        bool tormentaActiva = sistemaTormenta != null && sistemaTormenta.tormentaActiva;
        esTormentaSeca = tormentaActiva && lluvia < 0.15f && humedadTerreno < 0.3;

        if (Mathf.Abs(humedadTerreno - humedadAnterior) > 0.001f)
        {
            OnCambioHumedadTerreno?.Invoke(humedadTerreno);
        }
    }

    private void EvaluarCorrupcionInfernal(NodoFuego nodoInfernal, float dt)
    {
        nodoInfernal.temportizadorCorrupcion += dt;
        if (nodoInfernal.temportizadorCorrupcion < intervaloCorrupcion) return;

        nodoInfernal.temportizadorCorrupcion = 0f;

        foreach (NodoFuego otro in nodosActivos)
        {
            if (otro == nodoInfernal || otro.tipoFuego == TipoFuego.Infernal) continue;

            if (Vector2.Distance(nodoInfernal.posicion, otro.posicion) <= radioCorrupcionInfernal)
            {
                if (UnityEngine.Random.value <= probabilidadCorrupcion)
                {
                    CorromperNodoAFuegoInfernal(otro);
                    break; // corrompe maximo uno por ciclo
                }
            }
        }
    }

    public void CorromperNodoAFuegoInfernal(NodoFuego nodo)
    {
        if (nodo == null || nodo.tipoFuego == TipoFuego.Infernal) return;

        nodo.tipoFuego = TipoFuego.Infernal;
        nodo.intensidad = 1f;
        nodo.estado = EstadoFuego.Intenso;
        fuegosCorrompidosTotal++;

        if (prefabLlamaInfernal != null)
        {
            if (nodo.objetoVisual != null) Destroy(nodo.objetoVisual);
            nodo.objetoVisual = Instantiate(prefabLlamaInfernal, nodo.posicion, Quaternion.identity, transform);
            ActualizarEscalaVisual(nodo);
        }
        OnfuegoCorrompido?.Invoke(nodo);
    }

    public bool IniciarFuegoInfernal(Vector2 posicion)
    {
        return IntentarIniciarFuego(posicion, 1f, 999f, TipoFuego.Infernal, TipoCombustible.Azufre);
    }

    protected float ObtenerMultiplicadorDuracionCombustible(TipoCombustible tipo)
    {
        switch (tipo)
        {
            case TipoCombustible.Pasto: return 0.7f;
            case TipoCombustible.Madera: return 1.5f;
            case TipoCombustible.Azufre: return 2.2f;
            default: return 1f;
        }
    }

    protected float ObtenerMultiplicadorConsumoCombustible(TipoCombustible tipo)
    {
        switch (tipo)
        {
            case TipoCombustible.Pasto: return 1.4f;
            case TipoCombustible.Madera: return 0.75f;
            case TipoCombustible.Azufre: return 0.70f;
            default: return 1f;
        }
    }

    protected float ObtenerResistenciaLluviaCombustible(TipoCombustible tipo)
    {
        switch (tipo)
        {
            case TipoCombustible.Pasto: return 0.05f;
            case TipoCombustible.Madera: return 0.25f;
            case TipoCombustible.Azufre: return 0.70f;
            default: return 0f;
        }
    }
    
}
