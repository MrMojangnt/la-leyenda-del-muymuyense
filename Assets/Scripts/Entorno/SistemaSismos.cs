using System;
using UnityEngine;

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


    //el estado actual (solo lectura)
    public EstadoSismo estadoActual = EstadoSismo.Inactivo;
    public DatosSismo sismoActual = null;
    public float intensidadActualNormalizada = 0f; // cero a uno
    public float tiempoHastaProximoSismo = 0f;
    public int totalSismosOcurridos = 0;

    //eventos del sistema
    public event Action<DatosSismo> OnSismoPrecursor;
    public event Action<DatosSismo> OnSismoIniciado;
    public event Action<DatosSismo> OnSismoFinalizado;
    public event Action<EstadoSismo> OnCambioEstadoSismo;

    protected int siguienteIdSismo = 1;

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
        ProgramarProximoSismo();
    }

    private void OnDestroy()
    {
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
        if (estadoActual == EstadoSismo.Inactivo)
        {
            ActualizarTemporizadorAutomatico(dt);
            return;
        }

        ActualizarCicloSismo(dt);
    }

    protected void ProgramarProximoSismo()
    {

        float min = Mathf.Max(intervaloMinEntreSismos, intervaloMaxEntreSismos);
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

        totalSismosOcurridos++;
        CambiarEstado(EstadoSismo.Precursor);
        OnSismoPrecursor?.Invoke(sismoActual);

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

            if (sismoActual.tiempoTranscurrido >= sismoActual.duracionPico)
            {
                FinalizarSismoActual();
            }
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
    
}



