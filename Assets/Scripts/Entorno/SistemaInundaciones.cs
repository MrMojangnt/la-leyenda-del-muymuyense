using UnityEngine;
using System.Collections.Generic;
using System;
using Unity.VisualScripting;
using System.Diagnostics.Contracts;
using Unity.Burst.CompilerServices;
using UnityEngine.Rendering;
using System.Data.Common;
using JetBrains.Annotations;



public enum SeveridadInundacion
{
    Seco,
    Humedo,
    Encharcamiento,
    InundacionModerada,
    InundacionSevera,
    DesbordeCritico
    

}

public enum TipoOrigenInundacion
{
    LluviaAcumulada,
    Tormenta,
    Huracan,
    DesbordeRio,
    InundacionRelampago,
    Manual
}

public enum FaseEventoInundacion
{
    Inactivo,
    Acumulacion, 
    Pico,
    Drenaje, 
    Finalizado
}

public enum TipoElementoAfectadoAgua
{
    Cosecha,
    VegetacionSilvestre,
    EstructuraMadera,
    FogataOFuego,
    ObjetoSuelto,
    EntidadViva
}

public enum EstadoElementoSumergido
{
    Saludable,
    EstresHidrico,
    DanadoPorAgua,
    PodridoOMuerto
}

public enum MotivoFinInundacion
{
    Ninguno,
    DrenajeNatural,
    EvaporacionPorSequia,
    CanceladoManualmente,
    LimpiezaEscena
}

[Serializable]
public class ZonaInundable
{
    public string idZona;
    public string nombreVisible;
    public BoxCollider2D volumenZona;
    public Transform planoAgua;

    [Header("Alturas del Agua (Mundo Y)")]
    public float alturaBaseSeca = 0f;
    public float alturaMaximaInundacion = 3.5f;
    public bool desactivarPlanoSiSeco = true;

    [Header("Propiedades hidrologicas")]

    [Min(0.05f)] public float multiplicadorAcumulacion = 1f;
    [Min(0.01f)] public float tasaDrenajeBase = 0.08f;
    [Min(0.01f)] public float tasaSecadoLodo = 0.04f;
    public bool esZonaDeRio = false;
    public bool propensaADesborde = true;

    [Header("Corriente y arrastre")]
    public Vector3 direccionCorriente = Vector3.forward;
    [Min(0f)] public float fuerzaCorrienteBase = 2.5f;


    [Header("estado en tiempo real(solo lectura)")]
    [Range(0f, 1f)] public float nivelNormalizado = 0f;
    public float alturaActualAgua = 0f;
    public float alturaMaximaRegistrada = 0f;
    [Range(0f, 1f)] public float nivelLodoResidual = 0f;
    public SeveridadInundacion severidadActual =SeveridadInundacion.Seco;
    public float tiempoInundadaContinua = 0f;

    public float ProfundidadActual => Mathf.Max(0f, alturaActualAgua - alturaBaseSeca);
    public float CapacidadVertical => Mathf.Max(0.1f, alturaMaximaInundacion - alturaBaseSeca);
    public bool EstaInundada => nivelNormalizado > 0.02f;


    public ZonaInundable(string idZona, string nombreVisible)
    {
        this.idZona = idZona;
        this.nombreVisible = nombreVisible;
        this.alturaBaseSeca = 0f;
        this.alturaMaximaInundacion = 3.5f;
        this.multiplicadorAcumulacion = 1f;
        this.tasaDrenajeBase = 0.08f;
        this.tasaSecadoLodo = 0.04f;
        this.direccionCorriente = Vector3.forward;
        this.fuerzaCorrienteBase = 2.5f;
    }


}

[Serializable]
public class ElementoAfectadoAgua
{
    public string idElemento;
    public Transform objetivo;
    public TipoElementoAfectadoAgua tipo = TipoElementoAfectadoAgua.Cosecha;
    public string idZonaAsignada = "";



    [Header("Tolerancia al agua")]
    [Min(0.05f)] public float profundidadMinimaAfectacion = 0.15f;
    [Min(1f)] public float tiempoMaximoInmersionSegundos = 25f;
    [Min(0f)] public float tasaRecuperacionEnSeco = 0.5f;
    public bool destruirObjetoAlMorir = false;

    [Header("estado en tiempo real (solo lectura)")]
    public bool estaSumergido = false;
    public float profundidadActual = 0f;
    public float tiempoSumergidoAcumulado = 0f;
    [Range(0f, 1f)] public float saludHidrica = 1f;
    public EstadoElementoSumergido estadoActual = EstadoElementoSumergido.Saludable; 

    public bool EstaMuertoOPodrido => estadoActual == EstadoElementoSumergido.PodridoOMuerto;

    public ElementoAfectadoAgua(
        string idElemento,
        Transform objetivo,
        TipoElementoAfectadoAgua tipo,
        float tiempoMaximoinmersionSegundos = 25f)
    {
        this.idElemento = idElemento;
        this.objetivo = objetivo;
        this.tipo = tipo;
        this.tiempoMaximoInmersionSegundos = Mathf.Max(1f, tiempoMaximoInmersionSegundos);
        this.profundidadMinimaAfectacion = tipo == TipoElementoAfectadoAgua.FogataOFuego ? 0.05f : 0.15f;
        this.saludHidrica = 1f;
        this.estadoActual = EstadoElementoSumergido.Saludable;
    }

}

[Serializable]
public class EventoInundacionActivo
{
    public int instanciaId;
    public string idZonaObjetivo;
    public TipoOrigenInundacion origen;
    public FaseEventoInundacion faseActual;
    public float tasaInyeccionAgua;
    public float duracionTotal;
    public float tiempoTranscurrido;
    public float intensidadNormalizada;
    public float alturaPicoAlcanzada;
    public int elementosPerdidosDuranteEvento;

    public float ProgresoNormalizado => duracionTotal > 0f ? Mathf.Clamp01(tiempoTranscurrido / duracionTotal) : 1f;
    public float TiempoRestante => Mathf.Max(0f, duracionTotal - tiempoTranscurrido);

    public EventoInundacionActivo(
        int instanciaId,
        string idZonaObjetivo,
        TipoOrigenInundacion origen,
        float tasaInyeccionAgua,
        float duracionTotal
    )
    {
        this.instanciaId = instanciaId;
        this.idZonaObjetivo = idZonaObjetivo;
        this.origen = origen;
        this.faseActual = FaseEventoInundacion.Acumulacion;
        this.tasaInyeccionAgua = Mathf.Max(0.01f, tasaInyeccionAgua);
        this.duracionTotal = Mathf.Max(5f, duracionTotal);
        this.tiempoTranscurrido = 0f;
        this.intensidadNormalizada = 0f;
        this.alturaPicoAlcanzada = 0f;
        this.elementosPerdidosDuranteEvento = 0;
        
    }
}


public class RegistroHistorialInundacion
{
    public int instanciaId;
    public string idZona;
    public TipoOrigenInundacion origen;
    public float alturaPicoAlcanzada;
    public int elementosPerdidos;
    public float tiempoJuegoInicio;
    public float tiempoJuegoFin;
    public MotivoFinInundacion motivoFin;

    public RegistroHistorialInundacion(EventoInundacionActivo evento, float tiempoFin, MotivoFinInundacion motivo)
    {
        this.instanciaId = evento.instanciaId;
        this.idZona = string.IsNullOrEmpty(evento.idZonaObjetivo) ? "global" : evento.idZonaObjetivo;
        this.origen = evento.origen;
        this.alturaPicoAlcanzada = evento.alturaPicoAlcanzada;
        this.elementosPerdidos = evento.elementosPerdidosDuranteEvento;
        this.tiempoJuegoInicio = Mathf.Max(0f, tiempoFin - evento.tiempoTranscurrido);
        this.tiempoJuegoFin = tiempoFin;
        this.motivoFin = motivo;
    }
}

[Serializable]

public class ResumenEstadoInundaciones
{
    public bool motorActivo;
    public int zonasTotales;
    public int zonasInundadas;
    public int eventosActivos;
    public float nivelAguaPromedio;
    public float saturacionSueloGlobal;
    public float riesgoInundacionActual;
    public SeveridadInundacion severidadMaxima;
    public string idZonaMasCritica;
    public int elementosMonitoreados;
    public int elementosEnEstres;
    public int totalElementosPerdidos;
}



