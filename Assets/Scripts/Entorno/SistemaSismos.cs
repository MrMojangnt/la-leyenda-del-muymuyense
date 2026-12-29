using System;
using UnityEngine;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine.Tilemaps;



public enum EstadoSismo
{
    Inactivo,
    Precursor,
    Activo, 
    Replicas
}

public enum TipoSismo
{
    Tectonico,
    Volcanico,
    Infernal
}

[Serializable]
public class DatosSismo
{
    public int id;
    public Vector2 epicentro;
    public float magnitud;
    public float radioMaximo;
    public float  duracionPrecursor;
    public float duracionPico;
    public float tiempoTranscurrido;
    public TipoSismo tipoSismo;

    public DatosSismo(
        int id,
        Vector2 epicentro,
        float magnitud,
        float radioMaximo,
        float duracionPrecursor,
        float duracionPico,
        TipoSismo tipoSismo = TipoSismo.Tectonico)
    {
        this.id = id;
        this.epicentro = epicentro;
        this.magnitud = Mathf.Clamp(magnitud, 1f, 10f);
        this.radioMaximo = Mathf.Max(5f, radioMaximo);
        this.duracionPrecursor = Mathf.Max(0.5f, duracionPrecursor);
        this.duracionPico = Mathf.Max(2f, duracionPico);
        this.tiempoTranscurrido = 0f;
        this.tipoSismo = tipoSismo;
    }

}

[Serializable]
public class OndaSismica
{
    public Vector2 epicentro;
    public float radioActual;
    public float radioMaximo;
    public float velocidadExpansion;
    public float amplitudInicial;
    public float amplitudActual;
    public bool esOndaPrimaria;

    public OndaSismica(
        Vector2 epicentro,
        float radioMaximo,
        float velocidadExpansion,
        float amplitudInicial,
        bool esOndaPrimaria = true)
    {
        this.epicentro = epicentro;
        this.radioActual = 0f;
        this.radioMaximo = Mathf.Max(5f, radioMaximo);
        this.velocidadExpansion = Mathf.Max(1f, velocidadExpansion);
        this.amplitudInicial = Mathf.Clamp01(amplitudInicial);
        this.amplitudActual = this.amplitudInicial;
        this.esOndaPrimaria = esOndaPrimaria;
    }
}

[Serializable]
public class GrientaSismica
{
    public int id;
    public Vector2 posicion;
    public float radio;
    public float duracionRestante;
    public float duracionTotal;
    public bool esInfernal;
    public GameObject objetoVisual;

    public GrientaSismica(
        int id,
        Vector2 posicion,
        float radio,
        float duracion,
        bool esInfernal = false)
    {
        this.id = id;
        this.posicion = posicion;
        this.radio = Mathf.Max(0.5f, radio);
        this.duracionTotal = Mathf.Max(2f, duracion);
        this.duracionRestante = this.duracionTotal;
        this.esInfernal = esInfernal;
        this.objetoVisual = null;
    }
}

[Serializable]
public class EscombroPendiente
{
    public Vector2 posicionImpacto;
    public float radioImpacto;
    public float tiempoCaidaRestante;
    public float danoEntidades;
    public float danoEstructuras;
    public GameObject objetoAlertaVisual;

    public EscombroPendiente(
        Vector2 posicionImpacto,
        float radioImpacto,
        float tiempoAviso,
        float danoEntidades,
        float danoEstructuras)
    {
        this.posicionImpacto = posicionImpacto;
        this.radioImpacto = Mathf.Max(0.5f, radioImpacto);
        this.tiempoCaidaRestante = Mathf.Max(0.2f, tiempoAviso);
        this.danoEntidades = Math.Max(0f, danoEntidades);
        this.danoEstructuras = Mathf.Max(0f, danoEstructuras);
        this.objetoAlertaVisual = null;
    }
}

public class SistemaSismos : MonoBehaviour
{
    public static SistemaSismos Instancia {get; private set; }

    //config de sismos automaticos
    public bool sismosAutomaticos = true;
    [Min(10f)] public float intervaloMinEntreSismos = 90;
    [Min(20f)] public float intervaloMaxEntreSismos = 210f;
    [Range(1f, 10f)] public float magnitudMinAutomatica = 3.5f;
    [Range(1f, 10f)] public float magnitudMaxAutomatica = 7.5f;

     // las duraciones y el alcance base
    [Min(1f)] public float duracionPrecursorBase = 3.5f;
    [Min(2f)] public float duracionPicoMin = 5f;
    [Min(4f)] public float duracionPicoMax = 12f;
    [Min(5f)] public  float radioBaseSismo = 25f;
    [Min(1f)] public float radioExtraPorMagnitud = 4.5f;

    //Area de generacion de los epicentro automatics
    public Vector2 centroZonalSismica = Vector2.zero;
    [Min(5f)] public float radiozonaSismica = 30f;

    // ondas sismicas en expansion
    [Min(2f)] public float velocidadOndaBase = 12;
    [Min(0.3f)] public float intervaloEmisionOndas = 1.4f;
    [Min(1)] public int maxOndasSimultaneas = 6;
    [Min(0.5f)] public float grosorFrenteOndas = 2.5f;
    [Range(0.5f, 3f)] public float exponenteAtenuacion = 1.2f;

    //vibracion de camara
    public Transform objetivoCamara; // si esgte queda vaci o usa camra.main
    [Min(0.05f)] public float amplitudMaxVibracion = 0.65f;
    [Min(1f)] public float frecuenciaVibracion = 22f;
    [Min(0.5f)] public float suavizadoVibracion = 6f;
    [Min(0.2f)] public float intervaloAlertaPrecursora = 0.9f;

    //caps y impacto el sismico en estruc y entidades
    public LayerMask capaEstructuras;
    public LayerMask capaEntidades;
    [Min(0.2f)] public float intervaloImpactoSismico = 0.75f;
    [Min(1f)] public float danoBaseEstructuras = 12f;
    [Min(1f)] public float multiplicadorDanoInfernal = 1.6f;
    [Range(0.1f, 0.95f)] public float umbralIntensidadAturdimiento = 0.45f;
    [Min(0.2f)] public float duracionAturdimientoBase = 4.5f;
    [Min(0.5f)] public float fuerzaEmpujeDesbalanceo = 4.5f;

