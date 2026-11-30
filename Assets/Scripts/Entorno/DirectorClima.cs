using System;
using UnityEngine;

public class DirectorClima : MonoBehaviour
{

    //referencia global para que otros scripts puedan consultarlo
    public static DirectorClima Instancia {get; private set; }

    // config de perfiles
    public PerfilClima[] perfilesDisponibles;
    public PerfilClima climaInicial;

    //ajustes d trancision
    [Min(0.1f)] public float velocidadTransicion = 1.5f;
    [Range(0f, 20f)] public float intensidadRafaga = 5f;
    [Range (0.1f, 3f)] public float frecuenciaRafagas = 0.5f;

    //estado actual para lectura unicamente
    public PerfilClima climaActual;
    public float tiempoRestante;
    public float fuerzaVientoactual;
    public float intensidadLluviaActual;
    public Vector2 direccionViento = Vector2.right;
    public bool climaPausado = false;

    //bloque de eventos para conectar con otros sistemas
    public event Action<PerfilClima> OnCambioClima;
    public event Action<PerfilClima> OnInicioDesastre;
    public event Action OnFinDesastre;

    private float semillaRuido;

    private void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }
        Instancia = this;
        semillaRuido = UnityEngine.Random.Range(0f, 1000f);
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        if (perfilesDisponibles == null || perfilesDisponibles.Length == 0)
        {
            Debug.LogWarning("No hay perfiles Asignados en el inspector.");
            return;

            
        }
        if (climaInicial != null)
            {
                AplicarClima(climaInicial);
            }
        else {AplicarClima(ElegirSiguienteClima());}

    }

    // Update is called once per frame
    private void Update()
    {
        if (climaPausado || climaActual == null) return;

        ActualizarTemporizador();
        ActualizarVariablesAmbientales();
    }

    private void ActualizarTemporizador()
    {
        tiempoRestante -= Time.deltaTime;

        if(tiempoRestante <= 0f)
        {
            PerfilClima siguiente = ElegirSiguienteClima();
            AplicarClima(siguiente);
        }
    }

    private void ActualizarVariablesAmbientales()
    {
        //Rafagas organicas usando ruido si hay viento activo
        float rafaga = 0f;
        if (climaActual.fuerzaViento > 0f)
        {
            float ruido = Mathf.PerlinNoise(Time.time * frecuenciaRafagas, semillaRuido);
            rafaga = (ruido - 0.5f) * 2f * intensidadRafaga;
        }

        float vientoObjetivo =Mathf.Max(0f, climaActual.fuerzaViento + rafaga);

        fuerzaVientoactual = Mathf.Lerp(
            fuerzaVientoactual,
            vientoObjetivo,
            Time.deltaTime * velocidadTransicion
        );

        intensidadLluviaActual = Mathf.Lerp(
            intensidadLluviaActual,
            climaActual.intensidadLluvia,
            Time.deltaTime * velocidadTransicion
        );
    }

    private PerfilClima ElegirSiguienteClima()
    {
        if (perfilesDisponibles == null || perfilesDisponibles.Length == 0) return null;
        if (perfilesDisponibles.Length == 1) return perfilesDisponibles[0];

        float pesoTotal = 0f;
        foreach (PerfilClima perfil in perfilesDisponibles)
        {
            if (perfil != null && perfil != climaActual)
            {
                pesoTotal += perfil.pesoProbabilidad;
            }
        }

        // si todos tienen peso 0, elegir uno al azar
        if (pesoTotal <= 0f)
        {
            return perfilesDisponibles[UnityEngine.Random.Range(0, perfilesDisponibles.Length)];
        }

        float valorAleatorio = UnityEngine.Random.Range(0f, pesoTotal);
        float acumulado = 0f;

        foreach (PerfilClima perfil in perfilesDisponibles)
        {
            if (perfil == null || perfil == climaActual) continue; 

            acumulado += perfil.pesoProbabilidad;
            if (valorAleatorio <= acumulado)
            {
                return perfil;
            }
        }

        return perfilesDisponibles[0];
    }
    
    public void AplicarClima(PerfilClima nuevoPerfil)
    {
        if (nuevoPerfil == null) return;

        bool eraDesastre = climaActual != null && climaActual.categoria != CategoriaDesastre.Ninguna;
        bool esNuevoDesastre = nuevoPerfil.categoria != CategoriaDesastre.Ninguna;

        climaActual = nuevoPerfil;
        tiempoRestante = UnityEngine.Random.Range(nuevoPerfil.duracionMinima, nuevoPerfil.duracionMaxima);

        Debug.Log($"[DirectorClima] Cambio de clima a: {climaActual.nombreClima} ({climaActual.categoria}) | Duracion  tiempoRestante : {tiempoRestante:F1}s ");

        OnCambioClima?.Invoke(climaActual);

        if (esNuevoDesastre)
        {
            OnInicioDesastre?.Invoke(climaActual);
        }
        else if (eraDesastre)
        {
            OnFinDesastre?.Invoke();
        }

    }

    // Metodo publico util para pruebas o Eventos d la historia
    public void ForzarClimaPorTipo(TipoClima tipoBuscado)
    {
        if (perfilesDisponibles == null) return;
        foreach (PerfilClima perfil in perfilesDisponibles)
        {
            if (perfil != null && perfil.tipo == tipoBuscado)
            {
                AplicarClima(perfil);
                return;
            }
        }
        Debug.LogWarning($"[DirectorClima] No se encontro ningun perfil de tipo {tipoBuscado}");
    }

}


