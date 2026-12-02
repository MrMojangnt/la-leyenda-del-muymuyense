using System;
using System.Collections.Generic;
using UnityEngine;

public enum EstadoFuego
{
    Iniciando,
    Activo,
    Intenso,
    Extinguiendose
}

public enum TipoFuego
{
    Normal,
    Infernal
}

public enum TipoCombustible
{
    Pasto,
    Madera,
    Aceite,
    Azufre
}

[Serializable]
public class NodoFuego
{
    public int id;
    public Vector2 posicion; 
    public float intensidad; // 0 a 1
    public float combustibleActual; // segunds aproximandos de vida restante
    public float combustibleMaximo;
    public float tiempoVivo;
    public float temporizadorPropagacion;
    public float temporizadorDano;
    public EstadoFuego estado;
    public GameObject objetoVisual;

    public TipoFuego tipoFuego;
    public TipoCombustible tipoCombustible;
    public float resistenciaLluvia;
    public float mutltiplicadorConsumo;
    public float temportizadorCorrupcion;

    public NodoFuego(
        int id,
        Vector2 posicion,
        float combustibleInicial,
        float intensidadInicial,
        TipoFuego tipoFuego = TipoFuego.Normal,
        TipoCombustible tipoCombustible = TipoCombustible.Pasto)
    
    {
        
        this.id = id;
        this.posicion = posicion;
        this.combustibleMaximo = Mathf.Max(1f, combustibleInicial);
        this.combustibleActual = this.combustibleMaximo;
        this.intensidad = Mathf.Clamp01(intensidadInicial);
        this.tiempoVivo = 0f;
        this.temporizadorPropagacion = 0f;
        this.temporizadorDano = 0f;
        this.estado = EstadoFuego.Iniciando;
        this.objetoVisual = null;

        this.tipoFuego = tipoFuego;
        this.tipoCombustible = tipoCombustible;
        this.resistenciaLluvia = 0f;
        this.mutltiplicadorConsumo = 1f;
        this.temportizadorCorrupcion = 0f;
    }

}

public class SistemaFuego : MonoBehaviour
{   
    public static SistemaFuego Instancia {get; private set; }

    //referencias de sistemas

    public SistemaTormentaElectrica sistemaTormenta;

    //prefabsvisuales, ests son  opcionales
    public GameObject prefabLlama;
    public GameObject prefabSueloQuemado;

    public GameObject prefabLlamaInfernal;

    //limites y rejila espacial
    [Min(5)] public int maxNodosActivos = 80;
    [Min(0.5f)] public float tamanoCelda = 1.5f;
    [Min(0.5f)] public float distanciaMinimaEntreFuegos = 1.2f;

    // cicol de vida y combustib
    [Min(2f)] public float combustibleBaseMin = 12f;
    [Min(4f)] public float combustibleBaseMax = 24f;
    [Min(0.1f)] public float tasaConsumoBase = 1f;
    [Min(0.1f)] public float velocidadCrecimiento = 0.45f;
    [Min(0.1f)] public float multiplicadorConsumoLluvia = 3.5f; 

    //humedad del terreno para cuando sea tormenta seca o humeda
    [Range(0f, 1f)] public float humedadTerreno = 0.1f;
    [Min(0.01f)] public float tasaHumectacionLluvia = 0.25f;
    [Min(0.005f)] public float tasaSecadoViento = 0.015f;
    [Range(0.5f, 1f)] public float umbralHumedadBloqueo = 0.85f;
    [Min(0.005f)] public float tasaSecadoSol = 0.04f;

     //fuego infernal, este es eterno  
    [Min(1f)] public float radioCorrupcionInfernal = 3.5f;
    [Min(0.5f)] public float intervaloCorrupcion = 2.5f;
    [Range(0f,1f)] public float probabilidadCorrupcion = 0.35f;
     
     

    //estado actual para lectura unicamente
    public int nodosActivosCount = 0;
    public int totalFuegosIniciados = 0;
    public int totalFuegosExtinguidos = 0;
    public float intensidadGlobalPromedio = 0f;

    public int fuegosInfernalesActivos = 0;
    public int fuegosCorrompidosTotal = 0;
    public bool esTormentaSeca = false;

    //eventos para conectar como el audio, vfx, estructs y ui
    public event Action<NodoFuego> OnFuegoIniciado;
    public event Action<NodoFuego> OnFuegoExtinguido;
    public event Action<int> OnCambioCantidadFuegos;

    public event Action<NodoFuego> OnfuegoCorrompido;
    public event Action<float> OnCambioHumedadTerreno;

