using System;
using UnityEngine;
using System.Collections.Generic;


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



    //eventos del sistema
    public event Action<DatosSismo> OnSismoPrecursor;
    public event Action<DatosSismo> OnSismoIniciado;
    public event Action<DatosSismo> OnSismoFinalizado;
    public event Action<EstadoSismo> OnCambioEstadoSismo;

    public event Action<OndaSismica> onOndaSismicaEmitida;

    public event Action<Vector2, float> OnVibracionCamara; // offset, intensidad
    public event Action<DatosSismo, float> OnPulsoPrecursor; // sismo progresoi 0 a uno

    public event Action<Collider2D, float, TipoSismo> OnEstructuraDanadaPorSismo;
    event Action<Collider2D, float, Vector2> OnEntidadAturdidaPorSismo; // entidad duracion y sismo

    protected int siguienteIdSismo = 1;

    protected List<OndaSismica>  ondasActivas = new List<OndaSismica>();
    protected float temporizadorEmisionOnda = 0f;

    protected float semillaRuidox = 13.7f;
    protected float semillaRuidoY = 47.3f;
    protected float tiempoRuido = 0f;
    protected float temporizadorAlertaPrecursora = 0f;

    protected float temporizadorImpactoSismico = 0f;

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

        ActualizarOndasSismicas(dt);

        if (estadoActual == EstadoSismo.Inactivo)
        {
            ActualizarTemporizadorAutomatico(dt);
            return;
        }

        ActualizarCicloSismo(dt);
        ActualizarVibracionCamara(dt);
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

        temporizadorEmisionOnda = 0f;
        temporizadorAlertaPrecursora = 0f;
        temporizadorImpactoSismico = 0f;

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

        Collider2D[] estructuras = Physics2D.OverlapCircleAll(
            sismoActual.epicentro,
            sismoActual.radioMaximo,
            capaEstructuras
        );
        float multiTipo = sismoActual.tipoSismo == TipoSismo.Infernal ? multiplicadorDanoInfernal : 1f;

        foreach (Collider2D col in estructuras)
        {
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

        Collider2D[] entidades = Physics2D.OverlapCircleAll(
            sismoActual.epicentro,
            sismoActual.radioMaximo,
            capaEntidades
        );

        foreach (Collider2D col in entidades)
        {
            if (col == null) continue;

            Vector2 posEntidad = col.transform.position;
            float intensidadLocal = ObtenerIntensidadEnPosicion(posEntidad);

            if (intensidadLocal > umbralIntensidadAturdimiento) continue;

            float duracion = duracionAturdimientoBase * Mathf.Lerp(0.6f, 1.8f, intensidadLocal);
            Vector2 dirDesdeEpicentro = (posEntidad - sismoActual.epicentro).normalized;
            if (dirDesdeEpicentro.sqrMagnitude < 0.01f)
            {
                dirDesdeEpicentro = UnityEngine.Random.insideUnitCircle.normalized;
            }

            Vector2 vectorEmpuje = dirDesdeEpicentro * (fuerzaEmpujeDesbalanceo * intensidadLocal);

            entidadesaturdidasTotal++;
            OnEntidadAturdidaPorSismo?.Invoke(col, duracion, vectorEmpuje);
        }
    }
}




