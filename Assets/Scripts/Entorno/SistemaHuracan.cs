using System;
using UnityEngine; 
using UnityEngine.Tilemaps;


public enum FaseHuracan
{
    Inactivo,
    Acercamiento,
    ParedDelOjo,
    OjoDelHuracan,
    Alejamiento
}
public class SistemaHuracan : MonoBehaviour 
{

    //ref principales
    //centro de ref para el area de efecto ya sse ajugador o camera
    public Transform objetivoCentral;
    public LayerMask capaEntidadesAfectadas;
    public LayerMask capaTechosRefugio; //para las zonas cubiertas q bloquean el viento
    public LayerMask capaEstructurasDestructibles; //arboles cercas o estructuras fragiles

    //aera y dinamica del viento
    [Min(5f)] public float radioEfectivo = 18f;
    [Range(0f, 90f)] public float anguloOscilacionViento = 25f;
    [Min(0.1f)] public float velocidadCambioDireccion = 0.4f;

    //proporciones de fases 
    [Range(0.1f, 0.4f)] public float finAcercamiento = 0.25f;
    [Range(0.3f, 0.6f)] public float inicioOjo = 0.45f;
    [Range(0.5f, 0.8f)] public float finOjo = 0.60f;

    //fisics del viento y refugios
    [Min(0.1f)] public float multiplicadorFuerzaFisica = 1.5f;
    [Range(0f, 1f)] public float factorReduccionEnRefugio = 0.05f; // 0 equivale a bloqueo total

    //rafags violentas
    [Min(2f)] public float intervaloRafagaMin = 6f;
    [Min(3f)] public float intervaloRafagaMax = 12f;
    [Min(0.5f)] public float duracionRafaga = 2.5f;
    [Min(1f)] public float multiplicadorRafaga = 1.75f;

    //destruccion del entorno
    [Min(1f)] public float umbralVientoDestruccion = 12f;
    [Min(0.5f)] public float intervaloEvaluacionEstructuras = 1.5f;
    [Range(0f, 1f)] public float probabilidadDerriboBase = 0.25f;

    //escombros voladores
     public float umbralVientoEscombros = 8f;

    public GameObject[] prefabsEscombros;
     public float intervaloEscombroBase = 3f;
     public float fuerzaLanzamientoEscombro = 14f;
     public float tiempoVidaEscombro = 8f;
     public float vientoMaximoParaaudio = 25f;

    // estado actual solamente para lectura
    public bool huracanActivo = false;
    public FaseHuracan faseActual = FaseHuracan.Inactivo;
    [Range(0f,1f)] public float progresoHuracan = 0f;
    public float multiplicadorIntensidadFase = 0f;
    public Vector2 direccionVientoActual = Vector2.right;

    public bool rafagaViolentaActiva = false;
    public int entidadesEmpujadasActuales = 0;
    public int estructurasDerribadas = 0;

    public int escombrosGenerados = 0;

    // eventos para el ui, audio y cam
    public event Action<FaseHuracan> OnCambioFaseHuracan;
    public event Action<Vector2, float> OnActualizacionViento; //direccion y fuerza efectiva

    public event Action<bool> OnRafagaViolenta; // si es true inicia y si es false termina
    public event Action<Collider2D, Vector2> OnEstructuraDerribada; //estructura direcciondel viento

    public event Action<GameObject, Vector2> OnEscombroGenerado; //objetodirecicon
    public event Action<float> OnIntensidadAudioViento;


    protected float duracionTotalEstimada= 60f;
    protected float tiempoTranscurrido = 0f;
    protected float anguloBaseViento = 0f;

    protected float tiempoParaSiguienteRafaga = 5f;
    protected float tiempoRestanteRafaga = 0f;
    protected float temporizadorEstructuras = 0f;

    protected float temporizadorEscombros = 0f;

    protected float temporizadorAnillosHuuracan = 0f;


    //trayectoria del centro
    public bool seguirObjetivoCentral = true;
    [Min(0f)] public float velocidadDesplazamientoCentro = 0.5f;