public class SistemaInundaciones : MonoBehaviour
{
    public static SistemaInundaciones Instancia {get; private set; }

    //config gen del motor
    public bool motorActivo = true;
    public bool pausarSiClimaPausa = true;
    public bool validarZonaAlIniciar = true;
    [Min(5)] public int maxRegistroHistorial = 40;
    [Min(1)] public int maxEventosSimultaneos = 3;

    // aportes de agua
    [Range(0f, 1f)] public float saturacionSueloGlobal = 0f;
    [Min(0f)] public float tasaAporteLluviaBase = 0.015f;
    [Min(0f)] public float tasaAporteTormenta = 0.055f;
    [Min(0f)] public float tasaAporteHuracan = 0.14f;
    [Min(0f)] public float tasaEvaporacionBase = 0.01f;
    [Min(1f)] public float multiplicadorEvaporacionSequia = 2.5f;
    [Range(0.1f, 1f)] public float reduccionDrenajePorSaturacion = 0.65f;
    [Min(0.1f)] public float velocidadInterpolacionPlanoAgua = 3f;

    //eventos propios de inundacion
    public bool habilitarEventosPropios = true;
    [Min(10f)] public float intervaloEvaluacionMin = 45f;
    [Min(15f)] public float intervaloEvaluacionMax = 110f;
    [Range(0f, 1f)] public float probabilidadBaseDesborde = 0.22f;
    [Range(0f, 0.5f)] public float bonoProbabiliddadPorSaturacion = 0.35f;
    [Min(10f)] public float duracionEventoMin = 25f;
    [Min(0.01f)] public float duracionEventoMax = 65f;
    [Min(0.01f)] public float tasaInyeccionDesbordeMin = 0.06f;
    [Min(0.02f)] public float tasaInyeccionDesbordeMax = 0.16f;

    //umbrales de severidad ya al nivel normalizadi
    [Range(0.01f, 0.2f)] public float umbralHumedo = 0.05f;
    [Range(0.05f, 0.35f)] public float umbralEncharcamiento = 0.18f;
    [Range(0.2f, 0.6f)] public float umbralInundacionModerada = 0.42f;
    [Range(0.45f, 0.85f)] public float umbralInundacionSevera = 0.7f;
    [Range(0.75f, 0.99f)] public float umbralDesbordeCritico = 0.9f;

    // lodo y o recuperacion

    public bool habilitarLodoAlDrenar = true;
    [Range(0.1f, 1f)] public float generacionLodoAlDrenar = 0.75f;
    [Range(0.3f, 1f)] public float multiplicadorVelocidadEnLodo = 0.72f;


    // repercursiones o problemas causados en las cosehcas, vegetacion y o fuego
    public bool habilitarDanoAElementos = true;
    [Range(0.1f, 0.9f)] public float umbralSaludEstresHidrico = 0.75f;
    [Range(0.05f, 0.6f)] public float umbralSaludDanado = 0.35f;
    [Min(0.5f)] public float multiplicadorDanoCosechas = 1.25f;
    [Min(0.5f)] public float multiplicadorDanoVegetacion = 0.85f;
    [Min(0.5f)] public float multiplicadorDanoEstructuras = 0.6f;
    [Min(1f)] public float velocidadApagadoFuego = 5f;

    // futuras fisicas de mov y ahogamiento
    [Min(0.1f)] public float profundidadInicioFrenado = 0.2f;
    [Min(0.5f)] public float  profundidadNado = 1.2f;
    [Min(1f)] public float profundidadActual = 1.75f;
    [Range(0.15f, 0.9f)] public float multiplicadorVelocidadMinimoAgua = 0.35f;
    [Min(0f)] public float danoAhogamientoPorSegundo = 8f;

    //zonas y elementos registrados
    public List<ZonaInundable> zonasInundables = new List<ZonaInundable>();
    public List<ElementoAfectadoAgua> elementosAfectados = new List<ElementoAfectadoAgua>();

    //aportes externos meramente para testeo

    [Range(0f, 1f)] public float intensidadLluviaExterna = 0f;
    [Range(0f, 1f)] public float intensidadTormentaExterna = 0f;
    [Range(0f, 1f)] public float intensidadHuracanExterna = 0f;
    public bool sequiaActivaExterno = false;

    // solo lectura, estado gen

    public float tiempoHastaProximaEvaluacion = 0f;
    public float aporteAguaGlobalActual = 0f;
    public float evaporacionGlobalActual = 0f;
    public float riesgoInundacionActual = 0f;
    public int zonasInundadasCount = 0;
    public int eventosActivosCount = 0;
    public int elementosEnEstresCount = 0;
    public int totalEventosInundacionDisparados = 0;
    public int totalElementosPerdidos = 0; 
    public int totalFuegosApagados = 0;
    public SeveridadInundacion severidadMaximaActual = SeveridadInundacion.Seco;

    //Eventos del sistema

    public event Action<ZonaInundable> OnZonaInundada;
    public event Action<ZonaInundable> OnZonasecada;
    public event Action<ZonaInundable, SeveridadInundacion> OnSeveridadZonaCambiada;
    public event Action<EventoInundacionActivo> OnEventoInundacionIniciado;
    public event Action<EventoInundacionActivo, FaseEventoInundacion> OnEventoInundacionCambioFase;
    public event Action<EventoInundacionActivo, MotivoFinInundacion> OnEventoInundacionFinalizado;
    public event Action<ElementoAfectadoAgua, EstadoElementoSumergido> OnEstadoElementoCambiado;
    public event Action<ElementoAfectadoAgua> OnElementoPodridoOMuerto;
    public event Action<ElementoAfectadoAgua> OnFuegoApagadoPorAgua;
    public event Action<float> OnRiesgoInunfacionActualizado;
    public event Action<bool> OnEstadoMotorCambiado;
    public event Action OnSesionReiniciada;

    //Estructuras internas
    protected Dictionary<string, ZonaInundable> indiceZonasPorId = new Dictionary<string, ZonaInundable>();
    protected Dictionary<string, ElementoAfectadoAgua> indiceElementosPorId = new Dictionary<string, ElementoAfectadoAgua>();
    protected List<EventoInundacionActivo> eventosActivos = new List<EventoInundacionActivo>();
    protected List<RegistroHistorialInundacion> historialInundaciones = new List<RegistroHistorialInundacion>();
    protected List<ZonaInundable> zonasCandidatasTemp = new List<ZonaInundable>();
    protected int siguienteInstanciaEventoId = 1;
    protected float ultimoRIesgoNotificado = -1f;


    private bool suscritoADirectorClima;
    [SerializeField] [Range(0f, 1f)] private float umbralLluviaAutomatica = 0.65f;

    private void OnEnable()
    {
        IntentarSuscribirClima();
    }

    private void OnDisable()
    {
        DesuscribirClima();
    }

    private void IntentarSuscribirClima()
    {
        if (suscritoADirectorClima || DirectorClima.Instancia == null) return;

        DirectorClima.Instancia.OnCambioClima += ManejarCambioClima;
        DirectorClima.Instancia.OnFinDesastre += ManejarFinDesastre;
        suscritoADirectorClima = true;

        if (DirectorClima.Instancia.climaActual != null)
        {
            ManejarCambioClima(DirectorClima.Instancia.climaActual);
        }


    }

    private void DesuscribirClima()
    {
        if (!suscritoADirectorClima) return;

        if (DirectorClima.Instancia != null)
        {
            DirectorClima.Instancia.OnCambioClima -= ManejarCambioClima;
            DirectorClima.Instancia.OnFinDesastre -= ManejarFinDesastre;
        }

        suscritoADirectorClima = false;
    }

    private void ManejarCambioClima(PerfilClima perfil)
    {
        if (!motorActivo || perfil == null) return;

        EstablecerIntensidadLluvia(perfil.intensidadLluvia);
        EstablecerSequiaExterna(perfil.tipo == TipoClima.Despejado && perfil.intensidadLluvia <= 0.01f); //ajsutar al nombre real deel enim


        bool activarPorClima = perfil.categoria != CategoriaDesastre.Ninguna || perfil.intensidadLluvia >= umbralLluviaAutomatica;

        if (activarPorClima)
        {
            EvaluarDesbordeNatural(forzarOcurrecia: true);
        }
    }

