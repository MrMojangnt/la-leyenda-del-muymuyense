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
    LimpuezaEscena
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
public class ModificadorExxternoProbabilidad
{
    public string idOrigen;
    public CategoriaEventoAtmosferico categoriaObjetivo;
    public float multiplicadorPeso;
    public float duracionRestante;
    public bool esPermanente;

    public ModificadorExxternoProbabilidad(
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


public class CicloAtmosfera : MonoBehaviour
{
    public static CicloAtmosfera Instancia {get; private set;}

    // config gen del motor
    public bool motorActivo =  true;
    [Min(2f)] public float intervaloEvaluacionMin = 18f;
    [Min(4f)] public float intervaloEvaluacionMax = 42f;
    [Range(0f, 1f)] public float probabilidadBaseOcurrencia = 0.65f;
    [Min(1)] public int maxEventosSimultaneos = 3;

    // catalogo de def
    public List<DefinicionEventoAtmosferico> catalogoEvento = new List<DefinicionEventoAtmosferico>();

    //estado gen, solo lect

    public float tiempoHastaProximaEvaluacion = 0f;
    public int eventosActivosCount = 0;
    public int totalTiradasRealizadas = 0;
    public int totalEventosDisparados = 0;

    protected List<EventoAtmosfericoActivo> eventosActivos = new List<EventoAtmosfericoActivo>();
    protected int siguienteInstaciaId = 1;

    private void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }
        Instancia = this;
    }
    private void OnDestroy()
    {
        if (Instancia == this)
        {
            Instancia = null;
        }
    }
}