    [SerializeField] protected Vector2 centroHuracanActual;

    //sincronizacion

    [SerializeField] private DirectorClima directorClimaRef;
    [SerializeField] private float intervaloResincronizacion = 0.25f;

    //trayectoria acotada
    [Min(1f)] public float radioMaximoDesplazamiento = 25f;

    private DirectorClima directorSuscrito;
    private PerfilClima ultimoPerfilEvaluado;
    private Vector2 centroInicialHuracan;
    private float temporizadorResincronizacion = 0f;

    //Limites del mapa
    public Tilemap tilemapLimitesMapa;
    [Range(0.2f, 1f) ] public float margenInteriorMapa= 0.85f;
    public bool clampearAlMapa =true;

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

    private Vector2 ClampearPosicionAlMapa(Vector2 pos)
    {
        if (!clampearAlMapa || !tieneLimitesMapa) return pos;
        float mx = limitesMundoMapa.extents.x * margenInteriorMapa;
        float my = limitesMundoMapa.extents.y * margenInteriorMapa;
        return new Vector2(
            Mathf.Clamp(pos.x, limitesMundoMapa.center.x - mx, limitesMundoMapa.center.x + mx),
            Mathf.Clamp(pos.y, limitesMundoMapa.center.y - my, limitesMundoMapa.center.y + my)
        );
    }



    private DirectorClima ResolverDirectorclima()
    {
        return directorClimaRef != null ? directorClimaRef : DirectorClima.Instancia;
    }

    private void SuscribirDirectorSiDisponible(bool forzarEvaluacion)
    {
        DirectorClima director = ResolverDirectorclima();
        if (director == null) return;

        if (directorSuscrito != director)
        {
            DesuscribirDirector();
            director.OnCambioClima += EvaluarClima;
            directorSuscrito = director;
        }

        if (forzarEvaluacion)
        {
            EvaluarClima(director.climaActual);
        }
    }

    private void DesuscribirDirector()
    {
        if (directorSuscrito != null)
        {
            directorSuscrito.OnCambioClima -= EvaluarClima;
            directorSuscrito = null;
        }
    }

    
    private void OnEnable()
    {
        ultimoPerfilEvaluado = null;
        temporizadorResincronizacion = 0f;
        SincronizarLimitesMapa();
        SuscribirDirectorSiDisponible(forzarEvaluacion: true);

    }

    private void OnDisable()
    {
        DesuscribirDirector();
        if (huracanActivo)
        {
            FinalizarHuracan();
        }
    } 

    private void Update()
    {
        temporizadorResincronizacion -= Time.deltaTime;
        if (temporizadorResincronizacion <= 0f)
        {
            temporizadorResincronizacion = intervaloResincronizacion;
            SuscribirDirectorSiDisponible(forzarEvaluacion: false);

            DirectorClima director = ResolverDirectorclima();
            if (director != null && director.climaActual != ultimoPerfilEvaluado)
            {
                EvaluarClima(director.climaActual);
            }
        }

        if (!huracanActivo) return;

        DirectorClima directorActivo = ResolverDirectorclima();
        if (directorActivo != null && directorActivo.climaPausado) return;

        ActualizarProgresoYFase();
        ActualizarDireccionViento();
        ActualizarCentroHuracan();
        ActualizarRafagasViolentas();
        EvaluarEstructurasDestructibles();
        ActualizarGeneracionEscombros();

        temporizadorAnillosHuuracan += Time.deltaTime;
        if (temporizadorAnillosHuuracan > 2.2f)
        {
            temporizadorAnillosHuuracan = 0f;
            EmitirVisualesFaseHuracan();
        }

        float fuerzaAudio = ObtenerFuerzaVientoEfectiva();
        if (rafagaViolentaActiva) fuerzaAudio *= multiplicadorRafaga;
        OnIntensidadAudioViento?.Invoke(Mathf.Clamp01(fuerzaAudio / vientoMaximoParaaudio));
    }

