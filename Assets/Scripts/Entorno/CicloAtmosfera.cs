using System;
using System.Collections.Generic;
using UnityEngine;


public enum CategoriaEventoAtmosferico
{
    BeneficioRecursos,
    VientoYCorrientes,
    RiesgoDesastre,
    AnomaliaTermica,
    VisibilidadYAtmosfera
}

public enum RarezaEventoAtmosferico
{
    Comun,
    PocoComun,
    Raro,
    Epico,
    Catastrofico
}

public enum FaseEventoAtmosferico
{
    Entrada,
    Pico,
    Salida,
    Finalizado
}

public enum MotivoCancelacionEvento
{
    Ninguno,
    ExpiracionNatural,
    CanceladoManualmente,
    ReemplazadoPorExclusividad,
    LimpiezaEscena
}

[Serializable]
public class DefinicionEventoAtmosferico
{
    public string idEvento;
    public string nombreVisible;
    [TextArea(2, 4)] public string descripcion;
    public CategoriaEventoAtmosferico categoria = CategoriaEventoAtmosferico.BeneficioRecursos;
    public RarezaEventoAtmosferico rareza = RarezaEventoAtmosferico.Comun;

    [Min(0f)] public float pesoBase = 10f;
    [Min(1f)] public float duracionMinima = 25f;
    [Min(2f)] public float duracionMaxima = 60f;
    [Min(0.5f)] public float tiempoEntrada = 4f;
    [Min(0.5f)] public float tiempoSalida = 5f;
    [Min(0f)] public float cooldownTrasFinalizar = 45f;

    [Range(0.2f, 3f)] public float multiplicadorCosecha = 1f;
    [Range(0.2f, 3f)] public float multiplicadorViento = 1f;
    [Range(0.2f, 3f)] public float multiplicadorRiesgoDesastre = 1f;
    [Range(0.2f, 3f)] public float multiplicadorPropagacionFuego = 1f;
    [Range(0.2f, 2f)] public float multiplicadorVisibilidad = 1f;

    public bool permiteDuplicados = false;
    public List<string> idsIncompatibles = new List<string>();
    public List <string> idssinergia = new List<string>();
    public string idEventoEncadenado = "";
    [Range(0f, 1f)] public float probabilidadEncadenado = 0f;

    public DefinicionEventoAtmosferico(
        string idEvento,
        string nombreVisible,
        CategoriaEventoAtmosferico categoria,
        RarezaEventoAtmosferico rareza,
        float pesoBase,
        float duracionMinima,
        float duracionMaxima)
    {
        this.idEvento = idEvento;
        this.nombreVisible = nombreVisible;
        this.descripcion = "";
        this.categoria = categoria;
        this.rareza = rareza;
        this.pesoBase = Mathf.Max(0f, pesoBase);
        this.duracionMinima = Mathf.Max(1f, duracionMinima);
        this.duracionMaxima = Mathf.Max(this.duracionMinima, duracionMaxima);
        this.tiempoEntrada = 4f;
        this.tiempoSalida = 5f;
        this.cooldownTrasFinalizar = 45f;

    }
}

[Serializable]
public class EventoAtmosfericoActivo

{
    public int instanciaId;
    public DefinicionEventoAtmosferico definicion;
    public FaseEventoAtmosferico faseActual;
    public float duracionTotal;
    public float tiempoTranscurrido;
    public float intensidadNormalizada;
    public float pesoAlMomentoDeTirada;
    public bool tieneSinergiaActiva;

    public EventoAtmosfericoActivo(
        int instanciaId,
        DefinicionEventoAtmosferico definicion,
        float duracionTotal,
        float pesoAlMomentoDeTirada)
    {
        this.instanciaId = instanciaId;
        this.definicion = definicion;
        this.faseActual = FaseEventoAtmosferico.Entrada;
        this.duracionTotal = Mathf.Max(2f, duracionTotal);
        this.tiempoTranscurrido = 0f;
        this.intensidadNormalizada = 0f;
        this.pesoAlMomentoDeTirada = pesoAlMomentoDeTirada;
        this.tieneSinergiaActiva = false;
    }
    public float ProgresoNormalizado => duracionTotal > 0f ? Mathf.Clamp01(tiempoTranscurrido / duracionTotal) : 1f;
    public float TiempoRestante => Mathf.Max(0f, duracionTotal - tiempoTranscurrido);

}

[Serializable]
public class ModificadorExternoProbabilidad
{
    public string idOrigen;
    public CategoriaEventoAtmosferico categoriaObjetivo;
    public float multiplicadorPeso;
    public float duracionRestante;
    public bool esPermanente;

    public ModificadorExternoProbabilidad(
        string idOrigen,
        CategoriaEventoAtmosferico categoriaObjetivo,
        float multiplicadorPeso,
        float duracion = 0f)
    {
        this.idOrigen = idOrigen;
        this.categoriaObjetivo = categoriaObjetivo;
        this.multiplicadorPeso = Mathf.Clamp(multiplicadorPeso, 0f, 10f);
        this.duracionRestante = Mathf.Max(0f, duracion);
        this.esPermanente = duracion <= 0f;
    
    }
}
[Serializable]
public class RegistroHistorialEvento
{
    public int instanciaId;
    public string idEvento;
    public CategoriaEventoAtmosferico categoria;
    public RarezaEventoAtmosferico rareza;
    public float tiempoJuegoInicio;
    public float tiempoJuegoFin;
    public MotivoCancelacionEvento motivoFin;

    public RegistroHistorialEvento(EventoAtmosfericoActivo activo, float tiempoFin, MotivoCancelacionEvento motivo)
    {
        this.instanciaId = activo.instanciaId;
        this.idEvento = activo.definicion != null ? activo.definicion.idEvento : "desconocido";
        this.categoria = activo.definicion != null ? activo.definicion.categoria : CategoriaEventoAtmosferico.BeneficioRecursos;
        this.rareza = activo.definicion != null ? activo.definicion.rareza : RarezaEventoAtmosferico.Comun;
        this.tiempoJuegoInicio = Mathf.Max(0f, tiempoFin - activo.tiempoTranscurrido);
        this.tiempoJuegoFin = tiempoFin;
        this.motivoFin = motivo;
    }
}

[Serializable]
public class ResultadoEvaluacionTirada
{
    public int numeroTirada;
    public bool eventoDisparado;
    public string idEventoSeleccionado;
    public int candidatosEvaluados;
    public float pesoTotalAcumulado;
    public float valorRuletaObtenido;
    public string motivoFallo;
}

[Serializable]
public class ResumenEstadoAtmosferico
{
    public bool motorActivo;
    public int eventosActivos;
    public int sinergiasActivas;
    public int eventosEnCooldown;
    public float tiempoProximaEvaluacion;
    public float probabilidadOcurrenciaEfectiva;
    public float tasaExitoTiradas;
    public string idEventoDominante;
    public float multCosecha;
    public float multViento;
    public float multRiesgoDesastre;
    public float multPropagacionFuego;
    public float multVisibilidad;
}


public class CicloAtmosfera : MonoBehaviour
{
    public static CicloAtmosfera Instancia {get; private set;}

    // config gen del motor
    public bool motorActivo =  true;
    [Min(2f)] public float intervaloEvaluacionMin = 18f;
    [Min(4f)] public float intervaloEvaluacionMax = 42f;
    [Range(0f, 1f)] public float probabilidadBaseOcurrencia = 0.65f;
    [Min(1)] public int maxEventosSimultaneos = 3;

    public bool cargarCatalogoPorDefectoSiVacio = true;
    public bool validarCatalogoAlIniciar = true;

    [Min(5)] public int maxRegistrosHistorial = 50;
    public bool usarCurvaSuaveIntensidad = true;