    //grietas en el terreno
    public GameObject prefabGrieta;
    public GameObject prefabGrietaInfernal;
    [Min(1)] public int maxGrietasActivas = 18;
    [Range(0.2f, 0.95f)] public float umbralIntensidadGrieta = 0.55f;
    [Min(0.5f)] public float intercaloGeneracionGrietas = 2.0f;
    [Min(0.5f)] public float radioMinGrieta = 1.2f;
    [Min(1f)] public float radioMaxGrieta = 2.8f;
    [Min(5f)] public float duracionGrietaBase = 25f;
    [Min(1f)] public float distanciaMinEntreGrietas = 2.5f;
    [Min(0.2f)] public float intervaloPeligrosoGrietas = 0.6f;

    //derrumbes y caida de escombros

    public GameObject prefabAlertaEscombro;
    public GameObject prefabImpactoEscombro;
    [Min(1)] public int maxEscombrosPendientes = 10;
    [Range(0.2f, 0.95f)] public float umbralIntensidadescombros = 0.45f;
    [Min(0.3f)] public float intervaloEscombroBase = 1.6f;
    [Min(0.3f)] public float tiempoAvisoEscombro = 1.25f;
    [Min(0.5f)] public float radioImpactoEscombro = 1.6f;
    [Min(1f)] public float danoEscombroEntidades = 18f;
    [Min(1f)] public float danoEscombroEstructuras = 15f;
    [Min(0.5f)] public float tiempoVidaFxEscombro = 2.0f;

    //replicas automaticas y chispas sismicas
    public bool habilitarReplicas = true;
    [Range(3f, 9f)] public float magnitudMinParaReplicas = 5.5f;
    [Min(1)] public int maxReplicasPorSismo = 3;
    [Min(2f)] public float intervaloMinEntreReplicas = 4f;
    [Min(3f)] public float intervaloMaxEntreReplicas = 9f;
    [Range(0.2f, 0.8f)] public float factorIntensidadReplica = 0.55f;

    public bool generarChhispasSismicas = true;
    [Range(0.3f, 0.95f)] public float umbralIntensidadChispas = 0.6f;
    [Min(0.5f)] public float intervaloChispasSismicas = 2.2f;

    //audio sismico y depuracion
    public AudioSource fuenteAudioSismo;
    public AudioClip clipRetumboLoop;
    public AudioClip clipGrieta;
    public AudioClip clipImpactoEscombro;
     public float volumenMaxAudio = 0.85f;
     public float pitchMinAudio = 0.8f;
     public float pitchMaxAudio = 1.25f;
    public bool mostrarGizmos = true;

    //obtimizacion y rendimiento
    [Min(16)] public int tamanoBufferColisiones = 64;



    //el estado actual (solo lectura)
    public EstadoSismo estadoActual = EstadoSismo.Inactivo;
    public DatosSismo sismoActual = null;
    public float intensidadActualNormalizada = 0f; // cero a uno
    public float tiempoHastaProximoSismo = 0f;
    public int totalSismosOcurridos = 0;

    public int ondasActivasCount = 0;
    public int totalOndasEmitidas = 0;

    public Vector2 offsetVibracionActual = Vector2.zero;
    public float intensidadVibracionActual = 0f;
    public int alertasPrecursorasEmitidas = 0;

    public int estructurasAfectadasTotal = 0;
    public int entidadesaturdidasTotal = 0;

    public int grietasActivasCount = 0;
    public int totalGrietasGeneradas = 0;

    public int escombrosPendientesCount = 0;
    public int totalEscombrosCaidos = 0;

    public int replicasRestantes = 0;
    public int totalReplicasOcurridas = 0;
    public int totalChispasGeneradas = 0;



    //eventos del sistema
    public event Action<DatosSismo> OnSismoPrecursor;
    public event Action<DatosSismo> OnSismoIniciado;
    public event Action<DatosSismo> OnSismoFinalizado;
    public event Action<EstadoSismo> OnCambioEstadoSismo;

    public event Action<OndaSismica> onOndaSismicaEmitida;

    public event Action<Vector2, float> OnVibracionCamara; // offset, intensidad
    public event Action<DatosSismo, float> OnPulsoPrecursor; // sismo progresoi 0 a uno

    public event Action<Collider2D, float, TipoSismo> OnEstructuraDanadaPorSismo;
    public event Action<Collider2D, float, Vector2> OnEntidadAturdidaPorSismo; // entidad duracion y sismo

    public event Action<GrientaSismica> OnGrietaGenerada;
    public event Action<GrientaSismica> OnGrietaCerrada;
    public event Action<Collider2D, GrientaSismica> OnEntidadEnGrieta;

    public event Action<Vector2, float, float> OnAlertaEscombro; //pos, radio, tiempoAviso
    public event Action<Vector2, float, float> OnImpactoEscombro; // pos radio dano
    public event Action<Collider2D, float> OnEntidadGolpeadaPorEscombro;

    public event Action<DatosSismo, int, float> OnReplicaEjecutada; // sismo, replicas restante e intensidad
    public event Action<Vector2, bool> OnChispaSismicaGenerada;

    protected int siguienteIdSismo = 1;

    protected List<OndaSismica>  ondasActivas = new List<OndaSismica>();
    protected float temporizadorEmisionOnda = 0f;

    protected float semillaRuidox = 13.7f;
    protected float semillaRuidoY = 47.3f;
    protected float tiempoRuido = 0f;
    protected Vector3 ultimoOffsetAplicado = Vector3.zero;
    protected float temporizadorAlertaPrecursora = 0f;

    protected float temporizadorImpactoSismico = 0f;

    protected List<GrientaSismica> grietasActivas = new List<GrientaSismica>();
    protected int siguienteIdGrieta = 1;
    protected float temporizadorGrietas = 0f;
    protected float temporizadorPeligroGrietas = 0f;

    protected List<EscombroPendiente> escombrosPendientes = new List<EscombroPendiente>();
    protected float temporizadorEscombros = 0f;

    protected float temporizadorProximaReplica = 0f;
    protected float temporizadorChispas = 0f;

    protected Collider2D[] bufferColisiones;
    protected ContactFilter2D filtroColisiones;

    protected Queue<GameObject> poolGrietas = new Queue<GameObject>();
    protected Queue<GameObject> poolGrietasinfernales = new Queue<GameObject>();
    protected Queue<GameObject> poolAlertasEscombro = new Queue<GameObject>();