    private void ManejarFinDesastre()
    {
        EstablecerIntensidadTormenta(0f);
        EstablecerIntensidadHuracan(0f);    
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
        if (validarZonaAlIniciar)
        {
            ValidarIntegridadZonas();
        }
        ReconstruirIndiceZonas();
        ReconstruirIndiceElementos();
        InicializarPlanosAguaZonas();

        if (!suscritoADirectorClima)
        {
            IntentarSuscribirClima();
        }

        ProgramarProximaEvaluacionDesborde();
    }

    private void OnDestroy()
    {
        CancelarTodosLosEventosInundacion(MotivoFinInundacion.LimpiezaEscena);
        if (Instancia == this)
        {
            Instancia = null;
        }
    }

    // Update is called once per frame
    private void Update()
    {
        if (!motorActivo) return;
        if (pausarSiClimaPausa && DirectorClima.Instancia != null && DirectorClima.Instancia.climaPausado) return;

        float dt = Time.deltaTime;
        if (dt <= 0f) return;

        ActualizarEventosInundacionActivos(dt);
        ActualizarHidrologiaGlobal(dt);
        

        ActualizarPlanosYEstadosZonas(dt);

        ActualizarLodoYRecuperacionTerreno(dt);

        ActualizarElementosAfectadosPorAgua(dt);

        if (habilitarEventosPropios)
        {
            tiempoHastaProximaEvaluacion -= dt;
            if (tiempoHastaProximaEvaluacion <= 0f)
            {
                EvaluarDesbordeNatural();

                ProgramarProximaEvaluacionDesborde();

            }
        }
    }

    public void ProgramarProximaEvaluacionDesborde()
    {
        float min = Mathf.Min(intervaloEvaluacionMin, intervaloEvaluacionMax);
        float max = Mathf.Max(intervaloEvaluacionMin, intervaloEvaluacionMax);
        tiempoHastaProximaEvaluacion = UnityEngine.Random.Range(min, max);
    }

    // gestion de zonas inundabkes y ls planos de agua

    public void ValidarIntegridadZonas()
    {
        HashSet<string> idsVistos = new HashSet<string>();

        for (int i = zonasInundables.Count - 1; i >= 0; i--)
        {
            ZonaInundable zona = zonasInundables[i];
            if (zona == null)
            {
                zonasInundables.RemoveAt(i);
                continue;
            }

            if (string.IsNullOrWhiteSpace(zona.idZona))
            {
                zona.idZona = $"zona_inundable_{i}";
            }

            else
            {
                zona.idZona = zona.idZona.Trim().ToLowerInvariant();
            }

            if (idsVistos.Contains(zona.idZona))
            {
                zonasInundables.RemoveAt(i);
                continue;
            }
            idsVistos.Add(zona.idZona);

            if (string.IsNullOrWhiteSpace(zona.nombreVisible))
            {
                zona.nombreVisible = zona.idZona;
            }

            if (zona.alturaMaximaInundacion <= zona.alturaBaseSeca + 00.1f)
            {
                zona.alturaMaximaInundacion = zona.alturaBaseSeca + 1f;
            }

            zona.multiplicadorAcumulacion = Mathf.Max(0.05f, zona.multiplicadorAcumulacion);
            zona.tasaDrenajeBase = Mathf.Max(0.01f, zona.tasaDrenajeBase);
            zona.tasaSecadoLodo = Mathf.Max(0.01f, zona.tasaSecadoLodo);
            zona.fuerzaCorrienteBase = Mathf.Max(0f, zona.fuerzaCorrienteBase);
            zona.nivelNormalizado = Mathf.Clamp01(zona.nivelNormalizado);
            zona.nivelLodoResidual = Mathf.Clamp01(zona.nivelLodoResidual);

            if (zona.direccionCorriente.sqrMagnitude <= 0.0001f)
            {
                zona.direccionCorriente = Vector3.forward;
            }
            else
            {
                zona.direccionCorriente.Normalize();
            }


        }
    }

    public void ReconstruirIndiceZonas()
    {
        indiceZonasPorId.Clear();

        for (int i = 0; i < zonasInundables.Count; i++)
        {
            ZonaInundable zona = zonasInundables[i];
            if (zona == null || string.IsNullOrWhiteSpace(zona.idZona)) continue;
            indiceZonasPorId[zona.idZona] = zona;
        }
    }

    public ZonaInundable ObtenerZonaPorId(string idZona)
    {
        if (string.IsNullOrWhiteSpace(idZona)) return null;
        string clave =idZona.Trim().ToLowerInvariant();
        indiceZonasPorId.TryGetValue(clave, out ZonaInundable zona);
        return zona;
    }

    public bool RegistrarZonaInundable(ZonaInundable nuevaZona)
    {
        if (nuevaZona == null || string.IsNullOrWhiteSpace(nuevaZona.idZona)) return false;

        string clave = nuevaZona.idZona.Trim().ToLowerInvariant();
        nuevaZona.idZona = clave;

         if (indiceZonasPorId.ContainsKey(clave)) return false;

         if (nuevaZona.alturaMaximaInundacion  <= nuevaZona.alturaBaseSeca + 0.1f)
        {
            nuevaZona.alturaMaximaInundacion = nuevaZona.alturaBaseSeca + 1f;
        }
        
        zonasInundables.Add(nuevaZona);
        indiceZonasPorId[clave] = nuevaZona;
        SincronizarPlanoAguaInmediato(nuevaZona);
        return true;
    }

    public bool RemoverZonaInundable(string idZona)
    {
        if (string.IsNullOrWhiteSpace(idZona)) return false;
        string clave = idZona.Trim().ToLowerInvariant();

        if (!indiceZonasPorId.TryGetValue(clave, out ZonaInundable zona)) return false;

        indiceZonasPorId.Remove(clave);
        zonasInundables.Remove(zona);
        return true;
    }
    public void InicializarPlanosAguaZonas()
    {
        for (int i = 0; i < zonasInundables.Count; i++)
        {
            ZonaInundable zona = zonasInundables[i];
            if (zona == null) continue;
            SincronizarPlanoAguaInmediato(zona);
        }
        RecalcularContadoresGlobalesZonas();
    }

    public void SincronizarPlanoAguaInmediato(ZonaInundable zona)
    {
        if (zona == null) return;

        zona.nivelNormalizado = Mathf.Clamp01(zona.nivelNormalizado);
        zona.alturaActualAgua = Mathf.Lerp(zona.alturaBaseSeca, zona.alturaMaximaInundacion ,zona.nivelNormalizado);
        zona.severidadActual = EvaluarSeveridadPorNivel(zona.nivelNormalizado);

        AplicarTransformPlanoAgua(zona);
    }

    protected void ActualizarPlanosYEstadosZonas(float dt)
    {
        float factorLerp = Mathf.Clamp01(dt * velocidadInterpolacionPlanoAgua);

        for (int i = 0; i < zonasInundables.Count; i++)
        {
            ZonaInundable zona = zonasInundables[i];
            if (zona == null) continue;

            bool estabaInundada = zona.EstaInundada;
            SeveridadInundacion severidadPrevoa = zona.severidadActual;

            float alturaObjetivo = Mathf.Lerp(zona.alturaBaseSeca, zona.alturaMaximaInundacion, zona.nivelNormalizado);
            zona.alturaActualAgua = Mathf.Lerp(zona.alturaActualAgua, alturaObjetivo, factorLerp);

            if (Mathf.Abs(zona.alturaActualAgua - alturaObjetivo) < 0.002f)
            {
                zona.alturaActualAgua = alturaObjetivo;
            }

            if (zona.alturaActualAgua > zona.alturaMaximaRegistrada)
            {
                zona.alturaMaximaRegistrada = zona.alturaActualAgua;
            }

            AplicarTransformPlanoAgua(zona);

            SeveridadInundacion nuevaSeveridad = EvaluarSeveridadPorNivel(zona.nivelNormalizado);
            zona.severidadActual = nuevaSeveridad;

            if (zona.EstaInundada)
            {
                zona.tiempoInundadaContinua = 0f;
            }

            if (!estabaInundada && zona.EstaInundada)
            {
                OnZonaInundada?.Invoke(zona);
            }

            else if (estabaInundada && !zona.EstaInundada)
            {
                OnZonasecada?.Invoke(zona);
            }

        }

        RecalcularContadoresGlobalesZonas();
    }