    private void EvaluarClima(PerfilClima perfil)
    {
        ultimoPerfilEvaluado = perfil;

        if (perfil == null)
        {
            if (huracanActivo) FinalizarHuracan();
            return;
        }

        bool esHuracan = perfil.tipo == TipoClima.Huracan;

        if (esHuracan && !huracanActivo)
        {
            IniciarHuracan(perfil);

        }
        else if (!esHuracan && huracanActivo)
        {
            FinalizarHuracan();
        }
    }
    protected  virtual void IniciarHuracan(PerfilClima perfil)
    {
        huracanActivo = true;

        centroHuracanActual = objetivoCentral != null ? (Vector2) objetivoCentral.position : (Vector2)transform.position;

        centroInicialHuracan = centroHuracanActual;


        tiempoTranscurrido = 0f;
        progresoHuracan = 0f;

        estructurasDerribadas = 0;

        escombrosGenerados = 0;
        temporizadorEscombros = intervaloEscombroBase;

        rafagaViolentaActiva = false;
        tiempoParaSiguienteRafaga = UnityEngine.Random.Range(intervaloRafagaMin, intervaloRafagaMax);
        temporizadorEstructuras = intervaloEvaluacionEstructuras;

        duracionTotalEstimada = DirectorClima.Instancia != null && DirectorClima.Instancia.tiempoRestante > 0f ? DirectorClima.Instancia.tiempoRestante : Mathf.Max(10f, perfil.duracionMinima);

        // Elegir angulo base inicial del huracan
        anguloBaseViento = UnityEngine.Random.Range(0f, 360f);
        CambiarFase(FaseHuracan.Acercamiento);

        Debug.Log($"[SistemaHuracan] Huracan iniciado ({perfil.categoria}) | Duracion estimada: {duracionTotalEstimada}s");

        if (objetivoCentral != null)
        {
            MarcadorVisualEntorno.Crear(
                objetivoCentral.position,
                new Vector2(2.5f, 2.5f),
                new Color(0.25f, 0.65f, 1f, 0.25f),
                duracion: 3f,
                sortingOrder: 1,
                desvanecer: true
            );
        }

    }

    protected virtual void FinalizarHuracan()
    {
        huracanActivo = false;
        progresoHuracan = 0f;
        multiplicadorIntensidadFase = 0f;

        if (rafagaViolentaActiva)
        {
            rafagaViolentaActiva = false;
            OnRafagaViolenta?.Invoke(false);
        }
        entidadesEmpujadasActuales = 0;

        OnIntensidadAudioViento?.Invoke(0f);

        CambiarFase(FaseHuracan.Inactivo);
        Debug.Log("[SistemaHuracan] Huracan finalizado");

    }

    private void ActualizarProgresoYFase()
    {
        tiempoTranscurrido += Time.deltaTime;
        progresoHuracan = Mathf.Clamp01(tiempoTranscurrido / duracionTotalEstimada);

        FaseHuracan nuevaFase; 
        if (progresoHuracan < finAcercamiento)
        {
            nuevaFase = FaseHuracan.Acercamiento;
            multiplicadorIntensidadFase = Mathf.Lerp(0.35f, 0.85f, progresoHuracan / finAcercamiento);
        }
        else if (progresoHuracan < inicioOjo)
        {
            nuevaFase = FaseHuracan.ParedDelOjo;
            multiplicadorIntensidadFase = 1.0f;
        }
        else if (progresoHuracan < finOjo)
        {
            // calma tensa en el ojo del huracan
            nuevaFase = FaseHuracan.OjoDelHuracan;
            multiplicadorIntensidadFase = 0.15f;
        }
        else
        {
            nuevaFase = FaseHuracan.Alejamiento;
            float t = (progresoHuracan - finOjo) / Mathf.Max (0.01f, 1f - finOjo);
            multiplicadorIntensidadFase = Mathf.Lerp(1.0f, 0.25f, t); 
        }

        if (nuevaFase != faseActual)
        {
            CambiarFase(nuevaFase);
        }
    }