    protected List<NodoFuego> nodosActivos = new List<NodoFuego>();
    protected HashSet<Vector2Int> celdasOcupadas = new HashSet<Vector2Int>();
    protected int siguienteIdNodo = 1;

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
        if (sistemaTormenta != null)
        {
            sistemaTormenta.OnImpactoRayo += ManejarImpactoRayo;
        }
    }

    private void Oestroy()
    {
        if (sistemaTormenta != null)
        {
            sistemaTormenta.OnImpactoRayo -= ManejarImpactoRayo;
        }
        if (Instancia == this)
        {
            Instancia = null;
        }
    }

    // Update is called once per frame
    private void Update()
    {
        if (DirectorClima.Instancia != null && DirectorClima.Instancia.climaPausado) return;

        ActualizarHumedadTerreno(Time.deltaTime);

        if (nodosActivos.Count == 0)
        {
            intensidadGlobalPromedio = 0f;
            fuegosInfernalesActivos = 0;
            return;
        }

        ActualizarNodosDeFuego(Time.deltaTime);
    }
    private void ManejarImpactoRayo(Vector2 posicion, float radio, bool generoFuego)
    {
        if (!generoFuego) return;
        
        float intensidadRayo = esTormentaSeca ? 0.95f : 0.65f;
        IntentarIniciarFuego(posicion, intensidadRayo, -1f, TipoFuego.Normal, TipoCombustible.Pasto);

    }

    public bool IntentarIniciarFuego(
        Vector2 posicion,
        float intensidadInicial = 0.5f,
        float combustiblePersonalizado = -1f,
        TipoFuego tipoFuego = TipoFuego.Normal,
        TipoCombustible tipoCombustible = TipoCombustible.Pasto)
    {
        if (nodosActivos.Count >= maxNodosActivos) return false;

        Vector2Int celda = ObtenerCoordenadaCelda(posicion);
        if (celdasOcupadas.Contains(celda)) return false;

        if (ExisteFuegoMuyCerca(posicion)) return false;

        //El fuego infernal ignoral lluvia y humedad del terreno
        if (tipoFuego == TipoFuego.Normal)
        {
            float lluvia = DirectorClima.Instancia != null ? DirectorClima.Instancia.intensidadLluviaActual : 0f;
            float resistencia = ObtenerResistenciaLluviaCombustible(tipoCombustible);
            float bloqueoEfectivo = Mathf.Max(lluvia, humedadTerreno) * (1f - resistencia);

            if (bloqueoEfectivo > umbralHumedadBloqueo && UnityEngine.Random.value < 0.75f)
                return false;
        }

        float combustibleBase = combustiblePersonalizado > 0f ? combustiblePersonalizado : UnityEngine.Random.Range(combustibleBaseMin, combustibleBaseMax);

        float combustibleFinal = combustibleBase * ObtenerMultiplicadorDuracionCombustible(tipoCombustible);

        NodoFuego nuevoNodo = new NodoFuego(
            siguienteIdNodo++,
            posicion, 
            combustibleFinal,
            tipoFuego == TipoFuego.Infernal ? Mathf.Max(0.8f, intensidadInicial) : intensidadInicial,
            tipoFuego,
            tipoCombustible);
        
        nuevoNodo.resistenciaLluvia = ObtenerResistenciaLluviaCombustible(tipoCombustible);
        nuevoNodo.mutltiplicadorConsumo = ObtenerMultiplicadorConsumoCombustible(tipoCombustible);

        GameObject prefabUsar = (tipoFuego == TipoFuego.Infernal && prefabLlamaInfernal != null) ? prefabLlamaInfernal : prefabLlama;

        if (prefabUsar != null)
        {
            nuevoNodo.objetoVisual = Instantiate(prefabUsar, posicion, Quaternion.identity, transform);
            ActualizarEscalaVisual(nuevoNodo);
        }

        nodosActivos.Add(nuevoNodo);
        celdasOcupadas.Add(celda);
        nodosActivosCount = nodosActivos.Count;
        totalFuegosIniciados++;
        if (tipoFuego == TipoFuego.Infernal) fuegosInfernalesActivos++;

        OnFuegoIniciado?.Invoke(nuevoNodo);
        OnCambioCantidadFuegos?.Invoke(nodosActivosCount);

        return true;
        
    }
    

    protected virtual void ActualizarNodosDeFuego(float dt)
    {
        float lluviaActual = DirectorClima.Instancia != null ? DirectorClima.Instancia.intensidadLluviaActual : 0f;
        float vientoActual = DirectorClima.Instancia != null ? DirectorClima.Instancia.fuerzaVientoactual : 0f;

        float sumaIntensidad = 0f;
        int infernalesContados = 0;

        for (int i = nodosActivos.Count - 1; i >= 0; i--)
        {
            NodoFuego nodo = nodosActivos[i];
            nodo.tiempoVivo += dt;

            if (nodo.tipoFuego == TipoFuego.Infernal)
            {
                // el fuego infernal nunca se puede apagar por nada
                infernalesContados++;
                nodo.intensidad = Mathf.MoveTowards(nodo.intensidad, 1f, velocidadCrecimiento * dt);
                nodo.estado = EstadoFuego.Intenso;
                EvaluarCorrupcionInfernal(nodo, dt);
            }
            else
            {
                float efectoLluvia = lluviaActual * multiplicadorConsumoLluvia * (1f - nodo.resistenciaLluvia);
                float efectoHumedad = humedadTerreno * 0.6f * (1f - nodo.resistenciaLluvia);
                float consumoEfectivo = (tasaConsumoBase * nodo.mutltiplicadorConsumo) + efectoLluvia + efectoHumedad + (vientoActual * 0.03f);

                nodo.combustibleActual -= consumoEfectivo * dt;
                ActualizarIntensidadYEstado(nodo, lluviaActual, vientoActual, dt); 
            }

            ActualizarEscalaVisual(nodo);
            sumaIntensidad += nodo.intensidad;

            if (nodo.tipoFuego == TipoFuego.Normal && (nodo.combustibleActual <= 0f || nodo.intensidad <= 0.02f))
            {
                ExtinguirNodoPorIndice(i);
            }
        }

        nodosActivosCount = nodosActivos.Count;
        fuegosInfernalesActivos = infernalesContados;
        intensidadGlobalPromedio = nodosActivosCount > 0 ? sumaIntensidad / nodosActivosCount : 0f;
    }

    private void ActualizarIntensidadYEstado(NodoFuego nodo, float lluvia, float viento, float dt)
    {
        float proporcionCompustible = Mathf.Clamp01(nodo.combustibleActual / nodo.combustibleMaximo);
        float lluviaEfectiva = lluvia  * (1f - nodo.resistenciaLluvia);

        if (proporcionCompustible < 0.25f || lluviaEfectiva > 0.6f)
        {
            float reduccion = (0.35f + lluviaEfectiva * 0.8f) * dt;
            nodo.intensidad = Mathf.Max(0f, nodo.intensidad - reduccion);
            nodo.estado = EstadoFuego.Extinguiendose;
        }

        else
        {
            float bonusSequedad = (1f - humedadTerreno) * 0.15f;
            float objetivoIntensidad = Mathf.Clamp01(0.70f + bonusSequedad + (viento +  0.02f));
            nodo.intensidad = Mathf.MoveTowards(nodo.intensidad, objetivoIntensidad, velocidadCrecimiento * dt);

            if (nodo.intensidad < 0.4f) nodo.estado = EstadoFuego.Iniciando;
            else if (nodo.intensidad < 0.8f) nodo.estado = EstadoFuego.Activo;
            else nodo.estado = EstadoFuego.Intenso;
        }
    }

    protected void ExtinguirNodoPorIndice(int indice)
    {
        NodoFuego nodo = nodosActivos[indice];
        Vector2Int celda = ObtenerCoordenadaCelda(nodo.posicion);
        celdasOcupadas.Remove(celda);

        if  (nodo.objetoVisual != null)
        {
            Destroy(nodo.objetoVisual);
        }

        if ( prefabSueloQuemado != null && nodo.tiempoVivo > 2d)
        {
            Instantiate(prefabSueloQuemado, nodo.posicion, Quaternion.identity);
        }

        nodosActivos.RemoveAt(indice);
        totalFuegosExtinguidos++; 
        nodosActivosCount = nodosActivos.Count;

        OnFuegoExtinguido?.Invoke(nodo);
        OnCambioCantidadFuegos?.Invoke(nodosActivosCount);

    }

    protected void ActualizarEscalaVisual(NodoFuego nodo)
    {
        if (nodo.objetoVisual == null) return;
        float escala = Mathf.Lerp(0.35f, 1.35f, nodo.intensidad);
        nodo.objetoVisual.transform.localScale = Vector3.one * escala;
    }

    protected Vector2Int ObtenerCoordenadaCelda(Vector2 posicion)
    {
        int x = Mathf.RoundToInt(posicion.x / tamanoCelda);
        int y = Mathf.RoundToInt(posicion.y / tamanoCelda);
        return new Vector2Int(x, y);
    }

    protected bool ExisteFuegoMuyCerca(Vector2 posicion)
    {
        foreach (NodoFuego nodo in nodosActivos)
        {
            if (Vector2.Distance(nodo.posicion, posicion) < distanciaMinimaEntreFuegos)
                return true;
        }
        return false;
    }

    public bool HayFuegoEnposicion(Vector2 posicion, float radioBusqueda)
    {
        foreach (NodoFuego nodo in nodosActivos)
        {
            if (Vector2.Distance(nodo.posicion, posicion) <= radioBusqueda)
                return true;

        }
        return true;
    }

    private void OnDrawGizmosSelected()
    {
        if (nodosActivos == null) return;

        foreach (NodoFuego nodo in nodosActivos)
        {
            //amarillo al iniciar, naranja activo, rojo intenso, gris al apagarse
            if (nodo.estado == EstadoFuego.Iniciando) Gizmos.color = Color.yellow;
            else if (nodo.estado == EstadoFuego.Activo) Gizmos.color = new Color(1f, 0.5f, 0f, 0.8f);
            else if (nodo.estado == EstadoFuego.Intenso) Gizmos.color = Color.red;
            else Gizmos.color = Color.gray;

            Gizmos.DrawWireSphere(nodo.posicion, tamanoCelda * 0.5f * Mathf.Max(0.3f, nodo.intensidad));
        }
    }

    private void ActualizarHumedadTerreno(float dt)
    {
        float lluvia = DirectorClima.Instancia != null ? DirectorClima.Instancia.intensidadLluviaActual : 0f;
        float viento = DirectorClima.Instancia != null ? DirectorClima.Instancia.fuerzaVientoactual :  0f;
        float humedadAnterior = humedadTerreno;

        if (lluvia > 0.05f)
        {
            humedadTerreno = Mathf.Clamp01(humedadTerreno + (lluvia * tasaHumectacionLluvia * dt));
        }
        else
        {
            float tasaSecado = tasaSecadoSol + (viento * tasaSecadoViento);
            humedadTerreno = Mathf.Clamp01(humedadTerreno - (tasaSecado * dt));
        }

        //detectar tormenta seca, hay rayos activos pero casi nada lluvia ni humedad
        bool tormentaActiva = sistemaTormenta != null && sistemaTormenta.tormentaActiva;
        esTormentaSeca = tormentaActiva && lluvia < 0.15f && humedadTerreno < 0.3;

        if (Mathf.Abs(humedadTerreno - humedadAnterior) > 0.001f)
        {
            OnCambioHumedadTerreno?.Invoke(humedadTerreno);
        }
    }

    private void EvaluarCorrupcionInfernal(NodoFuego nodoInfernal, float dt)
    {
        nodoInfernal.temportizadorCorrupcion += dt;
        if (nodoInfernal.temportizadorCorrupcion < intervaloCorrupcion) return;

        nodoInfernal.temportizadorCorrupcion = 0f;

        foreach (NodoFuego otro in nodosActivos)
        {
            if (otro == nodoInfernal || otro.tipoFuego == TipoFuego.Infernal) continue;

            if (Vector2.Distance(nodoInfernal.posicion, otro.posicion) <= radioCorrupcionInfernal)
            {
                if (UnityEngine.Random.value <= probabilidadCorrupcion)
                {
                    CorromperNodoAFuegoInfernal(otro);
                    break; // corrompe maximo uno por ciclo
                }
            }
        }
    }

    public void CorromperNodoAFuegoInfernal(NodoFuego nodo)
    {
        if (nodo == null || nodo.tipoFuego == TipoFuego.Infernal) return;

        nodo.tipoFuego = TipoFuego.Infernal;
        nodo.intensidad = 1f;
        nodo.estado = EstadoFuego.Intenso;
        fuegosCorrompidosTotal++;

        if (prefabLlamaInfernal != null)
        {
            if (nodo.objetoVisual != null) Destroy(nodo.objetoVisual);
            nodo.objetoVisual = Instantiate(prefabLlamaInfernal, nodo.posicion, Quaternion.identity, transform);
            ActualizarEscalaVisual(nodo);
        }
        OnfuegoCorrompido?.Invoke(nodo);
    }

    public bool IniciarFuegoInfernal(Vector2 posicion)
    {
        return IntentarIniciarFuego(posicion, 1f, 999f, TipoFuego.Infernal, TipoCombustible.Azufre);
    }

    protected float ObtenerMultiplicadorDuracionCombustible(TipoCombustible tipo)
    {
        switch (tipo)
        {
            case TipoCombustible.Pasto: return 0.7f;
            case TipoCombustible.Madera: return 1.5f;
            case TipoCombustible.Azufre: return 2.2f;
            default: return 1f;
        }
    }

    protected float ObtenerMultiplicadorConsumoCombustible(TipoCombustible tipo)
    {
        switch (tipo)
        {
            case TipoCombustible.Pasto: return 1.4f;
            case TipoCombustible.Madera: return 0.75f;
            case TipoCombustible.Azufre: return 0.70f;
            default: return 1f;
        }
    }

    protected float ObtenerResistenciaLluviaCombustible(TipoCombustible tipo)
    {
        switch (tipo)
        {
            case TipoCombustible.Pasto: return 0.05f;
            case TipoCombustible.Madera: return 0.25f;
            case TipoCombustible.Azufre: return 0.70f;
            default: return 0f;
        }
    }
    

}