    protected void AplicarTransformPlanoAgua(ZonaInundable zona)
    {
        if (zona == null || zona.planoAgua == null) return;

        Vector3 pos = zona.planoAgua.position;
        pos.y = zona.alturaActualAgua;
        zona.planoAgua.position = pos;

        if (zona.desactivarPlanoSiSeco)
        {
            bool debeEstarActivo = zona.nivelNormalizado > 0.005f;
            if (zona.planoAgua.gameObject.activeSelf != debeEstarActivo)
            {
                zona.planoAgua.gameObject.SetActive(debeEstarActivo);
            }
        }
    }

    public SeveridadInundacion EvaluarSeveridadPorNivel(float nivelNormalizado)
    {
        float n = Mathf.Clamp01(nivelNormalizado);

        if (n >= umbralDesbordeCritico) return SeveridadInundacion.DesbordeCritico;
        if (n >= umbralInundacionSevera) return SeveridadInundacion.InundacionSevera;
        if (n >= umbralInundacionModerada) return SeveridadInundacion.InundacionModerada;
        if (n >= umbralEncharcamiento) return SeveridadInundacion.Encharcamiento;
        if (n >= umbralHumedo) return SeveridadInundacion.Humedo;

        return SeveridadInundacion.Seco;
    }

    protected void RecalcularContadoresGlobalesZonas()
    {
        int inundadas = 0;
        SeveridadInundacion maxSeveridad = SeveridadInundacion.Seco;

        for (int i = 0; i < zonasInundables.Count; i++)
        {
            ZonaInundable zona = zonasInundables[i];
            if (zona == null) continue;

            if (zona.EstaInundada)
            {
                inundadas++;
            }

            if (zona.severidadActual > maxSeveridad)
            {
                maxSeveridad = zona.severidadActual;
            }
        }

        zonasInundadasCount = inundadas;
        severidadMaximaActual = maxSeveridad;
    }

    // motor de hidrologico ya sea acumulacion, sturaion drenaje y evaporacion

    protected void ActualizarHidrologiaGlobal(float dt)
    {
        aporteAguaGlobalActual = CalcularAporteAguaGlobal();
        evaporacionGlobalActual = CalcularEvaporacionGlobal();

        ActualizarSaturacionSuelo(dt, aporteAguaGlobalActual, evaporacionGlobalActual);

        for (int i = 0; i < zonasInundables.Count; i++)
        {
            ZonaInundable zona = zonasInundables[i];

            if (zona == null) continue;

            float aporteEventos = ObtenerAporteEventosEnZona(zona.idZona);
            float aporteZona = (aporteAguaGlobalActual * zona.multiplicadorAcumulacion) + aporteEventos;

            float factorRetencionSuelo = 1f - (saturacionSueloGlobal * reduccionDrenajePorSaturacion);
            factorRetencionSuelo = Mathf.Clamp(factorRetencionSuelo, 0.1f, 1f);

            float drenajeZona = (zona.tasaDrenajeBase * factorRetencionSuelo) + evaporacionGlobalActual;
            float deltaNivel = (aporteZona - drenajeZona) * dt;

            zona.nivelNormalizado = Mathf.Clamp01(zona.nivelNormalizado + deltaNivel);
        }

        RecalcularRiesgoInundacionGlobal();
    }

    public float CalcularAporteAguaGlobal()
    {
        float aporteLluvia = Mathf.Clamp01(intensidadLluviaExterna) * tasaAporteLluviaBase;
        float aporteTormenta = Mathf.Clamp01(intensidadTormentaExterna) * tasaAporteTormenta;
        float aporteHuracan = Mathf.Clamp01(intensidadHuracanExterna) * tasaAporteHuracan;


        float aporteAtmosferico = 0f;
        if (CicloAtmosfera.Instancia != null)
        {

            if (CicloAtmosfera.Instancia.EstaEventoActivo("rocio_abundante"))
            {
                aporteAtmosferico += tasaAporteLluviaBase * 0.35f;
            }
        }

        return Mathf.Max(0f, aporteLluvia + aporteTormenta + aporteHuracan + aporteAtmosferico);
    }

    public float CalcularEvaporacionGlobal()
    {
        float evaporacion = tasaEvaporacionBase;

        if (EsSequiaActiva())
        {
            evaporacion *= multiplicadorEvaporacionSequia;
        }

        if (CicloAtmosfera.Instancia != null)
        {
            float multiViento = CicloAtmosfera.Instancia.ObtenerMultiplicadorViento();
            if (multiViento > 1.1f && aporteAguaGlobalActual <= 0.001f)
            {
                evaporacion *= Mathf.Lerp(1f, 1.35f, Mathf.Clamp01((multiViento - 1f) / 1.5f));

            }
        }

        return Mathf.Max(0f, evaporacion);
    }

    public bool EsSequiaActiva()
    {
        if (sequiaActivaExterno) return true;

        if (CicloAtmosfera.Instancia != null && CicloAtmosfera.Instancia.EstaEventoActivo("sequia_abrasadora"))
        {
            return true;
        }

        return false;
    }

    protected void ActualizarSaturacionSuelo(float dt, float aporteGlobal, float evaporacionGlobal)
    {
        if (aporteGlobal > 0.001f)
        {
            float incremento = aporteGlobal * 1.4f * dt;
            saturacionSueloGlobal = Mathf.Clamp01(saturacionSueloGlobal + incremento);
        }
        else
        {
            float secado = (evaporacionGlobal * 0.85f) * dt;
            saturacionSueloGlobal = Mathf.Clamp01(saturacionSueloGlobal - secado);
        }
    }

    protected float ObtenerAporteEventosEnZona(string idZona)
    {
        if (eventosActivos.Count == 0 || string.IsNullOrWhiteSpace(idZona)) return 0f;

        float aporteTotal = 0f;
        for (int i = 0; i < eventosActivos.Count; i++)
        {
            EventoInundacionActivo ev = eventosActivos[i];
            if (ev == null) continue;
            if (ev.faseActual == FaseEventoInundacion.Finalizado || ev.faseActual == FaseEventoInundacion.Inactivo) continue;

            if (string.IsNullOrEmpty(ev.idZonaObjetivo) || ev.idZonaObjetivo == idZona)
            {
                aporteTotal += ev.tasaInyeccionAgua * ev.intensidadNormalizada;
            }
        }

        return aporteTotal;
    }
    
    protected void RecalcularRiesgoInundacionGlobal()
    {
        float nivelPromedio = ObtenerNivelAguaPromedioZonas();
        float factorAporte = Mathf.Clamp01(aporteAguaGlobalActual / Mathf.Max(0.05f, tasaAporteHuracan));
        float factorAtmosfera = 1f;

        if (CicloAtmosfera.Instancia != null)
        {
            factorAtmosfera = Mathf.Clamp(CicloAtmosfera.Instancia.ObtenerMultiplicadorRiesgoDesastre(), 0.5f, 2f);
        } 

        float riesgoBase = (saturacionSueloGlobal * 0.4f) + (factorAporte * 0.35f) + (nivelPromedio * 0.25f);
        riesgoInundacionActual = Mathf.Clamp01(riesgoBase * Mathf.Lerp(1f, factorAtmosfera, 0.35f));

        if (Mathf.Abs(riesgoInundacionActual - ultimoRIesgoNotificado) >= 0.03f)
        {
            ultimoRIesgoNotificado = riesgoInundacionActual;
            OnRiesgoInunfacionActualizado?.Invoke(riesgoInundacionActual);
        }


    }
    public float ObtenerNivelAguaPromedioZonas()
    {
        if (zonasInundables.Count == 0) return 0f;

        float suma = 0f;
        int validas = 0;

        for (int i = 0; i < zonasInundables.Count; i++)
        {
            ZonaInundable zona = zonasInundables[i];
            if (zona == null) continue;
            suma += zona.nivelNormalizado;
            validas++;
        }

        return validas > 0 ? Mathf.Clamp01(suma / validas) : 0f;
    }