    private void CambiarFase(FaseHuracan nuevaFase)
    {
        faseActual = nuevaFase;
        OnCambioFaseHuracan?.Invoke(faseActual);
        Debug.Log($"[SistemaHuracan] Cambio de fase a: {faseActual}");

        if (huracanActivo)
        {
            temporizadorAnillosHuuracan =0f;
            EmitirVisualesFaseHuracan();
        }
    }

    private void ActualizarDireccionViento()
    {
        // al salir del ojo del huracan, el viento invierte su direccion como la vida real
        float offsetInversion = faseActual == FaseHuracan.Alejamiento ? 180f : 0f;
        float oscilacion = Mathf.Sin(Time.time * velocidadCambioDireccion) * anguloOscilacionViento;
        float angluloFinal = (anguloBaseViento + offsetInversion + oscilacion) * Mathf.Deg2Rad;

        direccionVientoActual = new Vector2(Mathf.Cos(angluloFinal), Mathf.Sin (angluloFinal)).normalized;

        if (DirectorClima.Instancia != null)
        {
            DirectorClima.Instancia.direccionViento = direccionVientoActual;
        }

        OnActualizacionViento?.Invoke(direccionVientoActual, ObtenerFuerzaVientoEfectiva());
    }

    private void ActualizarCentroHuracan()
    {
        if (seguirObjetivoCentral && objetivoCentral != null)
        {
            centroHuracanActual = objetivoCentral.position;
            return;
        }

        float factorFase = faseActual == FaseHuracan.Alejamiento ? 1.35f : 0.75f;
        Vector2 candidato = centroHuracanActual + direccionVientoActual * (velocidadDesplazamientoCentro * factorFase * Time.deltaTime);

        Vector2 offset = candidato - centroInicialHuracan;
        if (offset.magnitude > radioMaximoDesplazamiento)
        {
            candidato = centroInicialHuracan + offset.normalized * radioMaximoDesplazamiento;
            anguloBaseViento = Mathf.Repeat(anguloBaseViento + 180f, 360f);
        }

        centroHuracanActual = ClampearPosicionAlMapa(candidato);
    }

    public float ObtenerFuerzaVientoEfectiva()
    {
        DirectorClima directorActivo = ResolverDirectorclima();
        if (!huracanActivo || directorActivo == null) return 0f;

        float vientobase = directorActivo.fuerzaVientoactual;
        int categoria = directorActivo.climaActual != null ? (int)directorActivo.climaActual.categoria : 1;

        float multiCat = 1f + Mathf.Max(0, categoria - 1) * 0.25f;
        return vientobase * multiplicadorIntensidadFase * multiCat;


    }

    private void OnDrawGizmosSelected()
    {
        if (objetivoCentral == null) return;
        Vector3 origen = Application.isPlaying ? (Vector3)centroHuracanActual : objetivoCentral.position;

        Gizmos.color = new Color(0.2f, 0.6f, 1f, 0.35f);
        Gizmos.DrawWireSphere(origen, radioEfectivo);

        //Flecha indicando direccion actual del viento
        Gizmos.color = Color.cyan;
        Vector3 destino = origen + (Vector3)(direccionVientoActual * 4f);
        Gizmos.DrawLine(origen, destino);
        Gizmos.DrawSphere(destino, 0.25f);
    }

    private void FixedUpdate()
    {
        if (!huracanActivo || objetivoCentral == null) return;

        DirectorClima directorActivo = ResolverDirectorclima();
        if (directorActivo != null && directorActivo.climaPausado) return;

        AplicarVientoAEntidades();
    } 