    //limites automaticos del mapa
    public Tilemap tilemapReferenciaMapa;
    public bool autoCalcularLimitesAlIniciar = true;
    [Range(0.2f, 1f)] public float margenInteriorMapa = 0.9f;

    private Bounds limitesMundoMapa;
    private bool tieneLimitesMapa = false;

    public void SincronizarLimitesMapa()
    {
        if(tilemapReferenciaMapa == null ) return;

        tilemapReferenciaMapa.CompressBounds();
        BoundsInt celdas = tilemapReferenciaMapa.cellBounds;
        Grid grid = tilemapReferenciaMapa.layoutGrid;

        if (grid != null && celdas.size != Vector3Int.zero)
        {
            Vector3 minMundo = grid.CellToWorld(celdas.min);
            Vector3 maxMundo = grid.CellToWorld(celdas.max);
            Vector3 centro = (minMundo + maxMundo) * 0.5f;
            Vector3 tamano = new Vector3(
                Mathf.Abs(maxMundo.x - minMundo.x),
                Mathf.Abs(maxMundo.y - minMundo.y),
                1f
            );
            limitesMundoMapa = new Bounds(centro, tamano);
            tieneLimitesMapa = true;
        }

        else if (tilemapReferenciaMapa.TryGetComponent(out TilemapRenderer renderer))
        {
            limitesMundoMapa = renderer.bounds;
            tieneLimitesMapa = true;
        }

        if (!tieneLimitesMapa) return;

        centroZonalSismica = new Vector2(limitesMundoMapa.center.x, limitesMundoMapa.center.y);
        radiozonaSismica = Mathf.Max (limitesMundoMapa.size.x, limitesMundoMapa.size.y) * 0.5f;
    }

    private Vector2 ObtenerPuntoAleatorioEnMapa(float fallbackRadio)
    {
        if (tieneLimitesMapa)
        {
            float medioX= limitesMundoMapa.extents.x * margenInteriorMapa;
            float medioY = limitesMundoMapa.extents.y * margenInteriorMapa;
            return new Vector2(
                UnityEngine.Random.Range(limitesMundoMapa.center.x - medioX, limitesMundoMapa.center.x + medioX),
                UnityEngine.Random.Range(limitesMundoMapa.center.y - medioY, limitesMundoMapa.center.y + medioY)
            );
        }
        return sismoActual.epicentro + (UnityEngine.Random.insideUnitCircle * fallbackRadio);
    }