    public void EstablecerIntensidadLluvia(float intensidad)
    {
        intensidadLluviaExterna = Mathf.Clamp01(intensidad);
    }

    public void EstablecerIntensidadTormenta(float intensidad)
    {
        intensidadTormentaExterna = Mathf.Clamp01(intensidad);
    }

    public void EstablecerIntensidadHuracan(float intensidad)
    {
        intensidadHuracanExterna = Mathf.Clamp01(intensidad);
    }

    public void EstablecerSequiaExterna(bool activa)
    {
        sequiaActivaExterno = activa;
    }

    public bool InyectarAguaEnZona(string idZona, float cantidadNormalizada)
    {
        ZonaInundable zona = ObtenerZonaPorId(idZona);
        if (zona == null || cantidadNormalizada <= 0f) return false;

        zona.nivelNormalizado = Mathf.Clamp01(zona.nivelNormalizado + cantidadNormalizada);
        return true;
    }

    public bool DrenajeAguaEnZona(string idZona, float cantidadNormalizada)
    {
        ZonaInundable zona = ObtenerZonaPorId(idZona);
        if (zona == null || cantidadNormalizada <= 0f) return false;

        zona.nivelNormalizado = Mathf.Clamp01(zona.nivelNormalizado - cantidadNormalizada);
        return true;
    }


    //motor de lso esventos propios

    public EventoInundacionActivo EvaluarDesbordeNatural(bool forzarOcurrecia = false)
    {
        if (eventosActivos.Count >= maxEventosSimultaneos) return null;
        if (zonasInundables.Count == 0) return null;

        float probabilidadEfectiva = CalcularProbabilidadDesbordeEfectiva();
        if (!forzarOcurrecia && UnityEngine.Random.value > probabilidadEfectiva)
        {
            return null;
        }

        ZonaInundable zonaElegida = SeleccionarZonaCandidataParaDesborde();
        if (zonaElegida == null) return null;

        TipoOrigenInundacion origen = zonaElegida.esZonaDeRio ? TipoOrigenInundacion.DesbordeRio : TipoOrigenInundacion.InundacionRelampago;

        float tasaMin = Mathf.Min(tasaInyeccionDesbordeMin, tasaInyeccionDesbordeMax);
        float tasaMax = Mathf.Max(tasaInyeccionDesbordeMin, tasaInyeccionDesbordeMax);
        float tasaInyeccion = UnityEngine.Random.Range(tasaMin, tasaMax);

        if (origen == TipoOrigenInundacion.InundacionRelampago)
        {
            tasaInyeccion *= 1.25f;
        }

        float durMin = Mathf.Min(duracionEventoMin, duracionEventoMax);
        float durMax = Mathf.Max(duracionEventoMin, duracionEventoMax);
        float duracion = UnityEngine.Random.Range(durMin, durMax);

        return IniciarEventoInundacion(zonaElegida.idZona, origen,tasaInyeccion, duracion);
    }

    public float CalcularProbabilidadDesbordeEfectiva()
    {
        float probBase = probabilidadBaseDesborde + (saturacionSueloGlobal * bonoProbabiliddadPorSaturacion);

        if (EsSequiaActiva())
        {
            probBase *= 0.2f;
        }

        if (CicloAtmosfera.Instancia != null)
        {
            float multDesastre = CicloAtmosfera.Instancia.ObtenerMultiplicadorRiesgoDesastre();
            probBase *= Mathf.Clamp(multDesastre, 0.4f, 2.2f);
        }

        return Mathf.Clamp01(probBase);
    }

    protected ZonaInundable SeleccionarZonaCandidataParaDesborde()
    {
        zonasCandidatasTemp.Clear();

        for (int i = 0; i < zonasInundables.Count; i++)
        {
            ZonaInundable zona = zonasInundables[i];
            if (zona == null || !zona.propensaADesborde) continue;
            if (TieneEventoActivoEnZona(zona.idZona)) continue;

            zonasCandidatasTemp.Add(zona);
            if (zona.esZonaDeRio)
            {
                zonasCandidatasTemp.Add(zona);
            }
        }

        if (zonasCandidatasTemp.Count == 0) return null;

        int indice = UnityEngine.Random.Range(0, zonasCandidatasTemp.Count);
        return zonasCandidatasTemp[indice];
    }

    public EventoInundacionActivo IniciarEventoInundacion(
        string idZonaObjetivo,
        TipoOrigenInundacion origen,
        float tasaInyeccionAgua,
        float duracionTotal)
    {
        string claveZona = string.IsNullOrWhiteSpace(idZonaObjetivo) ? "" : idZonaObjetivo.Trim().ToLowerInvariant();


        if (!string.IsNullOrEmpty(claveZona) && ObtenerZonaPorId(claveZona) == null)
        {
            return null;
        }

        EventoInundacionActivo nuevo = new EventoInundacionActivo(
            siguienteInstanciaEventoId++,
            claveZona,
            origen,
            tasaInyeccionAgua,
            duracionTotal);

        eventosActivos.Add(nuevo);
        eventosActivosCount = eventosActivos.Count;
        totalEventosInundacionDisparados++;

        OnEventoInundacionIniciado?.Invoke(nuevo);
        return nuevo;
    }

    protected void ActualizarEventosInundacionActivos(float dt)
    {
        if (eventosActivos.Count == 0)
        {
            eventosActivosCount = 0;
            return;
        }

        for (int i = eventosActivos.Count - 1; i >= 0; i--)
        {
            EventoInundacionActivo ev = eventosActivos[i];
            if (ev == null)
            {
                eventosActivos.RemoveAt(i);
                continue;
            }

            ev.tiempoTranscurrido += dt;
            float progreso = ev.ProgresoNormalizado;

            FaseEventoInundacion nuevaFase;
            if (progreso < 0.25f)
            {
                nuevaFase = FaseEventoInundacion.Acumulacion;
                float t = Mathf.Clamp01(progreso / 0.25f);
                ev.intensidadNormalizada = Mathf.SmoothStep(0f, 1f, t);
            }
            else if (progreso < 0.7f)
            {
                nuevaFase = FaseEventoInundacion.Pico;
                ev.intensidadNormalizada = 1f;
            }

            else
            {
                nuevaFase = FaseEventoInundacion.Drenaje;
                float t = Mathf.Clamp01((progreso - 0.7f) / 0.3f);
                ev.intensidadNormalizada = Mathf.SmoothStep(1f, 0f, t);

            }

            if (ev.faseActual != nuevaFase)
            {
                ev.faseActual = nuevaFase;
                OnEventoInundacionCambioFase?.Invoke(ev, nuevaFase);
            }

            if (!string.IsNullOrEmpty(ev.idZonaObjetivo))
            {
                ZonaInundable zona = ObtenerZonaPorId(ev.idZonaObjetivo);
                if (zona != null && zona.alturaActualAgua > ev.alturaPicoAlcanzada)
                {
                    ev.alturaPicoAlcanzada = zona.alturaActualAgua;
                }
            }

            if (ev.tiempoTranscurrido >= ev.duracionTotal)
            {
                MotivoFinInundacion motivo = EsSequiaActiva() ? MotivoFinInundacion.EvaporacionPorSequia : MotivoFinInundacion.DrenajeNatural;

                FinalizarEventoInundacionEnIndice(i, motivo);
            }
        }

        eventosActivosCount = eventosActivos.Count;


    }

    protected void FinalizarEventoInundacionEnIndice(int indice, MotivoFinInundacion motivo)
    {
        if (indice < 0 || indice >= eventosActivos.Count) return;

        EventoInundacionActivo ev = eventosActivos[indice];
        eventosActivos.RemoveAt(indice);
        eventosActivosCount = eventosActivos.Count;

        if (ev == null) return;

        ev.faseActual = FaseEventoInundacion.Finalizado;
        ev.intensidadNormalizada = 0f;

        RegistrarEnHistorialInundacion(ev, motivo);
        OnEventoInundacionFinalizado?.Invoke(ev, motivo);
    }