    private void AplicarVientoAEntidades()
    {
        float fuerzaBase = ObtenerFuerzaVientoEfectiva();
        if (rafagaViolentaActiva) fuerzaBase *= multiplicadorRafaga;

        if (fuerzaBase <= 0.01f)
        {
            entidadesEmpujadasActuales = 0;
            return;
        }

        Collider2D[] entidades = Physics2D.OverlapCircleAll(centroHuracanActual, radioEfectivo, capaEntidadesAfectadas);
        entidadesEmpujadasActuales = 0;

        foreach (Collider2D col in entidades)
        {
            if (col == null) continue;

            Rigidbody2D rb = col.attachedRigidbody;
            if (rb == null) continue;

            float factorProteccion = EstabajoRefugio(col.transform.position) ? factorReduccionEnRefugio : 1f;
            float fuerzaFinal = fuerzaBase * multiplicadorFuerzaFisica * factorProteccion;

            if (fuerzaFinal > 0.01f)
            {
                rb.AddForce(direccionVientoActual * fuerzaFinal, ForceMode2D.Force);
                entidadesEmpujadasActuales++;
            }
        }
    }

    public bool EstabajoRefugio(Vector2 posicion)
    {
        if (capaTechosRefugio.value == 0) return false;
        return Physics2D.OverlapPoint(posicion, capaTechosRefugio) != null;
    }

    private void ActualizarRafagasViolentas()
    {
        // en el ojo del huracan no hay rafagas violentas
        if (faseActual == FaseHuracan.OjoDelHuracan){
            if (rafagaViolentaActiva)
            {
                rafagaViolentaActiva = false;
                OnRafagaViolenta?.Invoke(false);
            }
            return;
        }

        if (rafagaViolentaActiva)
        {
            tiempoRestanteRafaga -= Time.deltaTime;
            if (tiempoRestanteRafaga <= 0f)
            {
                rafagaViolentaActiva = false;
                tiempoParaSiguienteRafaga = UnityEngine.Random.Range(intervaloRafagaMin, intervaloRafagaMax);
                OnRafagaViolenta?.Invoke(false);
            }

        }
        else
        {
            tiempoParaSiguienteRafaga -= Time.deltaTime;
            if (tiempoParaSiguienteRafaga <= 0f)
            {
                rafagaViolentaActiva = true;
                tiempoRestanteRafaga = duracionRafaga;
                OnRafagaViolenta?.Invoke(true);
                Debug.Log("[SistemasHuracan] rafaga violenta activa");

                if (objetivoCentral != null)
                {
                    float angulo = Mathf.Atan2(direccionVientoActual.y, direccionVientoActual.x) * Mathf.Rad2Deg;
                    Vector2 origenRafaga = centroHuracanActual - direccionVientoActual * (radioEfectivo * 0.35f);
                    GameObject  marcadorRafaga = MarcadorVisualEntorno.Crear(
                        origenRafaga,
                        new Vector2(Mathf.Clamp(radioEfectivo * 0.65f, 4f, 12f), 0.35f),
                        new Color(0.55f, 0.92f, 1f, 0.55f),
                        duracion: Mathf.Min(duracionRafaga, 1.4f),
                        sortingOrder: 4,
                        desvanecer: true
                    );

                    if (marcadorRafaga != null)
                    {
                        marcadorRafaga.transform.rotation = Quaternion.Euler(0f, 0f, angulo);
                    } 
                }
            }
        }
    }

    private void EvaluarEstructurasDestructibles()
    {
        if (objetivoCentral == null || capaEstructurasDestructibles.value == 0) return;

        temporizadorEstructuras -= Time.deltaTime;
        if (temporizadorEstructuras > 0f) return;

        temporizadorEstructuras = intervaloEvaluacionEstructuras;

        float fuerzaActual = ObtenerFuerzaVientoEfectiva();
        if (rafagaViolentaActiva) fuerzaActual *= multiplicadorRafaga;

        if (fuerzaActual < umbralVientoDestruccion) return;

        Collider2D[] estructuras = Physics2D.OverlapCircleAll(centroHuracanActual, radioEfectivo, capaEstructurasDestructibles);
        foreach (Collider2D estructura in estructuras)
        {
            if (estructura == null) continue;
            if (EstabajoRefugio(estructura.transform.position)) continue;

            float probFinal = Mathf.Clamp01(probabilidadDerriboBase * (fuerzaActual /umbralVientoDestruccion));
            if (UnityEngine.Random.value <= probFinal)
            {
                estructurasDerribadas++;
                OnEstructuraDerribada?.Invoke(estructura, direccionVientoActual);
                Debug.Log($"[SistemaHuracan] Estructura derribada: {estructura.name}");

                MarcadorVisualEntorno.Crear(
                    estructura.transform.position,
                    new Vector2(1.6f, 1.6f),
                    new Color(1f, 0.82f, 0.35f, 0.7f),
                    duracion: 0.75f,
                    sortingOrder: 5,
                    desvanecer: true
                );

                break; // Maximo una estructura por ciclo para q no se sature
            }
        }
    }