    //sistema de proteccion tra las rachas vacias
    public bool habilitarSistemaPity = true;
    [Range(0f, 0.25f)] public float incrementoPityPorFallo = 0.08f;
    [Range(0f, 0.6f)] public float pityMaximoAcumulado = 0.35f;

    // penalizacion por rep reciente
    public bool habilitarPenalizacionRepeticion = true;
    [Range(0.05f, 1f)] public float factorPenalizacionUltimoEvento = 0.35f;
    [Range(0.1f, 1f)] public float factorPenalizacionHistorialReciente = 0.65f;
    [Min(1)] public int ventanaHistorialPenalizacion = 4;

    //cooldowns, exclusividad, sinergias y encadenamiento
    public bool habilitarCooldownsEventos = true;
    public bool habilitarReglasExclusividad = true;
    public bool habilitarSinergias = true;
    public bool habilitarEncadenamientoEventos = true;
     public float bonificacionPesoPorSinergia = 1.35f;
     public float bonificacionIntensidadSinergia = 1.2f;

    //multiplicadores del gameplay
    [Min(0.1f)] public float velocidadSuavizadoMultiplicadores = 2.5f;
    [Range(0.1f, 1f)] public float minMultiplicadorGlobal = 0.25f;
    [Range(1.5f, 5f)] public float maxMultiplicadorGlobal = 3.5f;
    [Range(0.005f, 0.25f)] public float umbralNotificacionCambioMultiplicador = 0.05f;


    //factores de peso por rareza
    [Min(0f)] public float multiplicadorPEsoComun = 1.0f;
    [Min(0f)] public float multiplicadorPesoPocoComun = 0.8f;
    [Min(0f)] public float multiplicadorPesoRaro = 0.55f;
    [Min(0f)] public float multiplicadorPesoEpico = 0.35f;
    [Min(0f)] public float multiplicadorPesoCatastrofico = 0.2f;

    // catalogo de def
    public List<DefinicionEventoAtmosferico> catalogoEventos = new List<DefinicionEventoAtmosferico>();

    //estado gen, solo lect

    public float tiempoHastaProximaEvaluacion = 0f;
    public int eventosActivosCount = 0;
    public int totalTiradasRealizadas = 0;
    public int totalEventosDisparados = 0;

    public int tiradasFallidasConsecutivas = 0;
    public ResultadoEvaluacionTirada ultimaTirada = null;

    public int totalEventosFinalizados = 0;
    public int totalEventosCancelados = 0;

    public int modificadoresExternosCount = 0;
    public float bonoPityActual = 0f;
    public string ultimoIdEventoDisparado = "";

    public int eventosEnCooldownCount = 0;
    public int sinergiasActivasCount = 0;
    public int totalEventosEncadenados = 0;

    //multiplicadores actuales solo para lectura
    public float multiplicadorCosechaActual = 1f;
    public float multiplicadorVientoActual = 1f;
    public float multiplicadorRiesgoDesastreActual = 1f;
    public float multiplicadorPropagacionFuegoActual = 1f;
    public float multiplicadorVisibilidadActual = 1f;



    //eventos del sistema
    public event Action<EventoAtmosfericoActivo> OnEventoIniciado;
    public event Action<EventoAtmosfericoActivo, FaseEventoAtmosferico> OnEventoCambioFase;
    public event Action<EventoAtmosfericoActivo, MotivoCancelacionEvento> OnEventoFinalizado;
    public event Action<ResultadoEvaluacionTirada> OnTiradaEvaluada;
    public event Action<int> OnCatalogoActualizado;

    public event Action<ModificadorExternoProbabilidad> OnModificadorExternoAplicado;
    public event Action<string> OnModificadorExternoExpirado;

    public event Action<EventoAtmosfericoActivo, EventoAtmosfericoActivo> OnSinergiaActivada;
    public event Action<string, EventoAtmosfericoActivo> OnEventoEncadenadoDisparado;

    public event Action OnMultiplicadoresActualizados;

    public event Action<bool> OnEstadoMotorCambiado;
    public event Action OnSesionReiniciada;

    protected Dictionary<String, DefinicionEventoAtmosferico> indiceCatalogoPorId = new Dictionary<string, DefinicionEventoAtmosferico>(); 

    protected List<EventoAtmosfericoActivo> eventosActivos = new List<EventoAtmosfericoActivo>();
    protected int siguienteInstanciaId = 1;

    protected List<DefinicionEventoAtmosferico> candidatosTemp = new List<DefinicionEventoAtmosferico>();

    protected List<float> pesosTemp = new List<float>();

    protected List<RegistroHistorialEvento> historialEventos = new List<RegistroHistorialEvento>();

    protected List<ModificadorExternoProbabilidad> modificadoresExternos = new List<ModificadorExternoProbabilidad>();

    protected Dictionary<string, float> cooldownsPorId = new Dictionary<string, float>();
    protected List<string> clavesCooldownTemp = new List<string>();

    public float objetivoCosecha = 1f;
    protected float objetivoViento = 1f;
    protected float objetivoRiesgoDesastre = 1f;
    protected float objetivoPropagacionFuego = 1f;
    protected float objetivoVisibilidad = 1f;