    public int CancelarEventosEnZona(string idZona, MotivoFinInundacion motivo = MotivoFinInundacion.CanceladoManualmente)
    {
        if (string.IsNullOrWhiteSpace(idZona)) return 0;
        string clave = idZona.Trim().ToLowerInvariant();
        int cancelados = 0;

        for (int i = eventosActivos.Count - 1; i >= 0; i--)
        {
            EventoInundacionActivo ev = eventosActivos[i];
            if (ev != null && ev.idZonaObjetivo == clave)
            {
                FinalizarEventoInundacionEnIndice(i, motivo);
                cancelados++;
            }
        }
        return cancelados;
    }

    public bool CancelarEventoPorInstancia(int instanciaId, MotivoFinInundacion motivo = MotivoFinInundacion.CanceladoManualmente)
    {
        for (int i = eventosActivos.Count - 1; i >= 0; i--)
        {
            EventoInundacionActivo ev = eventosActivos[i];
            if (ev != null && ev.instanciaId == instanciaId)
            {
                FinalizarEventoInundacionEnIndice(i, motivo);
                return true;
            }
        }
        return false;
    }

    public void CancelarTodosLosEventosInundacion(MotivoFinInundacion motivo = MotivoFinInundacion.LimpiezaEscena)
    {
        for (int i = eventosActivos.Count - 1; i >= 0; i--)
        {
            FinalizarEventoInundacionEnIndice(i, motivo);
        }

        eventosActivos.Clear();
        eventosActivosCount = 0;
    }

    public bool TieneEventoActivoEnZona(string idZona)
    {
        if (string.IsNullOrWhiteSpace(idZona)) return false;
        string clave = idZona.Trim().ToLowerInvariant();

        for (int i = 0; i < eventosActivos.Count; i++)
        {
            EventoInundacionActivo ev = eventosActivos[i];
            if (ev != null && ev.idZonaObjetivo == clave)
            {
                return true;
            }

        }
        return false;
    }

    protected void RegistrarEnHistorialInundacion(EventoInundacionActivo evento, MotivoFinInundacion motivo)
    {
        if (evento == null) return;

        RegistroHistorialInundacion registro = new RegistroHistorialInundacion(evento, Time.time, motivo);
        historialInundaciones.Add(registro);

        int limite = Mathf.Max(5, maxRegistroHistorial);
        while (historialInundaciones.Count > limite)
        {
            historialInundaciones.RemoveAt(0);
        }

    }

    public IReadOnlyList<EventoInundacionActivo> ObtenerEventosInundacionActivos()
    {
        return eventosActivos;
    }

    public IReadOnlyList<RegistroHistorialInundacion> ObtenerHistorialInundaciones()
    {
        return historialInundaciones;
    }

    //sistema del lodo residual y recuperacion del terrenio

    protected void ActualizarLodoYRecuperacionTerreno(float dt)
    {
        if (!habilitarLodoAlDrenar) return;

        for (int i = 0; i < zonasInundables.Count; i++)
        {
            ZonaInundable zona = zonasInundables[i];
            if (zona == null) continue;

            if (zona.EstaInundada || zona.nivelNormalizado > 0.01f)
            {
                float lodoObjetivo = Mathf.Clamp01(Mathf.Max(zona.nivelNormalizado, generacionLodoAlDrenar));
                if (zona.nivelLodoResidual < lodoObjetivo)
                {
                    float velocidadGeneracion = (0.15f + (zona.nivelNormalizado * 0.35f)) * dt;
                    zona.nivelLodoResidual = Mathf.MoveTowards(zona.nivelLodoResidual, lodoObjetivo, velocidadGeneracion);
                }
            }

            else if (zona.nivelLodoResidual > 0f)
            {
                float tasaSecado = CalcularTasaSecadoLodoEfectiva(zona);
                zona.nivelLodoResidual = Mathf.Clamp01(zona.nivelLodoResidual - (tasaSecado * dt));

                if (zona.nivelLodoResidual < 0.002f)
                {
                    zona.nivelLodoResidual = 0f;
                }
            }
        }
        
    }

    public float CalcularTasaSecadoLodoEfectiva(ZonaInundable zona)
    {
        if (zona == null) return 0f;
        float tasa = zona.tasaSecadoLodo + (evaporacionGlobalActual * 0.5f);

        if (EsSequiaActiva())
        {
            tasa *= multiplicadorEvaporacionSequia;
        }

        if (CicloAtmosfera.Instancia != null)
        {
            float multViento = CicloAtmosfera.Instancia.ObtenerMultiplicadorViento();
            if (multViento > 1.05f)
            {
                tasa *= Mathf.Lerp(1f, 1.4f, Mathf.Clamp01((multViento - 1f) / 1.5f));
            }
        }

        float penalizacionHumedad = 1f - (saturacionSueloGlobal * 0.6f);
        tasa *= Mathf.Clamp(penalizacionHumedad, 0.2f, 1f);

        if (aporteAguaGlobalActual > 0.005f)
        {
            tasa *= 0.25f;
        }

        return Mathf.Max(0.001f, tasa);
            
        
    }

    public float ObtenerNivelLodoEnZona(string idZona)
    {
        ZonaInundable zona = ObtenerZonaPorId(idZona);
        return zona != null ? zona.nivelLodoResidual : 0f;
    }

    public float ObtenerNivelLodoEnPosicion(Vector3 posicionMundo)
    {
        if (!habilitarLodoAlDrenar) return 0f;

        float maxLodo = 0f;
        for (int i = 0; i < zonasInundables.Count; i++)
        {
            ZonaInundable zona = zonasInundables[i];
            if (zona == null || zona.volumenZona == null) continue;
            if (zona.nivelLodoResidual <= 0.001f) continue;

            if (zona.volumenZona.bounds.Contains(posicionMundo))
            {
                if (zona.nivelLodoResidual > maxLodo)
                {
                    maxLodo = zona.nivelLodoResidual;
                }
            }
        }

        return maxLodo;
    }

    public bool EstaEnTerrenoEnlodado(Vector3 posicionMundo, float umbralMinimo = 0.15f)
    {
        return ObtenerNivelLodoEnPosicion(posicionMundo) >= Mathf.Clamp01(umbralMinimo);
    }

    public float ObtenerMultiplicadorVelocidadPorLodo(Vector3 posicionMundo)
    {
        if (!habilitarLodoAlDrenar) return 1f;

        float nivelLodo = ObtenerNivelLodoEnPosicion(posicionMundo);
        if (nivelLodo <= 0.05f) return 1f;

        return Mathf.Lerp(1f, multiplicadorVelocidadEnLodo, nivelLodo);
    }

    public float ObtenerNivelLodoPromedioZona()
    {
        if (zonasInundables.Count == 0) return 0f;

        float suma = 0f;
        int validas = 0;

        for (int i = 0; i < zonasInundables.Count; i++)
        {
            ZonaInundable zona = zonasInundables[i];
            if (zona == null) continue;
            suma += zona.nivelLodoResidual;
            validas++;
        }

        return validas > 0 ? Mathf.Clamp01(suma / validas) : 0f;
    }

    public int ObtenerCantidadZonasEnlodadas(float umbralMinima = 0.15f)
    {
        float umbral = Mathf.Clamp01(umbralMinima);
        int conteo = 0;

        for (int i = 0; i < zonasInundables.Count; i++)
        {
            ZonaInundable zona = zonasInundables[i];
            if (zona != null && zona.nivelLodoResidual >= umbral)
            {
                conteo++;
            }
        }
        return conteo;

    }
    public bool AplicarLodoManualEnZona(string idZona, float cantidad)
    {
        ZonaInundable zona = ObtenerZonaPorId(idZona);
        if (zona == null || cantidad <= 0f) return false;

        zona.nivelLodoResidual = Mathf.Clamp01(zona.nivelLodoResidual + cantidad);
        return true;
    }    

    public bool SecarLodoEnZona(string idZona, float cantidad)
    {
        ZonaInundable zona = ObtenerZonaPorId(idZona);
        if (zona == null || cantidad <= 0f) return false;

        zona.nivelLodoResidual = Mathf.Clamp01(zona.nivelLodoResidual - cantidad);
        return true;
    }

    public void LimpiarLodoEnTodasLasZonas()
    {
        for (int i = 0; i < zonasInundables.Count; i++)
        {
            ZonaInundable zona = zonasInundables[i];
            if (zona != null)
            {
                zona.nivelLodoResidual = 0f;
            }
        }
    }
    
    
    // parte de la gestion y el registro de elementos vulnerables