    private void ActualizarGeneracionEscombros()
    {
        if (objetivoCentral == null || faseActual == FaseHuracan.OjoDelHuracan) return;

        float fuerzaActual = ObtenerFuerzaVientoEfectiva();
        if (rafagaViolentaActiva) fuerzaActual *= multiplicadorRafaga;

        if (fuerzaActual < umbralVientoEscombros) return;

        temporizadorEscombros -= Time.deltaTime;
        if (temporizadorEscombros > 0f) return;

        // A mayor viento los escombros aparecen mas seguido
        float factorVelocidad = Mathf.Clamp(fuerzaActual / umbralVientoEscombros, 1f, 3f);
        temporizadorEscombros = Mathf.Max(0.4f, intervaloEscombroBase / factorVelocidad);

        GenerarEscombroVolador(fuerzaActual);

    }

    private void GenerarEscombroVolador(float fuerzaViento)
    {
        //Aparece en contra del viento para que cruce el area del jugador
        Vector2 perpendicular = new Vector2(-direccionVientoActual.y, direccionVientoActual.x);
        float desplazamientoLateral = UnityEngine.Random.Range(-radioEfectivo * 0.7f, radioEfectivo * 0.7f);
        Vector2 posicionspawn = centroHuracanActual - (direccionVientoActual * radioEfectivo * 0.9f) + (perpendicular * desplazamientoLateral);

        posicionspawn = ClampearPosicionAlMapa(posicionspawn);



        GameObject escombro = null;
        if ( prefabsEscombros != null && prefabsEscombros.Length > 0)
        {
            GameObject prefab = prefabsEscombros[UnityEngine.Random.Range(0, prefabsEscombros.Length)];
            if (prefab != null)
            {
                
                escombro = Instantiate(prefab, posicionspawn, Quaternion.identity);
                Rigidbody2D rb = escombro.GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    rb.AddForce(direccionVientoActual * fuerzaLanzamientoEscombro * (fuerzaViento / umbralVientoEscombros), ForceMode2D.Impulse);
                    rb.AddTorque(UnityEngine.Random.Range(-15f, 15f), ForceMode2D.Impulse);

                }
                Destroy(escombro, tiempoVidaEscombro);
            }
            
        }
        escombrosGenerados++;

        if(escombro == null)
        {
            float angulo = Mathf.Atan2(direccionVientoActual.y, direccionVientoActual.x) * Mathf.Rad2Deg;
            GameObject marcadorEscombro = MarcadorVisualEntorno.Crear(
                posicionspawn,
                new Vector2(1.1f, 0.65f),
                new Color(0.75f, 0.85f, 0.95f, 0.65f),
                duracion: Mathf.Min(tiempoVidaEscombro, 1.5f),
                sortingOrder: 4,
                desvanecer: true
            );
            if (marcadorEscombro != null)
            {
                marcadorEscombro.transform.rotation = Quaternion.Euler(0f, 0f, angulo);
            }
        }


