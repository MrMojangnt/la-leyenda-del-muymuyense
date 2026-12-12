using UnityEngine;
using System.Collections.Generic;
using System;
using Unity.VisualScripting;
using Unity.Hierarchy.Editor;
using System.Diagnostics.Contracts;


public enum SeveridadInundacion
{
    Seco,
    Humedo,
    Encharcamiento,
    InundacionModerada,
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
    public BoxCollider volumenZona;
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
     public float umbralHumedo = 0.05f;
     public float umbralEncharcamiento = 0.18f;
     public float umbralInundacionModerada = 0.42f;
     public float umbralInundacionSevera = 0.7f;
     public float umbralDesbordeCritico = 0.9f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