    public void ValidarIntegridadElementos()
    {
        HashSet<string> idsVistos = new HashSet<string>();

        for (int i = elementosAfectados.Count - 1; i>= 0; i--)
        {
            ElementoAfectadoAgua elem = elementosAfectados[i];

            if (elem == null)
            {
                elementosAfectados.RemoveAt(i);
                continue;
            }

            if (string.IsNullOrWhiteSpace(elem.idElemento))
            {
                elem.idElemento = $"elem_agua_{i}";
            }
            else
            {
                elem.idElemento = elem.idElemento.Trim().ToLowerInvariant();
            }

            if (idsVistos.Contains(elem.idElemento))
            {
                elementosAfectados.RemoveAt(i);
                continue;
            }
            idsVistos.Add(elem.idElemento);

            elem.profundidadMinimaAfectacion = Mathf.Max(0.02f, elem.profundidadMinimaAfectacion);
            elem.tiempoMaximoInmersionSegundos = Mathf.Max(1f, elem.tiempoMaximoInmersionSegundos);
            elem.tasaRecuperacionEnSeco = Mathf.Max(0f, elem.tasaRecuperacionEnSeco);
            elem.saludHidrica = Mathf.Clamp01(elem.saludHidrica);
            elem.tiempoSumergidoAcumulado = Mathf.Max(0f, elem.tiempoSumergidoAcumulado);

            if (string.IsNullOrWhiteSpace(elem.idZonaAsignada) && elem.objetivo != null)
            {
                ZonaInundable zonaContenedora = BuscarZonaQueContienePosicion(elem.objetivo.position);
                if (zonaContenedora != null)
                {
                    elem.idZonaAsignada = elem.idZonaAsignada.Trim().ToLowerInvariant();
                }
            }

            else if (!string.IsNullOrWhiteSpace(elem.idZonaAsignada))
            {
                elem.idZonaAsignada = elem.idZonaAsignada.Trim().ToLowerInvariant();
            }
        }
    }

    public void ReconstruirIndiceElementos()
    {
        indiceElementosPorId.Clear();

        for (int i = 0; i < elementosAfectados.Count; i++)
        {
            ElementoAfectadoAgua elem = elementosAfectados[i];
            if (elem == null || string.IsNullOrWhiteSpace(elem.idElemento)) continue;
            indiceElementosPorId[elem.idElemento] = elem;
        }
    }

    public ElementoAfectadoAgua obtenerElementoPorId(string idElemento)
    {
        if (string.IsNullOrWhiteSpace(idElemento)) return null;
        string clave = idElemento.Trim().ToLowerInvariant();
        indiceElementosPorId.TryGetValue(clave, out ElementoAfectadoAgua elem);
        return elem;
    }

    public bool RegistrarElementoVulnerable(ElementoAfectadoAgua nuevoElemento)
    {
        if (nuevoElemento == null || string.IsNullOrWhiteSpace(nuevoElemento.idElemento)) return false;

        string clave = nuevoElemento.idElemento.Trim().ToLowerInvariant();
        nuevoElemento.idElemento = clave;

        if (indiceElementosPorId.ContainsKey(clave)) return false;

        nuevoElemento.profundidadMinimaAfectacion = Mathf.Max(0.02f, nuevoElemento.profundidadMinimaAfectacion);
        nuevoElemento.tiempoMaximoInmersionSegundos = Mathf.Max(1f, nuevoElemento.tiempoMaximoInmersionSegundos);
        nuevoElemento.saludHidrica = Mathf.Clamp01(nuevoElemento.saludHidrica);


        if (string.IsNullOrWhiteSpace(nuevoElemento.idZonaAsignada) && nuevoElemento.objetivo != null)
        {
            ZonaInundable zona = BuscarZonaQueContienePosicion(nuevoElemento.objetivo.position);
            if (zona != null)
            {
                nuevoElemento.idZonaAsignada = zona.idZona;
            }
        }

        elementosAfectados.Add(nuevoElemento);
        indiceElementosPorId[clave] = nuevoElemento;
        return true;
    }

    public ElementoAfectadoAgua RegistrarElementoRapido(
        string idElemento,
        Transform objetivo,
        TipoElementoAfectadoAgua tipo,
        float tiempoMaximoInmersion = 25f,
        bool destruirAlMorir = false)
    {
        if (string.IsNullOrWhiteSpace(idElemento) || objetivo == null) return null;

        ElementoAfectadoAgua elem = new ElementoAfectadoAgua(idElemento, objetivo, tipo, tiempoMaximoInmersion);
        elem.destruirObjetoAlMorir = destruirAlMorir;

        if (!RegistrarElementoVulnerable(elem)) return null;
        return elem;
    }

    public bool RemoverElementoVulnerable(string idElemento)
    {
        if (string.IsNullOrWhiteSpace(idElemento)) return false;
        string clave = idElemento.Trim().ToLowerInvariant();

        if (!indiceElementosPorId.TryGetValue(clave, out ElementoAfectadoAgua elem)) return false;

        indiceElementosPorId.Remove(clave);
        elementosAfectados.Remove(elem);
        return true;
    }

    public int LimpiarElementosNulosODestruidos()
    {
        int removidos = 0;

        for (int i = elementosAfectados.Count - 1; i >= 0; i--)
        {
            ElementoAfectadoAgua elem = elementosAfectados[i];
            if (elem == null || elem.objetivo == null)
            {
                if (elem != null && !string.IsNullOrWhiteSpace(elem.idElemento))
                {
                    indiceElementosPorId.Remove(elem.idElemento);
                }
                elementosAfectados.RemoveAt(i);
                removidos++;
            }
        }

        return removidos;
    }

    public ZonaInundable BuscarZonaQueContienePosicion(Vector3 posicionMundo)
    {
        for (int i = 0; i < zonasInundables.Count; i++)
        {
            ZonaInundable zona = zonasInundables[i];
            if (zona == null || zona.volumenZona == null) continue;

            if (zona.volumenZona.bounds.Contains(posicionMundo))
            {
                return zona;
            }
        }
        return null;
    }

    public void ReasignarZonasDeElementos()
    {
        for (int i = 0; i < elementosAfectados.Count; i++)
        {
            ElementoAfectadoAgua elem = elementosAfectados[i];
            if (elem == null || elem.objetivo == null) continue;

            ZonaInundable zona = BuscarZonaQueContienePosicion(elem.objetivo.position);
            elem.idZonaAsignada = zona != null ? zona.idZona : "";
        }
    }

    public void ObtenerElementosPorTipo(TipoElementoAfectadoAgua tipo, List<ElementoAfectadoAgua> resultado)
    {
        if (resultado == null) return;
        resultado.Clear();

        for (int i = 0; i < elementosAfectados.Count; i++)
        {
            ElementoAfectadoAgua elem = elementosAfectados[i];
            if (elem != null && elem.tipo == tipo)
            {
                resultado.Add(elem);
            }
        }
    }

    public void ObtenerElementosPorEstado(EstadoElementoSumergido estado, List<ElementoAfectadoAgua> resultado)
    {
        if (resultado == null) return;
        resultado.Clear();

        for (int i = 0; i < elementosAfectados.Count; i++)
        {
            ElementoAfectadoAgua elem = elementosAfectados[i];
            if (elem != null && elem.estadoActual == estado)
            {
                resultado.Add(elem);
            }
        }
    }

    public int ObtenerCantidadElementosPorEstado(EstadoElementoSumergido estado)
    {
        int conteo = 0;
        for (int i = 0; i < elementosAfectados.Count; i++)
        {
            ElementoAfectadoAgua elem = elementosAfectados[i];
            if (elem != null && elem.estadoActual == estado)
            {
                conteo++;
            }

        }
        return conteo;
    }

    public bool RestaurarSaludElemento(string idElemento)
    {
        ElementoAfectadoAgua elem = obtenerElementoPorId(idElemento);
        if (elem == null) return false;

        elem.saludHidrica = 1f;
        elem.tiempoSumergidoAcumulado = 0f;
        elem.estaSumergido = false;
        elem.profundidadActual = 0f;
        elem.estadoActual = EstadoElementoSumergido.Saludable;
        return true;
    }

    // apartado de repercisopnes como ne la cosecja, vegentacion, estructuras y fuego