    private void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }
        Instancia = this;
    }

    private void Start()
    {
        if (cargarCatalogoPorDefectoSiVacio && catalogoEventos.Count == 0)
        {
            InicializarCatalogoPorDefecto();
        }
        if (validarCatalogoAlIniciar)
        {
            ValidarIntegridadCatalogo();
        }
        ReconstruirIndiceCatalogo();
        ProgramarProximaEvaluacion();

        RestablecerMultiplicadoresInmediato();
    }
    private void OnDestroy()
    {
        CancelarTodosLosEventos(MotivoCancelacionEvento.LimpiezaEscena);
        if (Instancia == this)
        {
            Instancia = null;
        }
    }

    private void Update()
    {
        if (!motorActivo) return;
        if (DirectorClima.Instancia != null && DirectorClima.Instancia.climaPausado) return;

        float dt = Time.deltaTime;

        ActualizarEventosActivos(dt);

        ActualizarModificadoresExternos(dt);

        ActualizarCooldowns(dt);

        ActualizarMultiplicadoresGameplay(dt);


        tiempoHastaProximaEvaluacion -= dt;

        if (tiempoHastaProximaEvaluacion <= 0f)
        {
            EvaluarTiradaAtmosferica();
            ProgramarProximaEvaluacion();
        }
    } 
    public void InicializarCatalogoPorDefecto()
    {
        catalogoEventos.Clear();

        var brisaFertil = new DefinicionEventoAtmosferico(
            "brisa_fertil", "Brisa Fertil",
            CategoriaEventoAtmosferico.BeneficioRecursos, RarezaEventoAtmosferico.Comun,
            24f, 35f, 65f)
        {
            descripcion = "Aire templado y humedo que acelera el crecimiento y mejora la recoleccion,",
            multiplicadorCosecha = 1.45f,
            multiplicadorViento = 1.1f,
            multiplicadorPropagacionFuego = 0.85f,
            cooldownTrasFinalizar = 40f
        };

        brisaFertil.idsIncompatibles.Add("sequia_abrasadora");
        brisaFertil.idssinergia.Add("rocio_abundante");

        var rocioAbundante = new DefinicionEventoAtmosferico(
            "rocio_abundante", "Rocio Abundante",
            CategoriaEventoAtmosferico.BeneficioRecursos, RarezaEventoAtmosferico.PocoComun,
            16f, 30f, 55f)
        {
            descripcion = "Condensacion intensa que hidrata el terreno y frena focos de fuego.",
            multiplicadorCosecha = 1.35f,
            multiplicadorPropagacionFuego = 0.6f,
            multiplicadorVisibilidad = 0.9f,
            cooldownTrasFinalizar = 55f
        };

        rocioAbundante.idsIncompatibles.Add("sequia_abrasadora");
        rocioAbundante.idssinergia.Add("brisa_fertil");

        var rafagasCruzadas = new DefinicionEventoAtmosferico(
            "rafagas_cruzadas" , "Rafagas Cruzadas",
            CategoriaEventoAtmosferico.VientoYCorrientes, RarezaEventoAtmosferico.Comun,
            22f, 35f, 50f)
        {
            descripcion = "Corrientes de aire cambiantes que aumentan la fuerza del viento",
            multiplicadorViento = 1.65f,
            multiplicadorPropagacionFuego = 1.25f,
            cooldownTrasFinalizar = 35f,
            idEventoEncadenado = "vendaval_intenso",
            probabilidadEncadenado = 0.2f
        };

        var vendavalintenso = new DefinicionEventoAtmosferico(
            "vendaval_intenso", "Ventabval Intenso",
            CategoriaEventoAtmosferico.VientoYCorrientes,RarezaEventoAtmosferico.Raro,
            10f, 20f, 45f)
        {
            descripcion = "Vientos sostenidos de alta intensidad que elevan el riesgo climatico.",
            multiplicadorCosecha = 0.8f,
            multiplicadorViento = 2.2f,
            multiplicadorRiesgoDesastre = 1.4f,
            multiplicadorPropagacionFuego = 1.5f,
            multiplicadorVisibilidad = 0.85f,
            cooldownTrasFinalizar = 75f
        };
        vendavalintenso.idsIncompatibles.Add("calma_chicha");

        var calmaChicha = new DefinicionEventoAtmosferico(
            "calma_Chicha", "Calma Chicha",
            CategoriaEventoAtmosferico.VientoYCorrientes, RarezaEventoAtmosferico.PocoComun,
            14f, 30f, 55f)
        {
            descripcion = "Ausencia casi total de viento. reduce la dsiperson del fuegp pero estanca el aire",
            multiplicadorViento = 0.35f,
            multiplicadorPropagacionFuego = 0.7f,
            multiplicadorVisibilidad = 1.1f,
            cooldownTrasFinalizar = 50f
        };
        calmaChicha.idsIncompatibles.Add("vendaval_intenso");

        var presionInestable = new DefinicionEventoAtmosferico(
            "presion_inestable", "Presion Inestable",
            CategoriaEventoAtmosferico.RiesgoDesastre, RarezaEventoAtmosferico.PocoComun,
            15f, 25f, 50f)
        {
            descripcion = "Caida barometrica abrupta que incrementa la probabilidad de desastres.",
            multiplicadorViento = 1.3f,
            multiplicadorRiesgoDesastre = 1.75f,
            cooldownTrasFinalizar = 65f,
            idEventoEncadenado = "tension_tectonica",
            probabilidadEncadenado = 0.25f
        };
        var tensionTectonica = new DefinicionEventoAtmosferico(
            "tension_tectonica", "Tension Tectonica",
            CategoriaEventoAtmosferico.RiesgoDesastre, RarezaEventoAtmosferico.Epico,
            6f, 20f, 40f)
        {
            descripcion = "Actividad subterranea y atmosferica critica que dispara el riesgo de desastres.",
            multiplicadorCosecha = 0.85f,
            multiplicadorRiesgoDesastre = 2.3f,
            cooldownTrasFinalizar = 110f
        };

        var sequiaAbrasadora = new DefinicionEventoAtmosferico(
            "sequia_abrasadora", "Sequia Abrasadora",
            CategoriaEventoAtmosferico.AnomaliaTermica, RarezaEventoAtmosferico.Raro,
            9f, 35f, 70f)
        {
            descripcion = "Calor seco extremo que castiga cultivos y vuelve muy agresivo al fuego.",
            multiplicadorCosecha = 0.55f,
            multiplicadorRiesgoDesastre = 1.35f,
            multiplicadorPropagacionFuego = 2.1f,
            cooldownTrasFinalizar = 95f
        };
        sequiaAbrasadora.idsIncompatibles.Add("brisa_fertil");
        sequiaAbrasadora.idsIncompatibles.Add("rocio_abundante");

        catalogoEventos.Add(brisaFertil);
        catalogoEventos.Add(rocioAbundante);
        catalogoEventos.Add(rafagasCruzadas);
        catalogoEventos.Add(vendavalintenso);
        catalogoEventos.Add(calmaChicha);
        catalogoEventos.Add(presionInestable);
        catalogoEventos.Add(tensionTectonica);
        catalogoEventos.Add(sequiaAbrasadora);

    }
    
    public void ValidarIntegridadCatalogo()
    {
        HashSet<string> idsVistos = new HashSet<string>();

        for (int  i = catalogoEventos.Count - 1; i >= 0; i--)
        {
            DefinicionEventoAtmosferico def = catalogoEventos[i];
            if (def == null)
            {
                catalogoEventos.RemoveAt(i);
                continue;
            }

            if (string.IsNullOrWhiteSpace(def.idEvento))
            {
                def.idEvento = $"evento_auto_{i}";
            }
            else
            {
                def.idEvento = def.idEvento.Trim().ToLowerInvariant();
            }

            if (idsVistos.Contains(def.idEvento))
            {
                catalogoEventos.RemoveAt(i);
                continue;
            }
            idsVistos.Add(def.idEvento);

            if (string.IsNullOrWhiteSpace(def.nombreVisible))
            {
                def.nombreVisible = def.idEvento;
            }

            def.pesoBase = Mathf.Max(0f, def.pesoBase);
            def.duracionMinima = Mathf.Max(2f, def.duracionMinima);
            def.duracionMaxima = Mathf.Max(def.duracionMinima, def.duracionMaxima);
            def.tiempoEntrada = Mathf.Max(0.5f, def.tiempoEntrada);
            def.tiempoSalida = Mathf.Max(0.5f, def.tiempoSalida);
            def.cooldownTrasFinalizar = Mathf.Max(0f, def.cooldownTrasFinalizar);

            if (def.idsIncompatibles == null) def.idsIncompatibles = new List<string>();
            if (def.idssinergia == null) def.idssinergia = new List<string>();
        }
    }

    public void ReconstruirIndiceCatalogo()
    {
        indiceCatalogoPorId.Clear();

        foreach (DefinicionEventoAtmosferico def in catalogoEventos)
        {
            if (def == null || string.IsNullOrWhiteSpace(def.idEvento)) continue;
            indiceCatalogoPorId[def.idEvento] = def;
        }

        OnCatalogoActualizado?.Invoke(indiceCatalogoPorId.Count);
    }

    public DefinicionEventoAtmosferico ObtenerDefinicionPorId(string idEvento)
    {
        if (string.IsNullOrWhiteSpace(idEvento)) return null;
        string clave = idEvento.Trim().ToLowerInvariant();
        indiceCatalogoPorId.TryGetValue(clave, out DefinicionEventoAtmosferico def);
        return def; 
    }

    public bool RegistrarDefinicionEvento(DefinicionEventoAtmosferico nuevaDefinicion)
    {
        if (nuevaDefinicion == null || string.IsNullOrWhiteSpace(nuevaDefinicion.idEvento)) return false;

        string clave = nuevaDefinicion.idEvento.Trim().ToLowerInvariant();
        nuevaDefinicion.idEvento = clave;

        if (indiceCatalogoPorId.ContainsKey(clave)) return false;

        catalogoEventos.Add(nuevaDefinicion);

        indiceCatalogoPorId[clave] = nuevaDefinicion;

        OnCatalogoActualizado?.Invoke(catalogoEventos.Count);
        return true;
    }
    public void ProgramarProximaEvaluacion()
    {
        float min = Mathf.Min(intervaloEvaluacionMin, intervaloEvaluacionMax);
        float max = Mathf.Max(intervaloEvaluacionMin, intervaloEvaluacionMax );
        tiempoHastaProximaEvaluacion = UnityEngine.Random.Range(min, max);
    }
    public ResultadoEvaluacionTirada EvaluarTiradaAtmosferica(bool forzarOcurrencia = false)
    {
        totalTiradasRealizadas++;
        ResultadoEvaluacionTirada resultado = new ResultadoEvaluacionTirada
        {
            numeroTirada = totalTiradasRealizadas,
            eventoDisparado = false,
            idEventoSeleccionado = "",
            candidatosEvaluados = 0,
            pesoTotalAcumulado = 0f,
            valorRuletaObtenido = 0f,
            motivoFallo = ""
            
        };
        if (eventosActivos.Count >= maxEventosSimultaneos)
        {
            resultado.motivoFallo = "Limite de eventos simultaneos alcanzado";
            ultimaTirada = resultado;
            OnTiradaEvaluada?.Invoke(resultado);
            return resultado;
        }
        
        float probabilidadEfectiva = CalcularProbabilidadOcurrenciaEfectiva();
        if (!forzarOcurrencia && UnityEngine.Random.value > probabilidadEfectiva)
        {
            tiradasFallidasConsecutivas++;
            resultado.motivoFallo = "No supero la probabilidad base ocurrencia";
            ultimaTirada = resultado;
            OnTiradaEvaluada?.Invoke(resultado);
            return resultado;
        }

        float pesoTotal = RecopilarCandidatosElegibles();
        resultado.candidatosEvaluados = candidatosTemp.Count;
        resultado.pesoTotalAcumulado = pesoTotal;

        if (candidatosTemp.Count == 0 || pesoTotal <= 0f)
        {
            tiradasFallidasConsecutivas++;
            resultado.motivoFallo = "No hay candidatos elegibles con peso positivo";
            ultimaTirada = resultado;
            OnTiradaEvaluada?.Invoke(resultado);
            return resultado;
        }

        int indiceElegido = SeleccionarIndicePorRuleta(pesoTotal, out float valorRuleta);
        resultado.valorRuletaObtenido = valorRuleta;

        if (indiceElegido < 0 || indiceElegido >= candidatosTemp.Count)
        {
            tiradasFallidasConsecutivas++;
            resultado.motivoFallo = "Error al resolver indice de ruleta";
            ultimaTirada = resultado;
            OnTiradaEvaluada?.Invoke(resultado);
            return resultado;
        }
        DefinicionEventoAtmosferico elegido = candidatosTemp[indiceElegido];
        float pesoElegido = pesosTemp[indiceElegido];

        EventoAtmosfericoActivo activado = ActivarEventoDesdeDefinicion(elegido, pesoElegido);
        if (activado != null)
        {
            tiradasFallidasConsecutivas = 0;
            resultado.eventoDisparado = true;
            resultado.idEventoSeleccionado = elegido.idEvento;
        }
        else
        {
            tiradasFallidasConsecutivas++;
            resultado.motivoFallo = "No se pudo instanciar el evento seleccionado";
        }

        ultimaTirada = resultado;
        OnTiradaEvaluada?.Invoke(resultado);
        return resultado;
    }

    protected float RecopilarCandidatosElegibles()
    {
        candidatosTemp.Clear();
        pesosTemp.Clear();

        float pesoTotal = 0f;

        for (int i = 0; i < catalogoEventos.Count; i++)
        {
            DefinicionEventoAtmosferico def = catalogoEventos[i];
            if (!EsCandidatoElegibleBasico(def)) continue;

            float pesoEfectivo = CalcularPesoEfectivoCandidato(def);
            if (pesoEfectivo <= 0f) continue;

            candidatosTemp.Add(def);
            pesosTemp.Add(pesoEfectivo);
            pesoTotal += pesoEfectivo;
        }
        return pesoTotal;
    }
    protected virtual bool EsCandidatoElegibleBasico(DefinicionEventoAtmosferico def)
    {
        if (def == null || def.pesoBase <= 0f) return false;
        if (!def.permiteDuplicados && EstaEventoActivo(def.idEvento)) return false;
        if (habilitarCooldownsEventos && EstaEnCooldown(def.idEvento)) return false;
        if (habilitarReglasExclusividad && TieneIncompatibilidadConActivos(def)) return false;
        return true;
    }

    protected virtual float CalcularPesoEfectivoCandidato(DefinicionEventoAtmosferico def)
    {
        if (def == null) return 0f;

        float factorRareza = ObtenerFactorRareza(def.rareza);
        float factorExterno = ObtenerMultiplicadorCategoriaExterno(def.categoria);
        float factorRepeticion = CalcularFactorPenalizacionRepeticion(def.idEvento);
        float factorSinergia = CalcularFactorSinergiaCandidato(def);

        return Mathf.Max(0f, def.pesoBase * factorRareza * factorExterno * factorRepeticion * factorSinergia);

    }
    public float ObtenerFactorRareza(RarezaEventoAtmosferico rareza)
    {
        switch (rareza)
        {
            case RarezaEventoAtmosferico.Comun: return multiplicadorPEsoComun;
            case RarezaEventoAtmosferico.PocoComun: return multiplicadorPesoPocoComun;
            case RarezaEventoAtmosferico.Raro: return multiplicadorPesoRaro;
            case RarezaEventoAtmosferico.Epico: return multiplicadorPesoEpico;
            case RarezaEventoAtmosferico.Catastrofico: return multiplicadorPesoCatastrofico;
            default: return 1f;
        }
    }

    protected int SeleccionarIndicePorRuleta(float pesoTotal, out float valorObtenido)
    {
        valorObtenido = UnityEngine.Random.Range(0f, pesoTotal);
        float acumulado = 0f;

        for (int i = 0; i < pesosTemp.Count; i++)
        {
            acumulado += pesosTemp[i];
            if (valorObtenido <= acumulado)
            {
                return i;
            }
        }

        return pesosTemp.Count - 1;
    }

    public EventoAtmosfericoActivo ActivarEventoDesdeDefinicion(DefinicionEventoAtmosferico def, float pesoEnTirada = 0f)
    {
        if (def == null) return null;

        float duracion = UnityEngine.Random.Range(def.duracionMinima, def.duracionMaxima);
        EventoAtmosfericoActivo nuevo = new EventoAtmosfericoActivo(
            siguienteInstanciaId++,
            def,
            duracion,
            pesoEnTirada > 0f ? pesoEnTirada : def.pesoBase);
        
        eventosActivos.Add(nuevo);
        eventosActivosCount = eventosActivos.Count;
        totalEventosDisparados++;

        ultimoIdEventoDisparado = def.idEvento;

        RecalcularSinergiasActivas();

        OnEventoIniciado?.Invoke(nuevo);
        return nuevo;
    }

    public bool EstaEventoActivo(string idEvento)
    {
        if (string.IsNullOrWhiteSpace(idEvento)) return false;
        string clave = idEvento.Trim().ToLowerInvariant();

        for (int i = 0; i < eventosActivos.Count; i++)
        {
            EventoAtmosfericoActivo activo = eventosActivos[i];
            if (activo != null && activo.definicion != null && activo.definicion.idEvento == clave)
            {
                return true;
            }
        }
        return false;
    }

    protected void ActualizarEventosActivos(float dt)
    {
        if (eventosActivos.Count == 0)
        {
            eventosActivosCount = 0;
            return;
        }

        for (int i = eventosActivos.Count - 1; i >= 0; i--)
        {
            EventoAtmosfericoActivo evento = eventosActivos[i];
            if (evento == null || evento.definicion == null)
            {
                eventosActivos.RemoveAt(i);
                continue;
            }

            evento.tiempoTranscurrido += dt;
            ActualizarFaseEIntensidadEvento(evento);

            if (evento.tiempoTranscurrido >= evento.duracionTotal)
            {
                FinalizarEventoEnIndice(i, MotivoCancelacionEvento.ExpiracionNatural);
            }
        }
        eventosActivosCount = eventosActivos.Count;
    }

    protected void ActualizarFaseEIntensidadEvento(EventoAtmosfericoActivo evento)
    {
        DefinicionEventoAtmosferico def = evento.definicion;
        float tiempoEntrada = Mathf.Min(def.tiempoEntrada, evento.duracionTotal * 0.4f);
        float tiempoSalida = Mathf.Min(def.tiempoSalida, evento.duracionTotal * 0.4f);
        float inicioSalida = Mathf.Max(tiempoEntrada, evento.duracionTotal - tiempoSalida);

        FaseEventoAtmosferico nuevaFase;
        float intensidadCalculada;

        if (evento.tiempoTranscurrido < tiempoEntrada)
        {
            nuevaFase = FaseEventoAtmosferico.Entrada;
            float t = tiempoEntrada > 0f ? Mathf.Clamp01(evento.tiempoTranscurrido / tiempoEntrada) : 1f;
            intensidadCalculada = usarCurvaSuaveIntensidad ? Mathf.SmoothStep(0f, 1f, t) : t;
        }

        else if (evento.tiempoTranscurrido < inicioSalida)
        {
            nuevaFase = FaseEventoAtmosferico.Pico;
            intensidadCalculada = 1f;
        }
        else
        {
            nuevaFase = FaseEventoAtmosferico.Salida;
            float tiempoEnSalida = evento.tiempoTranscurrido - inicioSalida;
            float t = tiempoSalida > 0f ? Mathf.Clamp01(tiempoEnSalida / tiempoSalida) : 1f;
            intensidadCalculada = usarCurvaSuaveIntensidad ? Mathf.SmoothStep(1f, 0f, t) : (1f - t); 
            
        }

        evento.intensidadNormalizada = Mathf.Clamp01(intensidadCalculada);

        if (evento.faseActual != nuevaFase)
        {
            evento.faseActual = nuevaFase;
            OnEventoCambioFase?.Invoke(evento, nuevaFase);
        }
    }
    protected virtual void FinalizarEventoEnIndice(int indice, MotivoCancelacionEvento motivo)
    {
        if (indice < 0 || indice >= eventosActivos.Count) return;

        EventoAtmosfericoActivo evento = eventosActivos[indice];
        eventosActivos.RemoveAt(indice);
        eventosActivosCount = eventosActivos.Count;

        if (evento == null) return;

        evento.faseActual = FaseEventoAtmosferico.Finalizado;
        evento.intensidadNormalizada = 0f;

        if (motivo == MotivoCancelacionEvento.ExpiracionNatural)
        {
            totalEventosFinalizados++;
        }
        else
        {
            totalEventosCancelados++;
        }
        RegistrarEnHistorial(evento, motivo);

        if (habilitarCooldownsEventos && evento.definicion != null && evento.definicion.cooldownTrasFinalizar > 0f)
        {
            RegistrarCooldownEvento(evento.definicion.idEvento, evento.definicion.cooldownTrasFinalizar);
        }

        RecalcularSinergiasActivas();

        if (habilitarEncadenamientoEventos && motivo == MotivoCancelacionEvento.ExpiracionNatural)
        {
            IntentarDispararEventoEncadenado(evento.definicion);
        }

        OnEventoFinalizado?.Invoke(evento, motivo);
    }

    public int CancelarEventoPorId(string idEvento, MotivoCancelacionEvento motivo = MotivoCancelacionEvento.CanceladoManualmente)
    {
        if(string.IsNullOrWhiteSpace(idEvento)) return 0;
        string clave = idEvento.Trim().ToLowerInvariant();
        int cancelados = 0;

        for (int i = eventosActivos.Count - 1; i >= 0; i--)
        {
            EventoAtmosfericoActivo activo = eventosActivos[i];
            if (activo != null && activo.definicion != null && activo.definicion.idEvento == clave)
            {
                FinalizarEventoEnIndice(i, motivo);
                cancelados++;
            }
        }

        return cancelados;
    
    }

    public bool CancelarEventoPorInstancia(int instanciaId, MotivoCancelacionEvento motivo = MotivoCancelacionEvento.CanceladoManualmente)
    {
        for (int i = eventosActivos.Count - 1; i >= 0; i--)
        {
            EventoAtmosfericoActivo activo = eventosActivos[i];
            if (activo != null && activo.instanciaId == instanciaId)
            {
                FinalizarEventoEnIndice(i, motivo);
                return true;
            }
        }
        return false;
    }
    public void CancelarTodosLosEventos(MotivoCancelacionEvento motivo = MotivoCancelacionEvento.LimpiezaEscena)
    {
        for (int i = eventosActivos.Count - 1; i >= 0; i--)
        {
            FinalizarEventoEnIndice(i, motivo);
        }
        eventosActivos.Clear();
        eventosActivosCount = 0;
    }

    protected void RegistrarEnHistorial(EventoAtmosfericoActivo activo, MotivoCancelacionEvento motivo)
    {
        if (activo == null) return;

        RegistroHistorialEvento registro = new RegistroHistorialEvento(activo, Time.time, motivo);
        historialEventos.Add(registro);

        int limite = Mathf.Max(5, maxRegistrosHistorial);
        while (historialEventos.Count > limite)
        {
            historialEventos.RemoveAt(0);
        }

    }
    public IReadOnlyList<EventoAtmosfericoActivo> ObtenerEventosActivos()
    {
        return eventosActivos;
    }

    public IReadOnlyList<RegistroHistorialEvento> ObtenerHistorialEventos()
    {
        return historialEventos;
    }

    public float CalcularProbabilidadOcurrenciaEfectiva()
    {
        if (!habilitarSistemaPity)
        {
            bonoPityActual = 0f;
            return Mathf.Clamp01(probabilidadBaseOcurrencia);
        }

        bonoPityActual = Mathf.Min(pityMaximoAcumulado, tiradasFallidasConsecutivas * incrementoPityPorFallo);
        return Mathf.Clamp01(probabilidadBaseOcurrencia + bonoPityActual);
    }

    public float CalcularFactorPenalizacionRepeticion(string idEvento)
    {
        if (!habilitarPenalizacionRepeticion || string.IsNullOrWhiteSpace(idEvento)) return 1f;

        string clave = idEvento.Trim().ToLowerInvariant();
        if (!string.IsNullOrEmpty(ultimoIdEventoDisparado) && ultimoIdEventoDisparado == clave)
        {
            return factorPenalizacionUltimoEvento;
        }
        if (historialEventos.Count == 0) return 1f;

        int limiteInicio = Mathf.Max(0, historialEventos.Count - ventanaHistorialPenalizacion);
        for (int i = historialEventos.Count - 1; i >= limiteInicio; i--)
        {
            RegistroHistorialEvento reg = historialEventos[i];
            if (reg != null && reg.idEvento == clave)
            {
                return factorPenalizacionHistorialReciente;
            }
        }
        return 1f;
    }
    public void RegistrarModificadorProbabilidad(
        string idOrigen,
        CategoriaEventoAtmosferico categoriaObjetivo,
        float multiplicadorPeso,
        float duracion = 0f)
    {
        if (string.IsNullOrWhiteSpace(idOrigen)) return;
        string claveOrigen = idOrigen.Trim().ToLowerInvariant();

        for (int i = 0;i < modificadoresExternos.Count; i++)
        {
            ModificadorExternoProbabilidad existente = modificadoresExternos[i];
            if (existente != null && existente.idOrigen == claveOrigen && existente.categoriaObjetivo == categoriaObjetivo)
            {
                existente.multiplicadorPeso = Mathf.Clamp(multiplicadorPeso, 0f, 10f);
                existente.duracionRestante = Mathf.Max(0f, duracion);
                existente.esPermanente = duracion <= 0f;
                OnModificadorExternoAplicado?.Invoke(existente);
                return;
            }
        }

        ModificadorExternoProbabilidad nuevo = new ModificadorExternoProbabilidad(
            claveOrigen,
            categoriaObjetivo,
            multiplicadorPeso,
            duracion
        );

        modificadoresExternos.Add(nuevo);
        modificadoresExternosCount = modificadoresExternos.Count;
        OnModificadorExternoAplicado?.Invoke(nuevo);
    }

    public int RemoverModificadoresPorOrigen(string idOrigen)
    {
        if (string.IsNullOrWhiteSpace(idOrigen)) return 0;
        string claveOrigen = idOrigen.Trim().ToLowerInvariant();
        int removidos = 0;

        for (int i = modificadoresExternos.Count - 1; i >= 0; i--)
        {
            ModificadorExternoProbabilidad mod = modificadoresExternos[i];
            if (mod != null && mod.idOrigen == claveOrigen)
            {

                modificadoresExternos.RemoveAt(i);
                removidos++;
            }
        }

        modificadoresExternosCount = modificadoresExternos.Count;
        if (removidos > 0)
        {
            OnModificadorExternoExpirado?.Invoke(claveOrigen);
        }
        return removidos;
    }

    public void LimpiarModificadoresExternos()
    {
        modificadoresExternos.Clear();
        modificadoresExternosCount = 0;
    }

    protected void ActualizarModificadoresExternos(float dt)
    {
        if (modificadoresExternos.Count == 0)
        {
            
            modificadoresExternosCount = 0;
            return;
        }        

        for (int i = modificadoresExternos.Count - 1; i >= 0; i--)
        {
            ModificadorExternoProbabilidad mod = modificadoresExternos[i];
            if (mod == null)
            {
                modificadoresExternos.RemoveAt(i);
                continue;
            }
            if (mod.esPermanente) continue;

            mod.duracionRestante -= dt;

            if (mod.duracionRestante <= 0f)
            {
                string origenExpirado = mod.idOrigen;
                modificadoresExternos.RemoveAt(i);
                OnModificadorExternoExpirado?.Invoke(origenExpirado);
            }


        }


     modificadoresExternosCount = modificadoresExternos.Count;
    }

    public float ObtenerMultiplicadorCategoriaExterno(CategoriaEventoAtmosferico categoria)
    {
        float acumulado = 1f;

        for(int i = 0; i < modificadoresExternos.Count; i++)
        {
            ModificadorExternoProbabilidad mod = modificadoresExternos[i];
            if (mod != null && mod.categoriaObjetivo == categoria)
            {
                acumulado *= mod.multiplicadorPeso;
            }
        }
        return Math.Clamp(acumulado, 0f, 10f);
    }
    

    public void RegistrarCooldownEvento(string idEvento, float segundos)
    {
        if (string.IsNullOrWhiteSpace(idEvento) || segundos <= 0f) return;
        string clave = idEvento.Trim().ToLowerInvariant();
        cooldownsPorId[clave] = segundos;
        eventosEnCooldownCount = cooldownsPorId.Count;
    }

    public bool EstaEnCooldown(string idEvento)
    {
        if (string.IsNullOrWhiteSpace(idEvento)) return false;
        string clave = idEvento.Trim().ToLowerInvariant();
        return cooldownsPorId.TryGetValue(clave, out float restante) && restante > 0f;
    }

    public float ObtenerCooldownRestante(string idEvento)
    {
        if (string.IsNullOrWhiteSpace(idEvento)) return 0f;
        string clave = idEvento.Trim().ToLowerInvariant();
        return cooldownsPorId.TryGetValue(clave, out float restante) ? Mathf.Max(0f, restante) : 0f;
    }

    public void LimpiarTodosLosCooldowns()
    {
        cooldownsPorId.Clear();
        eventosEnCooldownCount = 0;
    }

    protected void ActualizarCooldowns(float dt)
    {
        if (cooldownsPorId.Count == 0)
        {
            eventosEnCooldownCount = 0;
            return;
        }

        clavesCooldownTemp.Clear();

        foreach (var par in cooldownsPorId)
        {
            clavesCooldownTemp.Add(par.Key);
        }

        for (int i = 0; i < clavesCooldownTemp.Count; i++)
        {
            string clave = clavesCooldownTemp[i];
            float nuevoTiempo = cooldownsPorId[clave] - dt;
            if (nuevoTiempo <= 0f)
            {
                cooldownsPorId.Remove(clave);
            }
            else
            {
                cooldownsPorId[clave] = nuevoTiempo;
            }
        }

        eventosEnCooldownCount = cooldownsPorId.Count;
    }

    public bool TieneIncompatibilidadConActivos(DefinicionEventoAtmosferico candidata)
    {
        if (candidata == null || eventosActivos.Count == 0) return false;

        for (int i = 0; i < eventosActivos.Count; i++)
        {
            EventoAtmosfericoActivo activo = eventosActivos[i];
            if (activo == null || activo.definicion == null) continue;

            if (SonEventosIncompatibles(candidata, activo.definicion))
            {
                return true;
            }
        }

        return false;
    }

    public bool SonEventosIncompatibles(DefinicionEventoAtmosferico a, DefinicionEventoAtmosferico b)
    {
        if (a == null || b == null) return false;

        if (a.idsIncompatibles != null && a.idsIncompatibles.Contains(b.idEvento)) return true;
        if (b.idsIncompatibles != null && b.idsIncompatibles.Contains(a.idEvento)) return true;

        return false;
    }

    public float CalcularFactorSinergiaCandidato(DefinicionEventoAtmosferico candidata)
    {
        if (!habilitarSinergias || candidata == null || eventosActivos.Count == 0) return 1f;
        if (candidata.idssinergia == null || candidata.idssinergia.Count == 0) return 1f;

        for (int i = 0; i < eventosActivos.Count; i++)
        {
            EventoAtmosfericoActivo activo = eventosActivos[i];
            if (activo == null || activo.definicion == null) continue;

            if (candidata.idssinergia.Contains(activo.definicion.idEvento))
            {
                return bonificacionPesoPorSinergia;
            }
        }

        return 1f;
    }

    protected void RecalcularSinergiasActivas()
    {
        sinergiasActivasCount = 0;

        for (int i = 0; i < eventosActivos.Count; i++)
        {
            if (eventosActivos[i] != null)
            {
                eventosActivos[i].tieneSinergiaActiva = false;
            }
        }

        if (!habilitarSinergias || eventosActivos.Count < 2) return;

        for (int i = 0; i < eventosActivos.Count; i++)
        {
            EventoAtmosfericoActivo eventoA = eventosActivos[i];
            if (eventoA == null || eventoA.definicion == null) continue;

            for (int j = i + 1; j < eventosActivos.Count; j++)
            {
                EventoAtmosfericoActivo eventoB = eventosActivos[j];
                if (eventoB == null || eventoB.definicion == null) continue;

                bool aConB = eventoA.definicion.idssinergia != null && eventoA.definicion.idssinergia.Contains(eventoB.definicion.idEvento);
                bool bConA = eventoB.definicion.idssinergia != null && eventoB.definicion.idssinergia.Contains(eventoA.definicion.idEvento);

                if (aConB || bConA)
                {
                    bool eraNueva = !eventoA.tieneSinergiaActiva || !eventoB.tieneSinergiaActiva;
                    eventoA.tieneSinergiaActiva = true;
                    eventoB.tieneSinergiaActiva = true;
                    sinergiasActivasCount++;

                    if (eraNueva)
                    {
                        OnSinergiaActivada?.Invoke(eventoA, eventoB);
                    }
                }
            }
        }
    }

    protected void IntentarDispararEventoEncadenado(DefinicionEventoAtmosferico origen)
    {
        if (origen == null || string.IsNullOrWhiteSpace(origen.idEventoEncadenado)) return;
        if (origen.probabilidadEncadenado <= 0f) return;
        if (eventosActivos.Count >= maxEventosSimultaneos) return;

        if (UnityEngine.Random.value <= origen.probabilidadEncadenado)
        {
            DefinicionEventoAtmosferico siguiente = ObtenerDefinicionPorId(origen.idEventoEncadenado);
            if (siguiente == null) return;
            if (!EsCandidatoElegibleBasico(siguiente)) return;

            EventoAtmosfericoActivo encadenado = ActivarEventoDesdeDefinicion(siguiente, siguiente.pesoBase);
            if (encadenado != null)
            {
                totalEventosEncadenados++;
                OnEventoEncadenadoDisparado?.Invoke(origen.idEvento, encadenado);
            }
        }
    }
    
    protected void ActualizarMultiplicadoresGameplay(float dt)
    {
        RecalcularObjetivosMultiplicadores();

        float factorLerp = Mathf.Clamp01(dt * velocidadSuavizadoMultiplicadores);

        float prevCosecha = multiplicadorCosechaActual;
        float prevViento = multiplicadorVientoActual;
        float prevDesastre = multiplicadorRiesgoDesastreActual;
        float prevFuego = multiplicadorPropagacionFuegoActual;
        float prevVisibilidad = multiplicadorVisibilidadActual;

        multiplicadorCosechaActual = Mathf.Lerp(multiplicadorCosechaActual, objetivoCosecha, factorLerp);
        multiplicadorVientoActual = Mathf.Lerp(multiplicadorVientoActual, objetivoViento, factorLerp);
        multiplicadorRiesgoDesastreActual = Mathf.Lerp(multiplicadorRiesgoDesastreActual, objetivoRiesgoDesastre, factorLerp);
        multiplicadorPropagacionFuegoActual = Mathf.Lerp(multiplicadorPropagacionFuegoActual, objetivoPropagacionFuego, factorLerp);
        multiplicadorVisibilidadActual = Mathf.Lerp(multiplicadorVisibilidadActual, objetivoVisibilidad, factorLerp);

        float deltaMax = Mathf.Max(
            Mathf.Abs(multiplicadorCosechaActual -prevCosecha),
            Mathf.Abs(multiplicadorVientoActual - prevViento),
            Mathf.Abs(multiplicadorRiesgoDesastreActual - prevDesastre),
            Mathf.Abs(multiplicadorPropagacionFuegoActual - prevFuego),
            Mathf.Abs(multiplicadorVisibilidadActual - prevVisibilidad)
        );
        if (deltaMax >= umbralNotificacionCambioMultiplicador)
        {
            OnMultiplicadoresActualizados?.Invoke();
        }
    }

    protected void RecalcularObjetivosMultiplicadores()
    {
        float cosecha = 1f;
        float viento = 1f;
        float desastre = 1f;
        float fuego = 1f;
        float visibilidad = 1f;

        for (int i = 0; i < eventosActivos.Count; i++)
        {
            EventoAtmosfericoActivo activo = eventosActivos[i];
            if (activo == null || activo.definicion == null) continue;
            if (activo.intensidadNormalizada <= 0.001f) continue;

            DefinicionEventoAtmosferico def = activo.definicion;
            float intensidad = activo.intensidadNormalizada;
            bool sinergia = activo.tieneSinergiaActiva;


            cosecha *= CalcularAporteMultiplicador(def.multiplicadorCosecha, intensidad, sinergia);
            viento *= CalcularAporteMultiplicador(def.multiplicadorViento, intensidad, sinergia);
            desastre *= CalcularAporteMultiplicador(def.multiplicadorRiesgoDesastre, intensidad, sinergia);
            fuego *= CalcularAporteMultiplicador(def.multiplicadorPropagacionFuego, intensidad, sinergia);
            visibilidad *= CalcularAporteMultiplicador(def.multiplicadorVisibilidad, intensidad, sinergia);
        }

        objetivoCosecha = Mathf.Clamp(cosecha, minMultiplicadorGlobal, maxMultiplicadorGlobal);
        objetivoViento = Mathf.Clamp(viento, minMultiplicadorGlobal, maxMultiplicadorGlobal);
        objetivoRiesgoDesastre = Mathf.Clamp(desastre, minMultiplicadorGlobal, maxMultiplicadorGlobal);
        objetivoPropagacionFuego = Mathf.Clamp(fuego, minMultiplicadorGlobal, maxMultiplicadorGlobal);
        objetivoVisibilidad = Mathf.Clamp(visibilidad, minMultiplicadorGlobal, 2f);
    }

    protected float CalcularAporteMultiplicador(float valorBase, float intensidad, bool tieneSinergia)
    {
        float intensidadEfectiva = tieneSinergia ? Mathf.Clamp01(intensidad * bonificacionIntensidadSinergia) : intensidad;

        return Mathf.Lerp(1f, valorBase, intensidadEfectiva);
    }

    public void RestablecerMultiplicadoresInmediato()
    {
        objetivoCosecha = 1f;
        objetivoViento = 1f;
        objetivoRiesgoDesastre = 1f;
        objetivoPropagacionFuego = 1f;
        objetivoVisibilidad = 1f;

        multiplicadorCosechaActual = 1f;
        multiplicadorVientoActual = 1f;
        multiplicadorRiesgoDesastreActual = 1f;
        multiplicadorPropagacionFuegoActual = 1f;
        multiplicadorVisibilidadActual = 1f;

        OnMultiplicadoresActualizados?.Invoke();
    }

    public float ObtenerMultiplicadorCosecha() => multiplicadorCosechaActual;
    public float ObtenerMultiplicadorViento() => multiplicadorVientoActual;
    public float ObtenerMultiplicadorRiesgoDesastre() => multiplicadorRiesgoDesastreActual;
    public float ObtenerMultiplicadorPropagacionFuego() => multiplicadorPropagacionFuegoActual;
    public float ObtenerMultiplicadorVisibilidad() => multiplicadorVisibilidadActual;

    
    public EventoAtmosfericoActivo ObtenerEventoActivoMasIntenso()
    {
        EventoAtmosfericoActivo dominante = null;
        float mayorIntensidad = -1f;

        for (int i = 0; i < eventosActivos.Count; i++)
        {
            EventoAtmosfericoActivo activo = eventosActivos[i];
            if (activo == null || activo.definicion == null) continue;

            if (activo.intensidadNormalizada > mayorIntensidad)
            {
                mayorIntensidad = activo.intensidadNormalizada;
                dominante = activo;
            }
        }

        return dominante;
    }

    public int ContarEventosActivosPorCategoria(CategoriaEventoAtmosferico categoria)
    {
        int conteo = 0;
        
        for (int i = 0; i < eventosActivos.Count; i++)
        {
            EventoAtmosfericoActivo activo = eventosActivos[i];
            if (activo != null && activo.definicion != null && activo.definicion.categoria == categoria)
            {
                conteo++;
            }
        }
        return conteo;
    }

    public bool HayEventoDeCategoriaActivo(CategoriaEventoAtmosferico categoria)
    {
        return ContarEventosActivosPorCategoria(categoria) > 0;
    }

    public void ObtenerEventosActivosPorCategoria(
        CategoriaEventoAtmosferico categoria,
        List<EventoAtmosfericoActivo> resultado)
    {
        if (resultado == null) return;
        resultado.Clear();

        for  (int i = 0; i < eventosActivos.Count; i++)
        {
            EventoAtmosfericoActivo activo = eventosActivos[i];
            if (activo != null && activo.definicion != null && activo.definicion.categoria == categoria)
            {
                resultado.Add(activo);
            }
        }
    }

    public float CalcularProbabilidadRelativaEvento(string idEvento)
    {
        if (string.IsNullOrWhiteSpace(idEvento)) return 0f;
        string clave = idEvento.Trim().ToLowerInvariant();

        float pesoTotal = RecopilarCandidatosElegibles();
        if (pesoTotal <= 0f) return 0f;

        for (int i = 0; i < candidatosTemp.Count; i++)
        {
            DefinicionEventoAtmosferico def = candidatosTemp[i];
            if (def != null && def.idEvento == clave)
            {
                return Mathf.Clamp01(pesosTemp[i] / pesoTotal);
            }
        }

        return 0f;
    }

    public float ObtenerTasaExitoTiradas()
    {
        if (totalTiradasRealizadas <= 0) return 0f;
        return Mathf.Clamp01((float) totalEventosDisparados / totalTiradasRealizadas);
    }

    public ResumenEstadoAtmosferico ObtenerResumenEstadoActual()
    {
        EventoAtmosfericoActivo dominante = ObtenerEventoActivoMasIntenso();

        return new ResumenEstadoAtmosferico
        {
            motorActivo = motorActivo,
            eventosActivos = eventosActivos.Count,
            sinergiasActivas = sinergiasActivasCount,
            eventosEnCooldown = cooldownsPorId.Count,
            tiempoProximaEvaluacion  = Mathf.Max(0f, tiempoHastaProximaEvaluacion),
            probabilidadOcurrenciaEfectiva = CalcularProbabilidadOcurrenciaEfectiva(),
            tasaExitoTiradas = ObtenerTasaExitoTiradas(),
            idEventoDominante = dominante != null && dominante.definicion != null ? dominante.definicion.idEvento : "ninguno",
            multCosecha = multiplicadorCosechaActual,
            multViento = multiplicadorVientoActual,
            multRiesgoDesastre = multiplicadorRiesgoDesastreActual,
            multPropagacionFuego = multiplicadorPropagacionFuegoActual,
            multVisibilidad = multiplicadorVisibilidadActual
        };
    }

    public string GenerarReporteTextoEstado()
    {
        ResumenEstadoAtmosferico r = ObtenerResumenEstadoActual();
        return $"[CicloAtmosfera] Activos: {r.eventosActivos}/{maxEventosSimultaneos} |"+
        $"Dominante: {r.idEventoDominante} | Sinergias: {r.sinergiasActivas} | " +
        $"ProbEfectiva: {r.probabilidadOcurrenciaEfectiva * 100f:F1}% | "+
        $"ProxTirada: {r.tiempoProximaEvaluacion:F1}s |" +
        $"Mults(C:{r.multCosecha:F2}, V:{r.multViento:F2}, D:{r.multRiesgoDesastre:F2}, F:{r.multPropagacionFuego:F2}, Vis:{r.multVisibilidad:F2})";
    }

    public void PausarMotorAtmosferico()
    {
        EstablecerMotorActivo(false);
    }

    public void ReanudarMotorAtmosferico()
    {
        EstablecerMotorActivo(true);
    }

    public void EstablecerMotorActivo(bool activo)
    {
        if (motorActivo == activo) return;
        motorActivo = activo;
        OnEstadoMotorCambiado?.Invoke(motorActivo);
    }

    public EventoAtmosfericoActivo ForzarEventoPorId(
        string idEvento,
        bool resolverIncompatibilidades = true,
        float duracionPersonalizada = -1f)
    {
        DefinicionEventoAtmosferico def = ObtenerDefinicionPorId(idEvento);
        if (def == null) return null;

        if (resolverIncompatibilidades)
        {
            for (int i = eventosActivos.Count - 1; i >= 0; i--)
            {
                EventoAtmosfericoActivo activo = eventosActivos[i];
                if (activo == null || activo.definicion == null) continue;

                bool esDuplicadoProhibido = !def.permiteDuplicados && activo.definicion.idEvento == def.idEvento;
                bool esIncompatible = SonEventosIncompatibles(def, activo.definicion);

                if (esDuplicadoProhibido || esIncompatible)
                {
                    FinalizarEventoEnIndice(i, MotivoCancelacionEvento.ReemplazadoPorExclusividad);
                }
            }
        }

        if (eventosActivos.Count >= maxEventosSimultaneos && eventosActivos.Count > 0)
        {
            FinalizarEventoEnIndice(0, MotivoCancelacionEvento.ReemplazadoPorExclusividad);
        }

        EventoAtmosfericoActivo creado = ActivarEventoDesdeDefinicion(def, def.pesoBase);
        if (creado != null && duracionPersonalizada > 0f)
        {
            creado.duracionTotal = Mathf.Max(2f, duracionPersonalizada);
        }

        return creado;
    }
    public void ReiniciarSesionAtmosferica (bool reconstruirCatalogoPorDefecto = false)
    {
        CancelarTodosLosEventos(MotivoCancelacionEvento.LimpiezaEscena);
        LimpiarTodosLosCooldowns();
        LimpiarModificadoresExternos();

        historialEventos.Clear();
        candidatosTemp.Clear();
        pesosTemp.Clear();

        siguienteInstanciaId = 1;
        totalTiradasRealizadas = 0;
        totalEventosDisparados = 0;
        totalEventosFinalizados = 0;
        totalEventosCancelados = 0;
        totalEventosEncadenados = 0;
        tiradasFallidasConsecutivas = 0;
        bonoPityActual = 0f;
        sinergiasActivasCount = 0;
        ultimoIdEventoDisparado = "";
        ultimaTirada = null;

        if (reconstruirCatalogoPorDefecto)
        {
            InicializarCatalogoPorDefecto();
            ValidarIntegridadCatalogo();
            ReconstruirIndiceCatalogo();
        }

        RestablecerMultiplicadoresInmediato();
        ProgramarProximaEvaluacion();

        OnSesionReiniciada?.Invoke();

    }

    //herramientas de depuracion en el isnspector de Unity
    [ContextMenu("Debug/Forzar tirada atmosfeercia")]
    private void DebugForzarTirada()
    {
        ResultadoEvaluacionTirada res = EvaluarTiradaAtmosferica(true);
        Debug.Log($"[ClicloAtmosfera] Tirada #{res.numeroTirada} | Disparado: {res.eventoDisparado} | " +
        $"Evento: {res.idEventoSeleccionado} | Candidatos: {res.candidatosEvaluados} | Motivo: {res.motivoFallo}");

    }

    [ContextMenu("Debug/Imprimir reporte del estado ")]
    private void DebugImprimirReporteEstado()
    {
        Debug.Log(GenerarReporteTextoEstado());
    }

    [ContextMenu("Debug/Cancelar todos los eventos")]
    private void DebugCancelarTodos()
    {
        CancelarTodosLosEventos(MotivoCancelacionEvento.CanceladoManualmente);
        Debug.Log("[CicloAtmosfera] Todos los eventos activos fueron cancelados.");
    }

    [ContextMenu("Debug/Reiniciar sesion completa")]
    private void DebugReiniciarSecion()
    {
        ReiniciarSesionAtmosferica(true);
        Debug.Log("ClicloAtmosfera] Sesion reiniciada y catalogo por defecto restaurado.");
    }

}