    private void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }
        Instancia = this;

        bufferColisiones = new Collider2D[Mathf.Max(16, tamanoBufferColisiones)];
        filtroColisiones = new ContactFilter2D();
        filtroColisiones.useTriggers = true;

        if (autoCalcularLimitesAlIniciar)
        {
            SincronizarLimitesMapa();
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        ProgramarProximoSismo();
    }

    private void OnDestroy()
    {
        LimpiarEfectosActivos();
        if (Instancia == this)
        {
            Instancia = null;
        }
    }

    // Update is called once per frame
    private void Update()
    {
        float dt = Time.deltaTime;

        if (DirectorClima.Instancia != null && DirectorClima.Instancia.climaPausado) return;

        ActualizarOndasSismicas(dt);
        ActualizarVibracionCamara(dt);

        ActualizarAudioSismico(dt);

        ActualizarGrietasActivas(dt);

        ActualizarEscombrosPendientes(dt);

        if (estadoActual == EstadoSismo.Inactivo)
        {
            ActualizarTemporizadorAutomatico(dt);
            return;
        }

        ActualizarCicloSismo(dt);
        
    }

    private void LateUpdate()
    {
        Transform cam = objetivoCamara != null ? objetivoCamara : (Camera.main != null ? Camera.main.transform : null);
        if (cam == null) return;

        // se resta el temblor del frame antiguo para q la camara no falle
        cam.position -= ultimoOffsetAplicado;

        if (intensidadVibracionActual > 0.005f)
        {
            ultimoOffsetAplicado = new Vector3(offsetVibracionActual.x, offsetVibracionActual.y, 0f);
            cam.position += ultimoOffsetAplicado;

        }
        else
        {
            ultimoOffsetAplicado = Vector3.zero;
        }
    }

    protected void ProgramarProximoSismo()
    {

        float min = Mathf.Min(intervaloMinEntreSismos, intervaloMaxEntreSismos);
        float max = Mathf.Max(intervaloMinEntreSismos, intervaloMaxEntreSismos);
        tiempoHastaProximoSismo = UnityEngine.Random.Range(min, max);
    }

    private void ActualizarTemporizadorAutomatico(float dt)
    {
        if (!sismosAutomaticos) return;

        tiempoHastaProximoSismo -= dt;
        if (tiempoHastaProximoSismo <= 0f)
        {
            Vector2 epicentroAleatorio = centroZonalSismica + (UnityEngine.Random.insideUnitCircle * radiozonaSismica);
            float magnitud = UnityEngine.Random.Range(magnitudMinAutomatica, magnitudMaxAutomatica);
            IniciarSismo(epicentroAleatorio, magnitud, TipoSismo.Tectonico);
        }
    }

    public bool IniciarSismo(Vector2 epicentro, float magnitud, TipoSismo tipo = TipoSismo.Tectonico)
    {
        if(estadoActual != EstadoSismo.Inactivo) return false;

        float magClamped = Mathf.Clamp(magnitud, 1f, 10f);
        float radio = radioBaseSismo + (magClamped * radioExtraPorMagnitud);
        float duracionPico = Mathf.Lerp(duracionPicoMin, duracionPicoMax, (magClamped - 1f) / 9f);

        sismoActual = new DatosSismo(
            siguienteIdSismo++,
            epicentro,
            magClamped,
            radio, 
            duracionPrecursorBase,
            duracionPico,
            tipo
        );

        temporizadorEmisionOnda = 0f;
        temporizadorAlertaPrecursora = 0f;
        temporizadorImpactoSismico = 0f;

        temporizadorGrietas = 0f;

        temporizadorEscombros = 0f;

        replicasRestantes = 0;
        temporizadorProximaReplica = 0f;
        temporizadorChispas = 0f;

        totalSismosOcurridos++;
        CambiarEstado(EstadoSismo.Precursor);
        OnSismoPrecursor?.Invoke(sismoActual);

        Color colorEpicentro = tipo == TipoSismo.Infernal ? new Color(0.75f, 0.15f, 0.9f, 0.35f) : new Color(0.95f, 0.55f, 0.15f, 0.30f);

        MarcadorVisualEntorno.Crear(
            epicentro,
            Vector2.one * Mathf.Min(radio, 6f),
            colorEpicentro,
            duracion: duracionPrecursorBase + 1.5f,
            sortingOrder: 1,
            desvanecer: true
        );

        return true;
    }

    protected virtual void ActualizarCicloSismo(float dt)
    {
        if (sismoActual == null)
        {
            CambiarEstado(EstadoSismo.Inactivo);
            return;
        }

        sismoActual.tiempoTranscurrido += dt;

        if (estadoActual == EstadoSismo.Precursor)
        {

            float progreso = Mathf.Clamp01(sismoActual.tiempoTranscurrido / sismoActual.duracionPrecursor);
            intensidadActualNormalizada = progreso * 0.25f;
            EvaluarAlertaPrecursora(progreso, dt);

            if (sismoActual.tiempoTranscurrido >= sismoActual.duracionPrecursor)
            {
                sismoActual.tiempoTranscurrido = 0f;
                CambiarEstado(EstadoSismo.Activo);
                OnSismoIniciado?.Invoke(sismoActual);
            }
        }
        else if (estadoActual == EstadoSismo.Activo)
        {
            float progreso = Mathf.Clamp01(sismoActual.tiempoTranscurrido / sismoActual.duracionPico);
            //curva suave, esta sube rapido al inicio y decae hacia el final
            float curva = Mathf.Sin(progreso * Mathf.PI);
            intensidadActualNormalizada = Mathf.Clamp01(curva * (sismoActual.magnitud / 10f));

            EvaluarEmisionOndas(dt);
            EvaluarImpactoSismico(dt);

            EvaluarGeneracionGrietas(dt);

            EvaluarGeneracionEscombros(dt);

            EvaluarChispasSismicas(dt);

            if (sismoActual.tiempoTranscurrido >= sismoActual.duracionPico)
            {
                if (habilitarReplicas && sismoActual.magnitud >= magnitudMinParaReplicas)
                {
                    IniciarFaseReplicas();
                }
                else
                {
                    FinalizarSismoActual();
                }
            }
        }
        else if (estadoActual == EstadoSismo.Replicas)
        {
            ActualizarFaseReplicas(dt);
        }
    }

    protected void FinalizarSismoActual()
    {
        DatosSismo finalizado = sismoActual;
        sismoActual = null;
        intensidadActualNormalizada = 0f;

        CambiarEstado(EstadoSismo.Inactivo);
        ProgramarProximoSismo();

        if (finalizado != null)
        {
            OnSismoFinalizado?.Invoke(finalizado);
        }
    }

    protected void CambiarEstado(EstadoSismo nuevoEstado)
    {
        if (estadoActual == nuevoEstado) return;
        estadoActual = nuevoEstado;
        OnCambioEstadoSismo?.Invoke(estadoActual);
    }

    protected void EvaluarEmisionOndas(float dt)
    {
        if (sismoActual == null) return;
        if (ondasActivas.Count >= maxOndasSimultaneas) return;

        temporizadorEmisionOnda += dt;
        float intervaloEfectivo = Mathf.Max(0.4f, intervaloEmisionOndas / Mathf.Max(0.5f, intensidadActualNormalizada + 0.5f));

        if(temporizadorEmisionOnda < intervaloEfectivo) return;
        temporizadorEmisionOnda = 0f;

        bool esPrimaria = (totalOndasEmitidas % 2 == 0);
        float velocidad = esPrimaria ? velocidadOndaBase * 1.25f : velocidadOndaBase * 0.85f;
        float amplitud = Mathf.Clamp01(intensidadActualNormalizada * (esPrimaria ? 0.85f : 1.15f));

        EmitirOndaSismica(sismoActual.epicentro, sismoActual.radioMaximo, velocidad, amplitud, esPrimaria); 
    }

    public void EmitirOndaSismica(
        Vector2 epicentro,
        float radioMaximo,
        float velocidad,
        float amplitud,
        bool esPrimaria = true)
    {
        
        OndaSismica nuevaOnda = new OndaSismica(epicentro, radioMaximo, velocidad, amplitud, esPrimaria);
        ondasActivas.Add(nuevaOnda);
        ondasActivasCount = ondasActivas.Count;
        totalOndasEmitidas++;
        
        
        onOndaSismicaEmitida?.Invoke(nuevaOnda);
    }

    protected void ActualizarOndasSismicas(float dt)
    {
        if (ondasActivas.Count == 0)
        {
            ondasActivasCount = 0;
            return; 
        }

        for (int i = ondasActivas.Count - 1; i >= 0; i--)
        {
            OndaSismica onda = ondasActivas[i];
            onda.radioActual += onda.velocidadExpansion * dt;

            float progreso = Mathf.Clamp01(onda.radioActual / onda.radioMaximo);
            onda.amplitudActual = onda.amplitudInicial * Mathf.Pow(1f - progreso, exponenteAtenuacion);


            if (onda.radioActual >= onda.radioMaximo || onda.amplitudActual <= 0.01f)
            {
                ondasActivas.RemoveAt(i);
            }
        }
        ondasActivasCount = ondasActivas.Count;
    }
    
    public float ObtenerIntensidadEnPosicion(Vector2 posicion)
    {
        float intensidadBase = 0f; 
        if (sismoActual != null && estadoActual != EstadoSismo.Inactivo)
        {
            float distancia = Vector2.Distance(posicion, sismoActual.epicentro);
            if (distancia <= sismoActual.radioMaximo)
            {
                float factorDistancia = 1f - Mathf.Clamp01(distancia/Mathf.Max(0.01f, sismoActual.radioMaximo));
                intensidadBase = intensidadActualNormalizada * Mathf.Pow(factorDistancia, exponenteAtenuacion);
            }
        }

        float bonusOnda = 0f;
        foreach (OndaSismica onda in ondasActivas)
        {
            float distAlCentro = Vector2.Distance(posicion, onda.epicentro);
            float distAlFrente = Mathf.Abs(distAlCentro - onda.radioActual);

            if (distAlFrente <= grosorFrenteOndas)
            {
                float factorFrente = 1f - (distAlFrente / grosorFrenteOndas);
                bonusOnda += onda.amplitudActual * factorFrente * 0.5f;
            }

        }
        return Mathf.Clamp01(intensidadBase + bonusOnda);
    }

    public bool EstaDentroDeFrenteDeOnda(Vector2 posicion)
    {
        foreach (OndaSismica onda in ondasActivas)
        {
            float distAlCentro = Vector2.Distance(posicion, onda.epicentro);
            if (Mathf.Abs(distAlCentro - onda.radioActual) <= grosorFrenteOndas)
            return true;
        }
        return false;
    }

    public void AsignarObjetivoCamara(Transform nuevoObjetivo)
    {
        objetivoCamara = nuevoObjetivo;
    }
    protected Vector2 ObtenerPosicionReferenciaCamara()
    {
        if (objetivoCamara != null) return objetivoCamara.position;
        if (Camera.main != null) return Camera.main.transform.position;
        return transform.position;
    }
    protected void ActualizarVibracionCamara(float dt)
    {
        Vector2 posReferencia = ObtenerPosicionReferenciaCamara();
        float intensidadObjetivo = ObtenerIntensidadEnPosicion(posReferencia);

        if (estadoActual == EstadoSismo.Activo)
        {
            intensidadObjetivo = Mathf.Max(intensidadObjetivo, intensidadActualNormalizada * 0.65f);
        }

        intensidadVibracionActual = Mathf.MoveTowards(
            intensidadVibracionActual,
            intensidadObjetivo,
            suavizadoVibracion * dt
        );

        if (intensidadVibracionActual <= 0.005f)
        {
            offsetVibracionActual = Vector2.zero;
            return;
        }

        tiempoRuido += dt * frecuenciaVibracion;
        float ruidoX = (Mathf.PerlinNoise(semillaRuidox, tiempoRuido) * 2f) -1f;
        float ruidoY = (Mathf.PerlinNoise(semillaRuidoY, tiempoRuido) * 2f) -1f;

        float amplitud = amplitudMaxVibracion * intensidadVibracionActual;
        offsetVibracionActual = new Vector2(ruidoX, ruidoY) * amplitud;

        OnVibracionCamara?.Invoke(offsetVibracionActual, intensidadVibracionActual);
    }

    protected void EvaluarAlertaPrecursora(float progresoPrecursor, float dt)
    {
        if (sismoActual == null) return;

        temporizadorAlertaPrecursora += dt;
        if (temporizadorAlertaPrecursora < intervaloAlertaPrecursora) return;

        temporizadorAlertaPrecursora = 0f;
        alertasPrecursorasEmitidas++;
        OnPulsoPrecursor?.Invoke(sismoActual, progresoPrecursor);

    }

    public Vector2 ObtenerOffsetVibracion()
    {
        return offsetVibracionActual;
    }

    protected void EvaluarImpactoSismico(float dt)
    {
        if (sismoActual == null) return;

        temporizadorImpactoSismico += dt;
        if (temporizadorImpactoSismico < intervaloImpactoSismico) return;
        temporizadorImpactoSismico = 0f;

        AplicarDanoEstructuras();
        AplicarAturdimientoEntidades();
    }

    protected void AplicarDanoEstructuras()
    {
        if (capaEstructuras.value == 0 || sismoActual == null) return;

        int cantidad = ObtenerColisionadoresEnRadio(sismoActual.epicentro, sismoActual.radioMaximo, capaEstructuras);
        float multiTipo =sismoActual.tipoSismo ==  TipoSismo.Infernal ? multiplicadorDanoInfernal : 1f;

        for (int i = 0; i < cantidad; i++)
        {
            Collider2D col = bufferColisiones[i];

            if (col == null) continue;

            float intensidadLocal = ObtenerIntensidadEnPosicion(col.transform.position);
            if (intensidadLocal <= 0.05f) continue;

            float danoFinal = danoBaseEstructuras * intensidadLocal * multiTipo;
            estructurasAfectadasTotal++;
            OnEstructuraDanadaPorSismo?.Invoke(col, danoFinal, sismoActual.tipoSismo);
        }
    }

    protected void AplicarAturdimientoEntidades()
    {
        if (capaEntidades.value == 0 || sismoActual == null) return;

        int cantidad = ObtenerColisionadoresEnRadio(sismoActual.epicentro, sismoActual.radioMaximo, capaEntidades);

        for (int i = 0; i < cantidad; i++)
        {
            Collider2D col = bufferColisiones [i];

            if (col == null) continue;

            Vector2 posEntidad = col.transform.position;
            float intensidadLocal = ObtenerIntensidadEnPosicion(posEntidad);

            if (intensidadLocal < umbralIntensidadAturdimiento) continue;

            float duracion = duracionAturdimientoBase * Mathf.Lerp(0.6f, 1.8f, intensidadLocal);
            Vector2 dirDesdeEpicentro = (posEntidad - sismoActual.epicentro).normalized;
            if (dirDesdeEpicentro.sqrMagnitude < 0.01f)
            {
                dirDesdeEpicentro = UnityEngine.Random.insideUnitCircle.normalized;
            }

            Vector2 vectorEmpuje = dirDesdeEpicentro * (fuerzaEmpujeDesbalanceo * intensidadLocal);

            Rigidbody2D rb = col.attachedRigidbody;
            if (rb != null)
            {
                rb.AddForce(vectorEmpuje, ForceMode2D.Impulse); 
            }


            entidadesaturdidasTotal++;
            OnEntidadAturdidaPorSismo?.Invoke(col, duracion, vectorEmpuje);
        }
    }

    protected void EvaluarGeneracionGrietas(float dt)
    {
        if (sismoActual == null) return;
        if (grietasActivas.Count >= maxGrietasActivas) return;
        if (intensidadActualNormalizada < umbralIntensidadGrieta) return;

        temporizadorGrietas += dt;
        if (temporizadorGrietas < intercaloGeneracionGrietas) return;
        temporizadorGrietas = 0f;

        float alcance = sismoActual.radioMaximo * 0.75f;
        Vector2 posicionCandidata = ObtenerPuntoAleatorioEnMapa(sismoActual.radioMaximo * 0.75f);

        if (ExisteGrietaCerca(posicionCandidata)) return;
        
        float radio = UnityEngine.Random.Range(radioMinGrieta, radioMaxGrieta);
        bool esInfernal = sismoActual.tipoSismo == TipoSismo.Infernal;

        GenerarGrietaEnPosicion(posicionCandidata, radio, duracionGrietaBase, esInfernal); 

    }

    public GrientaSismica GenerarGrietaEnPosicion(Vector2 posicion, float radio, float duracion, bool esInfernal = false)
    {
        if (grietasActivas.Count >= maxGrietasActivas) return null;

        GrientaSismica nuevaGrieta = new GrientaSismica(siguienteIdGrieta++, posicion, radio, duracion, esInfernal);

        bool usarInfernal = esInfernal && prefabGrietaInfernal != null;
        GameObject prefabUsar = usarInfernal ? prefabGrietaInfernal : prefabGrieta;
        Queue<GameObject> poolUsar = usarInfernal ? poolGrietasinfernales : poolGrietas;

        if (prefabUsar != null)
        {
            nuevaGrieta.objetoVisual = ObtenerDelPool (poolUsar, prefabUsar, posicion);
            nuevaGrieta.objetoVisual.transform.localScale = Vector3.one * Mathf.Clamp(radio * 2f, 2.5f, 9f);
        }
        else
        {
            Color colorGrieta = esInfernal ? new Color(1f, 0.1f, 0.9f, 0.85f) : new Color(1f, 0.45f, 0.05f, 0.85f);

            Vector2 tamanoGrieta = new Vector2(
                Mathf.Clamp(radio * 30f, 20f, 50f), // para el largo de fisura testeo
                Mathf.Clamp(radio * 0.9f, 1.2f, 3.2f) // para el grosor de la fisura o grieta testeo
            );

            GameObject marcadorGrieta = MarcadorVisualEntorno.Crear(
                posicion,
                tamanoGrieta,
                colorGrieta,
                duracion: Mathf.Max(duracion, 60f),
                sortingOrder: 5,
                desvanecer: true
            );

            if (marcadorGrieta != null)
            {
                marcadorGrieta.transform.rotation = Quaternion.Euler(
                    0f,
                    0f,
                    UnityEngine.Random.Range(-35f, 35f)
                );
            }
        }

        grietasActivas.Add(nuevaGrieta);
        grietasActivasCount = grietasActivas.Count;
        totalGrietasGeneradas++;

        ReproducirEfectoSismico(clipGrieta, 0.75f);

        OnGrietaGenerada?.Invoke(nuevaGrieta);
        return nuevaGrieta;
    }

    protected void ActualizarGrietasActivas(float dt)
    {
        if (grietasActivas.Count == 0)
        {
            grietasActivasCount = 0;
            return;
        }

        for(int i = grietasActivas.Count - 1; i >= 0; i--)
        {
            GrientaSismica grieta = grietasActivas[i];
            grieta.duracionRestante -= dt;

            if (grieta.duracionRestante <= 0f)
            {
                Queue<GameObject> poolUsar = (grieta.esInfernal && prefabGrietaInfernal != null) ? poolGrietasinfernales : poolGrietas;
                DevolverAlPool(poolUsar, grieta.objetoVisual);

                grietasActivas.RemoveAt(i);
                OnGrietaCerrada?.Invoke(grieta);
            }
        }

        grietasActivasCount = grietasActivas.Count;

        if (capaEntidades.value == 0 || grietasActivas.Count == 0) return;

        temporizadorPeligroGrietas += dt;
        if (temporizadorPeligroGrietas < intervaloPeligrosoGrietas) return;
        temporizadorPeligroGrietas = 0f;

        foreach (GrientaSismica grieta in grietasActivas)
        {
            int cantidad = ObtenerColisionadoresEnRadio(grieta.posicion, grieta.radio, capaEntidades);
            for (int i = 0; i < cantidad; i++)
            {
                Collider2D col = bufferColisiones[i];
                if (col == null) continue;
                OnEntidadEnGrieta?.Invoke(col, grieta);
            }
        }

    }

    protected void EvaluarGeneracionEscombros(float dt)
    {
        if (sismoActual == null) return;
        if (escombrosPendientes.Count >= maxEscombrosPendientes) return;
        if (intensidadActualNormalizada < umbralIntensidadescombros) return;

        temporizadorEscombros += dt;
        float intervaloEfectivo = Mathf.Max(0.35f, intervaloEscombroBase / Mathf.Max(0.5f, intensidadActualNormalizada + 0.5f));

        if (temporizadorEscombros < intervaloEfectivo) return;
        temporizadorEscombros = 0f;

        float alcance = sismoActual.radioMaximo * 0.85f;
        Vector2 puntoImpacto = ObtenerPuntoAleatorioEnMapa(sismoActual.radioMaximo * 0.85f);

        float multiTipo = sismoActual.tipoSismo == TipoSismo.Infernal ? multiplicadorDanoInfernal : 1f;
        ProgramarCaidaEscombro(
            puntoImpacto,
            radioImpactoEscombro,
            tiempoAvisoEscombro,
            danoEscombroEntidades * multiTipo,
            danoEscombroEstructuras * multiTipo
        );
    }

    public EscombroPendiente ProgramarCaidaEscombro(
        Vector2 posicion,
        float radio,
        float tiempoAviso,
        float danoEntidades,
        float danoEstructuras)
    {
        if (escombrosPendientes.Count >= maxEscombrosPendientes) return null;

        EscombroPendiente nuevo = new EscombroPendiente(posicion, radio, tiempoAviso, danoEntidades, danoEstructuras);

        if (prefabAlertaEscombro != null)
        {
            
            nuevo.objetoAlertaVisual = ObtenerDelPool(poolAlertasEscombro, prefabAlertaEscombro, posicion);

            nuevo.objetoAlertaVisual.transform.localScale = Vector3.one * Mathf.Clamp(radio, 0.5f, 3f);
        }

        GameObject alertaMarcador = null;
        if (prefabAlertaEscombro == null)
        {
            alertaMarcador = MarcadorVisualEntorno.Crear(
                posicion,
                Vector2.one * Mathf.Clamp(radio * 1.6f, 0.8f, 3.2f),
                new Color(1f, 0.75f, 0.15f, 0.35f),
                duracion: tiempoAviso,
                sortingOrder: 3,
                desvanecer: false
            );
            Destroy(alertaMarcador, tiempoAviso);
        }

        escombrosPendientes.Add(nuevo);
        escombrosPendientesCount = escombrosPendientes.Count;

        OnAlertaEscombro?.Invoke(posicion, radio, tiempoAviso);
        return nuevo;
    }

    protected void ActualizarEscombrosPendientes(float dt)
    {
        if (escombrosPendientes.Count == 0)
        {
            escombrosPendientesCount = 0;
            return;
        }

        for (int i = escombrosPendientes.Count - 1; i >= 0; i--)
        {
            EscombroPendiente escombro = escombrosPendientes[i];
            escombro.tiempoCaidaRestante -= dt;

            if (escombro.tiempoCaidaRestante <= 0f)
            {
                EjecutarImpactoEscombro(escombro);
                escombrosPendientes.RemoveAt(i);
            }
        }
        escombrosPendientesCount = escombrosPendientes.Count;
    }

    protected void EjecutarImpactoEscombro(EscombroPendiente escombro)
    {
        if (escombro.objetoAlertaVisual != null)
        {
            DevolverAlPool(poolAlertasEscombro ,  escombro.objetoAlertaVisual);
        }
        if (prefabImpactoEscombro != null)
        {
            GameObject fx = Instantiate(prefabImpactoEscombro, escombro.posicionImpacto, Quaternion.identity);
            Destroy(fx, tiempoVidaFxEscombro);
        }

        MarcadorVisualEntorno.Crear(
            escombro.posicionImpacto,
            Vector2.one * Mathf.Clamp(escombro.radioImpacto * 1.4f, 0.8f, 3f),
            new Color(0.55f, 0.45f, 0.35f, 0.75f),
            duracion: 0.6f,
            sortingOrder: 4,
            desvanecer: true
        );

        if (capaEntidades.value != 0)
        {
            int cantidad = ObtenerColisionadoresEnRadio(escombro.posicionImpacto, escombro.radioImpacto, capaEntidades);
            for (int i = 0; i < cantidad; i++)
            {
                Collider2D col = bufferColisiones[i];
                if (col == null) continue;
                OnEntidadGolpeadaPorEscombro?.Invoke(col, escombro.danoEntidades);
            }

        }
        if (capaEstructuras.value != 0)
        {
            int cantidad = ObtenerColisionadoresEnRadio(escombro.posicionImpacto, escombro.radioImpacto, capaEstructuras);
            TipoSismo tipo = sismoActual != null ? sismoActual.tipoSismo : TipoSismo.Tectonico;
            for (int i = 0; i < cantidad; i++)
            {
                Collider2D col = bufferColisiones[i];
                if (col == null) continue;
                estructurasAfectadasTotal++;
                OnEstructuraDanadaPorSismo?.Invoke(col, escombro.danoEstructuras, tipo);
            }
        }

        ReproducirEfectoSismico(clipImpactoEscombro, 0.85f);

        totalEscombrosCaidos++;
        OnImpactoEscombro?.Invoke(escombro.posicionImpacto, escombro.radioImpacto, escombro.danoEntidades);
    }

    protected bool ExisteGrietaCerca(Vector2 posicion)
    {
        foreach (GrientaSismica grieta in grietasActivas)
        {
            if (Vector2.Distance(grieta.posicion, posicion) < distanciaMinEntreGrietas)
                return true;
        }

        return false;
    }

    protected void IniciarFaseReplicas()
    {
        if (sismoActual == null)
        {
            FinalizarSismoActual();
            return;
        }


        float factorMag =Mathf.InverseLerp(magnitudMinParaReplicas, 10f, sismoActual.magnitud);
        replicasRestantes = Mathf.Clamp(Mathf.RoundToInt(Mathf.Lerp(1f, maxReplicasPorSismo, factorMag)), 1, maxReplicasPorSismo);

        float min = Mathf.Min(intervaloMinEntreReplicas, intervaloMaxEntreReplicas);
        float max = Mathf.Max(intervaloMinEntreReplicas, intervaloMaxEntreReplicas);
        temporizadorProximaReplica = UnityEngine.Random.Range(min, max);

        intensidadActualNormalizada = 0.08f;
        CambiarEstado(EstadoSismo.Replicas);
    }

    protected void ActualizarFaseReplicas(float dt)
    {
        if (sismoActual == null || replicasRestantes <= 0)
        {
            
            FinalizarSismoActual();
            return;
        }
        intensidadActualNormalizada = Mathf.MoveTowards(intensidadActualNormalizada, 0.04f, 0.35f * dt);
        temporizadorProximaReplica -= dt;

        if (temporizadorProximaReplica <= 0f)
        {
            EjecutarReplica();
        }

        
    }

    protected void EjecutarReplica()
    {
        if (sismoActual == null) return;

        replicasRestantes--;
        totalReplicasOcurridas++;

        float intensidadReplica = Mathf.Clamp01((sismoActual.magnitud / 10f) * factorIntensidadReplica);
        intensidadActualNormalizada = intensidadReplica;

        Vector2 epicentroReplica = sismoActual.epicentro + (UnityEngine.Random.insideUnitCircle * (sismoActual.radioMaximo * 0.25f));
        EmitirOndaSismica(
            epicentroReplica,
            sismoActual.radioMaximo * 0.8f,
            velocidadOndaBase * 1.1f,
            intensidadReplica,
            false
        );
        OnReplicaEjecutada?.Invoke(sismoActual, replicasRestantes, intensidadReplica);

        if (replicasRestantes <= 0)
        {
            FinalizarSismoActual();
            return;
        }

        float min = Mathf.Min(intervaloMinEntreReplicas, intervaloMaxEntreReplicas);
        float max = Mathf.Max(intervaloMinEntreReplicas, intervaloMaxEntreReplicas);

        temporizadorProximaReplica = UnityEngine.Random.Range(min, max);
    }

    protected void EvaluarChispasSismicas(float dt)
    {
        if (!generarChhispasSismicas || sismoActual == null) return;
        if (intensidadActualNormalizada < umbralIntensidadChispas) return;

        temporizadorChispas += dt;
        if (temporizadorChispas < intervaloChispasSismicas) return;
        temporizadorChispas = 0f;

        Vector2 puntoChispa = sismoActual.epicentro + (UnityEngine.Random.insideUnitCircle * (sismoActual.radioMaximo * 0.65f));
        bool esInfernal = sismoActual.tipoSismo == TipoSismo.Infernal || sismoActual.tipoSismo == TipoSismo.Volcanico;

        totalChispasGeneradas++;
        OnChispaSismicaGenerada?.Invoke(puntoChispa, esInfernal);
    }
    protected void ActualizarAudioSismico(float dt)
    {
        if (fuenteAudioSismo == null || clipRetumboLoop == null) return;
        
        float intensidad = Mathf.Max(intensidadVibracionActual, intensidadActualNormalizada * 0.5f);

        if (intensidad > 0.02f)
        {
            if (fuenteAudioSismo.clip != clipRetumboLoop)
            {
                fuenteAudioSismo.clip = clipRetumboLoop;
                fuenteAudioSismo.loop = true;
            }

            if (!fuenteAudioSismo.isPlaying)
            {
                fuenteAudioSismo.Play();
            }
            float volumenObjetivo = intensidad * volumenMaxAudio;
            fuenteAudioSismo.volume = Mathf.MoveTowards(fuenteAudioSismo.volume, volumenObjetivo, 2.5f * dt);
            fuenteAudioSismo.pitch = Mathf.Lerp(pitchMinAudio, pitchMaxAudio, intensidad);

        }
        else if (fuenteAudioSismo.isPlaying)
        {
            fuenteAudioSismo.volume = Mathf.MoveTowards(fuenteAudioSismo.volume, 0f, 3f * dt);
            if (fuenteAudioSismo.volume <= 0.01f)
            {
                fuenteAudioSismo.Stop();
            }
        }
        
    }

    protected void ReproducirEfectoSismico(AudioClip clip, float volumen = 0.75f)
    {
        if (fuenteAudioSismo == null || clip == null) return;
        fuenteAudioSismo.PlayOneShot(clip, Mathf.Clamp01(volumen * volumenMaxAudio));
    }

    // consultas espaciales
    public bool HaySismoActivo()
    {
        return estadoActual != EstadoSismo.Inactivo && sismoActual != null;
    }

    public bool EstaEnZonaPeligroSismico(Vector2 posicion, float umbral = 0.2f)
    {
        return ObtenerIntensidadEnPosicion(posicion) >= umbral;
    }

    public bool EstaSobreGrieta(Vector2 posicion)
    {
        foreach (GrientaSismica grieta in grietasActivas)
        {
            if (Vector2.Distance(posicion, grieta.posicion) <= grieta.radio)
                return true;
        }
        return false;
    }

    public bool HayEscombroPorCaerEn(Vector2 posicion, float margenExtra = 0.5f)
    {
        foreach (EscombroPendiente escombro in escombrosPendientes)
        {
            if (Vector2.Distance(posicion, escombro.posicionImpacto) <= escombro.radioImpacto + margenExtra)
                return true;
        }
        return false;
    }
    public Vector2 ObtenerDireccionEscapeEpicentro(Vector2 posicion)
    {
        if (sismoActual == null) return Vector2.zero;
        Vector2 dir = posicion - sismoActual.epicentro;
        return dir.sqrMagnitude > 0.01f ? dir.normalized : Vector2.right;
    }
    public string ObtenerResumenestado()
    {
        if (sismoActual == null)
        {
            return $"Estado: {estadoActual} | Proxximo en: {tiempoHastaProximoSismo:F1}s | Grietas; {grietasActivasCount}";
        }
        return $"Estado: {estadoActual} | Mag: {sismoActual.magnitud:F1}({sismoActual.tipoSismo}) | Intensidad: {intensidadActualNormalizada:P0} | Ondas: {ondasActivasCount} | Grietas: {grietasActivasCount}";
    }

    public void DetenerSismoActual(bool limpiarTerreno = false)
    {
        if (sismoActual != null)
        {
            FinalizarSismoActual();
        }
        else
        {
            CambiarEstado(EstadoSismo.Inactivo);
            intensidadActualNormalizada = 0f;
        }

        replicasRestantes = 0;
        offsetVibracionActual = Vector2.zero;
        intensidadActualNormalizada = 0f;

        if (fuenteAudioSismo != null && fuenteAudioSismo.isPlaying)
        {
            fuenteAudioSismo.Stop();
        }

        if (limpiarTerreno)
        {
            LimpiarEfectosActivos();
        }
    }

    public void LimpiarEfectosActivos()
    {
        ondasActivas.Clear();
        ondasActivasCount = 0;

        foreach (GrientaSismica grieta in grietasActivas)
        {
            Queue<GameObject> poolUsar = (grieta.esInfernal && prefabGrietaInfernal != null ) ? poolGrietasinfernales : poolGrietas;
            DevolverAlPool(poolUsar, grieta.objetoVisual);
        }
        grietasActivas.Clear();
        grietasActivasCount = 0;

        foreach (EscombroPendiente esocmbro in escombrosPendientes)
        {
            DevolverAlPool(poolAlertasEscombro, esocmbro.objetoAlertaVisual);
        }
        escombrosPendientes.Clear();
        escombrosPendientesCount = 0;
    }

    protected int ObtenerColisionadoresEnRadio(Vector2 centro, float radio, LayerMask capa)
    {
        if (bufferColisiones == null || bufferColisiones.Length != tamanoBufferColisiones)
        {
            bufferColisiones = new Collider2D[Mathf.Max(16, tamanoBufferColisiones)];
        }

        filtroColisiones.SetLayerMask(capa);
        return Physics2D.OverlapCircle(centro, radio, filtroColisiones, bufferColisiones);
    }

    protected GameObject ObtenerDelPool(Queue<GameObject> pool, GameObject prefab, Vector2 posicion)
    {
        if (prefab == null) return null;

        while (pool.Count > 0)
        {
            GameObject reciclado = pool.Dequeue();
            if (reciclado != null)
            {
                reciclado.transform.SetPositionAndRotation(posicion, Quaternion.identity);
                reciclado.SetActive(true);
                return reciclado;
            }
        }
        return Instantiate(prefab, posicion, Quaternion.identity, transform);
    }

    protected void DevolverAlPool(Queue<GameObject> pool, GameObject objeto)
    {
        if (objeto == null) return;
        objeto.SetActive(false);
        pool.Enqueue(objeto);
    }

    [ContextMenu("Debug/Inicar Sismo Tectonico (Mag 6.5)")]
    private void DebugIniciarSismoTectonico()
    {
        IniciarSismo(centroZonalSismica, 6.5f, TipoSismo.Tectonico);
    }

    [ContextMenu("Debug/Detener Limpiar Todo")]
    private void DebugDetenerYLimpiar()
    {
        DetenerSismoActual(true);
    }
}