    protected void ActualizarElementosAfectadosPorAgua(float dt)
    {
        if (!habilitarDanoAElementos || elementosAfectados.Count == 0)
        {
            elementosEnEstresCount = 0;
            return;
        }

        int enEstres = 0;

        for (int i = elementosAfectados.Count - 1; i >=0; i--)
        {
            ElementoAfectadoAgua elem = elementosAfectados[i];
            if (elem == null || elem.objetivo == null) continue;
            if (elem.EstaMuertoOPodrido) continue;

            float profundidad = CalcularProfundidadParaElemento(elem);
            elem.profundidadActual = profundidad;
            elem.estaSumergido = profundidad >= elem.profundidadMinimaAfectacion;

            EstadoElementoSumergido  estadoPrevio = elem.estadoActual;

            if (elem.estaSumergido)
            {
                ProcesarInmersionElemento(elem, dt);
            }
            else
            {
                ProcesarRecuperacionElemento(elem, dt);
            }

            EstadoElementoSumergido nuevoEstado = EvaluarEstadoHidricoElemento(elem);
            elem.estadoActual = nuevoEstado;

            if (estadoPrevio != nuevoEstado)
            {
                OnEstadoElementoCambiado?.Invoke(elem, nuevoEstado);

                if (nuevoEstado == EstadoElementoSumergido.PodridoOMuerto)
                {
                    AplicarMuerteOPudricionElemento(elem);
                }
            }

            if (elem.estadoActual == EstadoElementoSumergido.EstresHidrico || elem.estadoActual == EstadoElementoSumergido.DanadoPorAgua)
            {
                enEstres++;
            }
        }
        elementosEnEstresCount = enEstres;
    }

    protected float CalcularProfundidadParaElemento(ElementoAfectadoAgua elem)
    {
        if (elem == null || elem.objetivo == null) return 0f;


        ZonaInundable zona = null;
        if (!string.IsNullOrWhiteSpace(elem.idZonaAsignada)) 
        {
            zona = ObtenerZonaPorId(elem.idZonaAsignada);
        }

        if (zona == null)
        {
            zona = BuscarZonaQueContienePosicion(elem.objetivo.position);
            if (zona != null)
            {
                elem.idZonaAsignada = zona.idZona;
            }
        }

        if (zona == null || !zona.EstaInundada) return 0f;

        if (zona.volumenZona != null && !zona.volumenZona.bounds.Contains(elem.objetivo.position))
        {
            return 0f;
        }

        float profundidad = zona.alturaActualAgua - elem.objetivo.position.y;
        return Mathf.Max(0f, profundidad);
    }

    protected void ProcesarInmersionElemento(ElementoAfectadoAgua elem, float dt)
    {
        if (elem == null) return;

        float multTipo = ObtenerMultiplicadorDanoPorTipo(elem.tipo);
        float factorProfundidad = 1f + Mathf.Clamp01(elem.profundidadActual * 0.35f);
        float danoPorSegundo = (1f / Mathf.Max(1f, elem.tiempoMaximoInmersionSegundos)) * multTipo * factorProfundidad;

        elem.saludHidrica = Mathf.Clamp01(elem.saludHidrica - (danoPorSegundo * dt));
    }

    protected void ProcesarRecuperacionElemento(ElementoAfectadoAgua elem, float dt)
    {
        if (elem == null || elem.EstaMuertoOPodrido) return;
        if (elem.tipo ==  TipoElementoAfectadoAgua.FogataOFuego) return;

        if (elem.tiempoSumergidoAcumulado > 0f)
        {
            elem.tiempoSumergidoAcumulado = Mathf.Max(0f, elem.tiempoSumergidoAcumulado - (dt * 0.5f));
        }

        if (elem.saludHidrica < 1f && elem.tasaRecuperacionEnSeco > 0f)
        {
            float recuperacion = (elem.tasaRecuperacionEnSeco / Mathf.Max(1f, elem.tiempoMaximoInmersionSegundos)) * dt;
            elem.saludHidrica = Mathf.Clamp01(elem.saludHidrica + recuperacion);
        }
    }

    public float ObtenerMultiplicadorDanoPorTipo(TipoElementoAfectadoAgua tipo)
    {
        switch (tipo)
        {
            case TipoElementoAfectadoAgua.Cosecha:
                return multiplicadorDanoCosechas;
            case TipoElementoAfectadoAgua.VegetacionSilvestre:
                return multiplicadorDanoCosechas;
            case TipoElementoAfectadoAgua.EstructuraMadera:
                return multiplicadorDanoEstructuras;
            case TipoElementoAfectadoAgua.FogataOFuego:
                return velocidadApagadoFuego;
            case TipoElementoAfectadoAgua.ObjetoSuelto:
                return 0.45f;
            case TipoElementoAfectadoAgua.EntidadViva:
                return 1f;
            default:
                return 1f;
        }
    }

    public EstadoElementoSumergido EvaluarEstadoHidricoElemento(ElementoAfectadoAgua elem)
    {
        if (elem == null) return EstadoElementoSumergido.Saludable;


        if (elem.saludHidrica <= 0.001f)
        {
            return EstadoElementoSumergido.PodridoOMuerto;
        }

        if (elem.saludHidrica <= umbralSaludDanado)
        {
            return EstadoElementoSumergido.DanadoPorAgua;
        }

        if (elem.saludHidrica <= umbralSaludEstresHidrico)
        {
            return EstadoElementoSumergido.EstresHidrico;
        }

        return EstadoElementoSumergido.Saludable;
    }

    protected void AplicarMuerteOPudricionElemento(ElementoAfectadoAgua elem)
    {
        if (elem == null) return;

        elem.saludHidrica = 0f;
        elem.estadoActual = EstadoElementoSumergido.PodridoOMuerto;

        if (elem.tipo == TipoElementoAfectadoAgua.FogataOFuego)
        {
            totalFuegosApagados++;
            OnFuegoApagadoPorAgua?.Invoke(elem);
        }

        else
        {
            totalElementosPerdidos++;
            RegistrarPerdidaEnEventosDeZona(elem.idZonaAsignada);
            OnElementoPodridoOMuerto?.Invoke(elem);
        }

        if (elem.destruirObjetoAlMorir && elem.objetivo != null)
        {
            Destroy(elem.objetivo.gameObject);
        }
    }

    protected void RegistrarPerdidaEnEventosDeZona(string idZona)
    {
        if (eventosActivos.Count == 0) return;

        for (int i = 0; i < eventosActivos.Count; i++)
        {
            EventoInundacionActivo ev = eventosActivos[i];
            if (ev == null) continue;
            if (ev.faseActual == FaseEventoInundacion.Finalizado || ev.faseActual == FaseEventoInundacion.Inactivo) continue;

            if (string.IsNullOrEmpty(ev.idZonaObjetivo) || ev.idZonaObjetivo == idZona)
            {
                ev.elementosPerdidosDuranteEvento++;
            }
        }
    }

    public bool ForzarPudricionElemento(string idElemento)
    {
        ElementoAfectadoAgua elem = obtenerElementoPorId(idElemento);
        if (elem == null || elem.EstaMuertoOPodrido) return false;

        EstadoElementoSumergido estadoPrevio = elem.estadoActual;
        elem.saludHidrica = 0f;
        elem.estadoActual = EstadoElementoSumergido.PodridoOMuerto;

        if (estadoPrevio != elem.estadoActual)
        {
            OnEstadoElementoCambiado?.Invoke(elem, elem.estadoActual);
        }

        AplicarMuerteOPudricionElemento(elem);
        return true;
    }

    public int ApagarTodosLosFuegosEnZona(string idZona)
    {
        if (string.IsNullOrWhiteSpace(idZona)) return 0;
        string clave = idZona.Trim().ToLowerInvariant();
        int apagados = 0;

        for (int i = 0; i < elementosAfectados.Count; i++)
        {
            ElementoAfectadoAgua elem = elementosAfectados[i];
            if (elem == null ||elem.EstaMuertoOPodrido) continue;
            if (elem.tipo != TipoElementoAfectadoAgua.FogataOFuego) continue;
            if (elem.idZonaAsignada != clave) continue;

            AplicarMuerteOPudricionElemento(elem);
            apagados++;
        }
        return apagados;
    }
}
