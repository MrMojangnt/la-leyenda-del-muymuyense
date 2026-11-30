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

    public NodoFuego(int id, Vector2 posicion, float combustibleInicial, float intensidadInicial)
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

    //estado actual para lectura unicamente
    public int nodosActivosCount = 0;
    public int totalFuegosIniciados = 0;
    public int totalFuegosExtinguidos = 0;
    public float intensidadGlobalPromedio = 0f;

    //eventos para conectar como el audio, vfx, estructs y ui
    public event Action<NodoFuego> OnFuegoIniciado;
    public event Action<NodoFuego> OnFuegoExtinguido;
    public event Action<int> OnCambioCantidadFuegos;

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
        if (nodosActivos.Count == 0)
        {
            intensidadGlobalPromedio = 0f;
            return;
        }

        if (DirectorClima.Instancia != null && DirectorClima.Instancia.climaPausado) return;

        ActualizarNodosDeFuego(Time.deltaTime);
    }
    private void ManejarImpactoRayo(Vector2 Posicion, float radio, bool generoFuego)
    {
        if (!generoFuego) return;
        IntentarIniciarFuego(Posicion, 0.75f);

    }

    public bool IntentarIniciarFuego(Vector2 posicion, float intensidadInicial = 0.5f, float combustiblePersonalizado = -1f)
    {
        if (nodosActivos.Count >= maxNodosActivos) return false;

        Vector2Int celda = ObtenerCoordenadaCelda(posicion);
        if (celdasOcupadas.Contains(celda)) return false;

        if (ExisteFuegoMuyCerca(posicion)) return false;

        // si la lluvia es muyy fuerte costara q se encienda o mantenga encendido
        float lluvia = DirectorClima.Instancia != null ? DirectorClima.Instancia.intensidadLluviaActual : 0f;
        if (lluvia > 0.85f && UnityEngine.Random.value < 0.7f) return false;

        float combustible = combustiblePersonalizado > 0f ? combustiblePersonalizado : UnityEngine.Random.Range(combustibleBaseMin, combustibleBaseMax);

        NodoFuego nuevoNodo = new NodoFuego(siguienteIdNodo++, posicion, combustible, intensidadInicial);

        if (prefabLlama != null)
        {
            nuevoNodo.objetoVisual = Instantiate(prefabLlama, posicion, Quaternion.identity, transform);
            ActualizarEscalaVisual(nuevoNodo);
        }

        nodosActivos.Add(nuevoNodo);
        celdasOcupadas.Add(celda);
        nodosActivosCount = nodosActivos.Count;
        totalFuegosIniciados++;

        OnFuegoIniciado?.Invoke(nuevoNodo);
        OnCambioCantidadFuegos?.Invoke(nodosActivosCount);

        return true;
    }

    protected virtual void ActualizarNodosDeFuego(float dt)
    {
        float lluviaActual = DirectorClima.Instancia != null ? DirectorClima.Instancia.intensidadLluviaActual : 0f;
        float sumaIntensidad = 0f;

        //el viento despierta el fuego y la lluvia lo apaga rapido
        float vientoActual = DirectorClima.Instancia != null ? DirectorClima.Instancia.fuerzaVientoactual : 0f;
        float consumoEfectivo = tasaConsumoBase + (lluviaActual * multiplicadorConsumoLluvia) + (vientoActual * 0.03f);

        for (int i = nodosActivos.Count - 1; i >= 0; i--)
        {

            NodoFuego nodo = nodosActivos[i];
            nodo.tiempoVivo += dt;
            nodo.combustibleActual -= consumoEfectivo * dt;

            ActualizarIntensidadYEstado(nodo, lluviaActual, vientoActual, dt);
            ActualizarEscalaVisual(nodo);

            sumaIntensidad += nodo.intensidad;

            if (nodo.combustibleActual <= 0f || nodo.intensidad <= 0.02f)
            {
                ExtinguirNodoPorIndice(i);
            }
        }
        nodosActivosCount = nodosActivos.Count;
        intensidadGlobalPromedio = nodosActivosCount > 0 ? sumaIntensidad / nodosActivosCount : 0f;
    }

    private void ActualizarIntensidadYEstado(NodoFuego nodo, float lluvia, float viento, float dt)
    {
        float proporcionCompustible = Mathf.Clamp01(nodo.combustibleActual / nodo.combustibleMaximo);

        //si le queda poco combustible o llueve fuerte, la intensidad cae
        if (proporcionCompustible < 0.25f || lluvia > 0.6)
        {
            float reduccion = (0.35f + lluvia * 0.8f) * dt;
            nodo.intensidad = Mathf.Max(0f, nodo.intensidad - reduccion);
            nodo.estado = EstadoFuego.Extinguiendose;
            
        }
        else
        {
            //el viento hace que el fuego alcance intensidad maxima mas rapido
            float objetivoIntensidad = Mathf.Clamp01(0.75f + (viento * 0.02f));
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
    

}
