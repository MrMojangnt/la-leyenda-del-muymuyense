using UnityEngine;
using System.Collections.Generic;
using System;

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
    public static Resistencia Instancia {get; private set; }
    class Modificador
    {
        public string id;
        public float gasto = 1f;
        public float regen = 1f;
        public float restante;
        public bool permanente;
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
        Instancia = this;
        maxima = Mathf.Max(1f, maxima);
        if (empezarLleno) actual = maxima;
        actual = Mathf.Clamp(actual, 0f, maxima);
    }

    void Start()
    {
        Notificar();
    }
    void Oestroy()
    {
        if (Instancia == this) Instancia = null;
    }
    void OnValidate()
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

        if (!Mathf.Approximately(previo, actual)) Notificar();
    }

    float FactorRegen(EstadoMovimiento estado)
    {
        switch (estado)
        {
            case EstadoMovimiento.Quieto: return factorRegenQuieto;
            case EstadoMovimiento.Caminando: return factorRegenCaminando;
            case EstadoMovimiento.Agachado: return factorRegenAgachado;
            default: return 0f;
        }
    }
    public void Gastar (float cantidad)
    {
        if (cantidad <= 0f) return;

        actual = Mathf.Clamp(actual - cantidad * multiplicadorGasto, 0f, maxima);
        tiempoSinRegen = Mathf.Max(tiempoSinRegen, retrasoRegeneracion);
        ComprobarAgotamiento();
        Notificar();
    }
    public bool IntentarGastar(float cantidad)
    {
        float costo = cantidad * multiplicadorGasto;
        if (agotado || actual < costo)
        {
            NotificarIntentoRechazado();
            return false;
        }
        Gastar(cantidad);
        return true;
    }

    public bool IntentarSaltar()
    {
        if (bloquearSaltoAgotado && agotado)
        {
            NotificarIntentoRechazado();
            return false;
        }
        return IntentarGastar(costoSalto);
    }
    public void Restaurar(float cantidad)
    {
        if (cantidad <= 0f) return;
        actual = Mathf.Clamp(actual + cantidad, 0f, maxima);
        ComprobarAgotamiento();
        Notificar();
    }
    [ContextMenu("Llenar resistencia")]
    public void RestaurarTotal()
    {
        actual = maxima;
        ComprobarAgotamiento();
        Notificar();
    }
    [ContextMenu("Vaciar resistencia (prueba)")]
    public void Vaciar()
    {
        actual = 0f;
        tiempoSinRegen = retrasoRegeneracion;
        ComprobarAgotamiento();
        Notificar();
    } 
    public void SetMaximo(float nuevaMaxima, bool conservarProporcion = true)
    {
        float proporcion = Porcentaje;
        maxima = Mathf.Max(1f, nuevaMaxima);
        actual = conservarProporcion ? proporcion * maxima : Mathf.Min(actual, maxima);
        ComprobarAgotamiento();
        Notificar();
    }
    public void BloquearRegeneracion(float segundos)
    {
        tiempoSinRegen = Mathf.Max(tiempoSinRegen, segundos);
    }

    void ComprobarAgotamiento()
    {
        if (!agotado && actual <= 0.01f)
        {
            agotado = true;
            tiempoSinRegen = Mathf.Max(tiempoSinRegen, retrasoExtraAgotado);
            Sonar(sonidoAgotado);
            OnAgotado?.Invoke();
        }
        else if (agotado && actual >= maxima * umbralRecuperacion)
        {
            agotado = false;
            Sonar(sonidoRecuperado);
            OnRecuperado?.Invoke();
        }
    }
    public void NotificarIntentoRechazado()
    {
        if (Time.unscaledTime < proximoAvisoRechazo) return;
        proximoAvisoRechazo = Time.unscaledTime + 0.4f;
        OnIntentoRechazado?.Invoke();
    }

    public void AplicarModificador(string id, float multGasto, float multRegen, float duracion = 0f)
    {
        if (string.IsNullOrWhiteSpace(id)) return;
        string clave = id.Trim().ToLowerInvariant();

        for (int i = 0; i < modificadores.Count; i++)
        {
            if (modificadores[i].id == clave)
            {
                modificadores[i].gasto = Mathf.Max(0f, multGasto);
                modificadores[i].regen = Mathf.Max(0f, multRegen);
                modificadores[i].restante = Mathf.Max(0f, duracion);
                modificadores[i].permanente = duracion <= 0f;
                RecalcularMultiplicadores();
                return;
            }
        } 
        modificadores.Add(new Modificador
        {
          id = clave,
          gasto = Mathf.Max(0f, multGasto),
          regen = Mathf.Max(0f, multRegen),
          restante = Mathf.Max(0f, duracion),
          permanente = duracion <= 0f
        });
        RecalcularMultiplicadores();
    }
    public bool QuitarModificador(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) return false;
        string clave = id.Trim().ToLowerInvariant();

        for (int i = modificadores.Count - 1; i >= 0; i--)
        {
            if (modificadores[i].id == clave)
            {
                modificadores.RemoveAt(i);
                RecalcularMultiplicadores();
                return true;
            }
        }
        return false;
    }
    public void LimpiarModificadores()
    {
        modificadores.Clear();
        RecalcularMultiplicadores();
    }
    void ActualizarModificadores(float dt)
    {
        if (modificadores.Count == 0) return;

        bool cambio = false;
        for (int i = modificadores.Count - 1; i >= 0; i--)
        {
            Modificador m = modificadores[i];
            if (m.permanente) continue;

            m.restante -= dt;
            if (m.restante <= 0f)
            {
                modificadores.RemoveAt(i);
                cambio = true;
            }
        }
        if (cambio) RecalcularMultiplicadores();
    }
    void RecalcularMultiplicadores()
    {
        float g = 1f;
        float r = 1f;
        for (int i = 0; i < modificadores.Count; i++)
        {
            g *= modificadores[i].gasto;
            r *= modificadores[i].regen;
        }
        multiplicadorGasto = Mathf.Clamp(g, 0f, 10f);
        multiplicadorRegen = Mathf.Clamp(r, 0f, 10f);
    }

    void Notificar()
    {
        OnCambio?.Invoke(actual, maxima);
    }
    void Sonar(AudioClip clip)
    {
        if (clip == null) return;

        if (fuenteAudio == null)
        {
            fuenteAudio = gameObject.AddComponent<AudioSource>();
            fuenteAudio.playOnAwake = false;
            fuenteAudio.spatialBlend = 0f;
        }
        fuenteAudio.PlayOneShot(clip, volumenSonido);
    }
}