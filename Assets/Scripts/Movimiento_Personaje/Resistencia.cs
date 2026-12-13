using UnityEngine;
using System.Collections.Generic;
using System;
using UnityEngine.Rendering;
using UnityEditor.Localization.Plugins.XLIFF.V20;
using UnityEditor.DeviceSimulation;

public enum EstadoMovimiento
{
    Quieto,
    Caminando,
    Agachado,
    Corriendo,
    Saltando
}

public class Resistencia : MonoBehaviour
{
    class Modificador
    {
        public string id;
        public float gasto = 1f;
        public float regen = 1f;
        public float restante;
        public float permanente;
    }
    [Header("Capacidad")]
    [SerializeField, Min(1f)] float maxima = 100f;
    [SerializeField] bool empezarLleno = true;

    [Header("Gasto")]
    [SerializeField] float gastoCorrerPorSegundo = 18f;
    [SerializeField] float costoSalto = 12f;
    [SerializeField] float minimoParaEmpezarACorrer = 6f;

    [Header("Recuperacion")]
    [SerializeField] float regeneracionPorSegundo = 20f;
    [SerializeField] float retrasoRegeneracion = 1f;

    [SerializeField] float factorRegenQuieto = 1.4f;
    [SerializeField] float factorRegenCaminando = 1f;
    [SerializeField] float factorRegenAgachado = 1.8f;

    [Header("Agotamiento")]
    [SerializeField, Range(0.05f, 1f)] float umbralRecuperacion = 0.3f;
    [SerializeField, Range(0.2f, 1f)] float velocidadAgotado = 0.75f;
    [SerializeField, Range(0.2f, 1f)] float factorRegenAgotado = 0.8f;
    [SerializeField] float retrasoExtraAgotado = 1f;
    [SerializeField] bool bloquearSaltoAgotado = true;

    [Header("Sonido (opcional)")]
    [SerializeField] AudioClip sonidoAgotado;
    [SerializeField] AudioClip sonidoRecuperado;
    [SerializeField, Range (0f ,1f)] float volumenSonido = 0.6f;

    [Header("Estado (solo para mirar)")]
    [SerializeField] float actual;
    [SerializeField] bool agotado;
    [SerializeField] EstadoMovimiento estadoActual;
    [SerializeField] float multiplicadorGasto = 1f;
    [SerializeField] float multiplicadorRegen = 1f;

    public float Actual => actual;
    public float Maxima => maxima;
    public float Porcentaje => maxima > 0f ? actual / maxima : 0f;
    public bool Agotado => agotado;
    public bool PuedeCorrer => !Agotado && actual > minimoParaEmpezarACorrer;
    public bool PuedeSeguirCorriendo => !agotado && actual > 0f;
    public float MultiplicadorVelocidad => agotado ? velocidadAgotado : 1f;
    public float UmbralRecuperacion => umbralRecuperacion;
    public EstadoMovimiento Estado => estadoActual;

    public event Action<float, float> OnCambio;
    public event Action OnAgotado;
    public event Action OnRecuperado;
    public event Action OnIntentoRechazado;

    readonly List<Modificador> modificadores = new List<Modificador>();
    float tiempoSinRegen;
    float proximoAvisoRechazo;
    AudioSource fuenteAudio;

    void Awake()
    {
        maxima = Mathf.Max(1f, maxima);
        if (empezarLleno) actual = maxima;
        actual = Mathf.Clamp(actual, 0f, maxima);
    }

    void Start()
    {
        Notificar();
    }
    void OnValide()
    {
        maxima = Mathf.Max(1f, maxima);
        actual = Mathf.Clamp(actual, 0f, maxima);
        if (gastoCorrerPorSegundo < 0f) gastoCorrerPorSegundo = 0f;
        if (costoSalto < 0f) costoSalto = 0f;
        if (regeneracionPorSegundo < 0f) regeneracionPorSegundo = 0f;
    }
    public void Actualizar(EstadoMovimiento estado, float dt)
    {
        estadoActual = estado;
        ActualizarModificadores(dt);

        if (tiempoSinRegen > 0f) tiempoSinRegen -= dt;  
        
        float previo = actual;

        if (estado == EstadoMovimiento.Corriendo)
        {
            actual -= gastoCorrerPorSegundo * multiplicadorGasto * dt;
            tiempoSinRegen = Mathf.Max(tiempoSinRegen, retrasoRegeneracion);
        }
        else if (tiempoSinRegen <= 0f)
        {
            float regen = regeneracionPorSegundo * FactorRegen(estado) * multiplicadorRegen;
            if (agotado) regen *= factorRegenAgotado;
            actual += regen * dt;
        }
        actual = Mathf.Clamp(actual, 0f, maxima);
        ComprobarAgotamiento();

        if (Mathf.Approximately(previo, actual)) Notificar();
    }

    float FactorRegen(EstadoMovimiento estado)
    {
        switch (estado)
        {
            case EstadoMovimiento.Quieto: return factorRegenQuieto;
            case EstadoMovimiento.
        }
    }

}