        OnEscombroGenerado?.Invoke(escombro, direccionVientoActual);
    }

    public void DetenerHuracanDeEmergencia()
    {
        if (!huracanActivo) return;
        FinalizarHuracan();
        Debug.Log("[SistemaHuracan] Detencion de emergencia ejecutada");
    }

    private void CrearAnilloMarcador(
        Vector2 centro,
        float radio,
        float grosor,
        Color color,
        float duracion,
        int sortingOrder = 2,
        int segmentos = 12)
    {
        int total = Mathf.Max(4, segmentos);
        float pasoRad = (Mathf.PI * 2f) / total;
        float largoSegmento = Mathf.Max(0.4f, (2f * Mathf.PI * radio / total) * 0.72f);

        for (int i = 0; i < total; i++)
        {
            float angRad = i * pasoRad;
            Vector2 dir = new Vector2(Mathf.Cos(angRad), Mathf.Sin(angRad));
            Vector2 pos = centro + dir * radio;

            GameObject segmento = MarcadorVisualEntorno.Crear(
                pos,
                new Vector2(largoSegmento, grosor),
                color,
                duracion,
                sortingOrder,
                desvanecer: true
            );

            if (segmento != null)
            {
                float angDeg = angRad * Mathf.Rad2Deg + 90f;
                segmento.transform.rotation = Quaternion.Euler(0f, 0f, angDeg);
            }
        }
    }

    private void EmitirVisualesFaseHuracan()
    {
        if (objetivoCentral == null || !huracanActivo) return;

        Vector2 centro = centroHuracanActual;
        float radioInterior = Mathf.Clamp(radioEfectivo * 0.22f, 2.2f, radioEfectivo * 0.45f);

        float radioPared = Mathf.Clamp(radioEfectivo * 0.62f, radioInterior + 2.5f, radioEfectivo * 0.92f);

        if (faseActual == FaseHuracan.OjoDelHuracan)
        {
            // anillo claro que puede delimitar el interior o el ojo que es relativamente mas calmo
            CrearAnilloMarcador(
                centro,
                radioInterior,
                0.28f,
                ObtenerColorFaseHuracan(0.55f),
                duracion: 1.6f,
                sortingOrder: 2,
                segmentos: 12
            );
        }
        else
        {
            // partr tormntosa: pared del ojo sumado al anillo exterior q vendria ser mas cargado


            CrearAnilloMarcador(
                centro,
                radioPared,
                rafagaViolentaActiva ? 0.5f : 0.3f,
                ObtenerColorFaseHuracan(rafagaViolentaActiva ? 0.75f : 0.45f),
                duracion: 1.4f,
                sortingOrder: 2,
                segmentos: 16
            );

            // rafacas cortas que estaran alrededor de la pared de la tormenta para subir la sensacion de tormenta
            float anguloViento = Mathf.Atan2(direccionVientoActual.y, direccionVientoActual.x) * Mathf.Rad2Deg;
            for (int i = 0; i < 3; i++)
            {
                float offsetAng = (i - 1) * 35f;
                Vector2 dir = Quaternion.Euler(0f, 0f, offsetAng) * direccionVientoActual;
                Vector2  posRafaga = centro + dir * radioPared;

                GameObject marca = MarcadorVisualEntorno.Crear(
                    posRafaga,
                    new Vector2(rafagaViolentaActiva ? 4.2f : 2.6f, 0.25f),
                    new Color(0.65f, 0.92f, 1f, rafagaViolentaActiva ? 0.7f : 0.4f),
                    duracion: 0.65f,
                    sortingOrder: 3,
                    desvanecer: true
                );

                if (marca != null)
                {
                    marca.transform.rotation = Quaternion.Euler(0f, 0f, anguloViento + offsetAng);
                }
            }
        }
    }

    private Color ObtenerColorFaseHuracan(float alfaBase = 0.55f)
    {
        Color color = faseActual switch
        {
            FaseHuracan.OjoDelHuracan => new Color(0.75f, 0.96f, 1f, alfaBase),
            FaseHuracan.ParedDelOjo => new Color(0.25f, 0.72f, 1f, alfaBase),
            FaseHuracan.Alejamiento => new Color(0.45f, 0.82f, 1f, alfaBase * 0.85f),
            _ => new Color(0.35f, 0.65f, 1f, alfaBase * 0.9f)
        };

        if (rafagaViolentaActiva && faseActual != FaseHuracan.OjoDelHuracan)
        {
            color = Color.Lerp(color, new Color(0.85f, 0.98f, 1f, alfaBase), 0.45f);
        }
        return color;
    }

}
