using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Oleadas : MonoBehaviour
{
    [System.Serializable]
    public class TipoEnemigo
    {
        public GameObject prefab;

        [Tooltip("Qué tan probable es que salga. Uno con peso 2 sale el doble que uno con peso 1.")]
        [Min(0f)] public float peso = 1f;
    }

    [Header("Jugador")]
    [Tooltip("Opcional. Si se deja vacío, se busca el objeto con el tag Player.")]
    [SerializeField] private GameObject jugador;

    [Header("Enemigos")]
    [SerializeField] private TipoEnemigo[] tiposDeEnemigo;

    [Header("Cantidad por oleada")]
    [SerializeField, Min(1)] private int enemigosPrimeraOleada = 6;
    [Tooltip("Mínimo de enemigos que se suman en cada oleada nueva.")]
    [SerializeField, Min(1)] private int aumentoMinimo = 1;
    [Tooltip("Máximo de enemigos que se suman en cada oleada nueva.")]
    [SerializeField, Min(1)] private int aumentoMaximo = 4;
    [Tooltip("Enemigos vivos a la vez. 0 = sin límite. No reduce el total de la oleada.")]
    [SerializeField, Min(0)] private int maximoVivosALaVez = 0;

    [Header("Duración")]
    [SerializeField] private bool oleadasInfinitas = false;
    [Tooltip("Se ignora si las oleadas son infinitas.")]
    [SerializeField, Min(1)] private int cantidadOleadas = 5;

    [Header("Tiempos (segundos)")]
    [Tooltip("Espera al cargar la escena, antes de anunciar la primera oleada.")]
    [SerializeField, Min(0f)] private float tiempoAntesDeEmpezar = 2f;
    [SerializeField, Min(0f)] private float tiempoEntreEnemigos = 1f;
    [SerializeField, Min(0f)] private float tiempoEntreOleadas = 3f;
    [Tooltip("Pausa entre anunciar la oleada y que salga el primer enemigo.")]
    [SerializeField, Min(0f)] private float tiempoDeAviso = 1.5f;

    [Header("Posición de aparición")]
    [SerializeField, Min(0f)] private float distanciaMinima = 10f;
    [SerializeField, Min(0f)] private float distanciaMaxima = 15f;
    [Tooltip("Opcional. Los enemigos solo aparecerán dentro de este collider.")]
    [SerializeField] private Collider2D zonaPermitida;
    [Tooltip("Opcional. Capas donde no pueden aparecer (árboles, rocas...).")]
    [SerializeField] private LayerMask capasObstaculos;
    [SerializeField, Min(0.01f)] private float radioLibre = 0.4f;
    [Tooltip("Dibuja en el editor los círculos entre los que aparecen los enemigos.")]
    [SerializeField] private bool mostrarRadio = true;

    [Header("Estado (solo para mirar)")]
    [SerializeField] private int oleadaActual;
    [SerializeField] private int enemigosDeEstaOleada;
    [SerializeField] private int enemigosVivos;
    [SerializeField] private int enemigosFaltantes;

    // Avisos para la interfaz u otros scripts.
    public event System.Action<int, int> OnOleadaIniciada;  // número de oleada, cantidad de enemigos
    public event System.Action<int> OnFaltantesCambiaron;   // enemigos que faltan por eliminar
    public event System.Action<int> OnOleadaCompletada;     // número de oleada
    public event System.Action OnOleadasTerminadas;
    public event System.Action OnOleadasCanceladas;         // el jugador fue destruido

    private const int IntentosDePosicion = 30;

    private readonly HashSet<Enemies> vivos = new HashSet<Enemies>();
    private bool enCurso;
    private int porInstanciar;

    private void OnValidate()
    {
        aumentoMaximo = Mathf.Max(aumentoMinimo, aumentoMaximo);
        distanciaMaxima = Mathf.Max(distanciaMinima, distanciaMaxima);
    }

    private void Start()
    {
        if (jugador == null) jugador = GameObject.FindGameObjectWithTag("Player");

        if (jugador == null)
        {
            Debug.LogError("Oleadas: no se encontró al jugador. Asígnalo o ponle el tag Player.", this);
            return;
        }

        if (!ConfiguracionValida()) return;

        StartCoroutine(EjecutarOleadas());
    }

    private IEnumerator EjecutarOleadas()
    {
        enCurso = true;
        oleadaActual = 0;
        enemigosFaltantes = 0;
        enemigosDeEstaOleada = enemigosPrimeraOleada;

        yield return new WaitForSeconds(tiempoAntesDeEmpezar);

        while (jugador != null && (oleadasInfinitas || oleadaActual < cantidadOleadas))
        {
            oleadaActual++;

            if (oleadaActual > 1)
            {
                yield return new WaitForSeconds(tiempoEntreOleadas);
                // El +1 es porque Random.Range con enteros excluye el máximo.
                enemigosDeEstaOleada += Random.Range(aumentoMinimo, aumentoMaximo + 1);
            }

            Debug.Log($"Oleada {oleadaActual}: {enemigosDeEstaOleada} enemigos");

            porInstanciar = enemigosDeEstaOleada;
            OnOleadaIniciada?.Invoke(oleadaActual, enemigosDeEstaOleada);
            ActualizarFaltantes();
            yield return new WaitForSeconds(tiempoDeAviso);

            yield return SpawnearOleada();
            yield return new WaitUntil(() => ContarVivos() == 0 || jugador == null);

            if (jugador != null) OnOleadaCompletada?.Invoke(oleadaActual);
        }

        // El jugador fue destruido: se detienen las oleadas.
        if (jugador == null)
        {
            enCurso = false;
            OnOleadasCanceladas?.Invoke();
            yield break;
        }

        TerminarOleadas();
    }

    private IEnumerator SpawnearOleada()
    {
        float[] pesos = SortearPesos();

        while (porInstanciar > 0)
        {
            // Si se llegó al límite de vivos, espera a que muera alguno.
            while (jugador != null && maximoVivosALaVez > 0 && ContarVivos() >= maximoVivosALaVez)
                yield return null;

            if (jugador == null) yield break;

            if (BuscarPosicion(out Vector3 posicion))
            {
                porInstanciar--;
                InstanciarEnemigo(ElegirPrefab(pesos), posicion);
                yield return new WaitForSeconds(tiempoEntreEnemigos);
            }
            else
            {
                Debug.LogWarning("Oleadas: no hay espacio libre cerca del jugador, reintentando.", this);
                yield return new WaitForSeconds(0.5f);
            }
        }
    }

    // Cada oleada altera los pesos al azar, así una puede salir
    // cargada de arqueros y la siguiente cargada de soldados.
    private float[] SortearPesos()
    {
        float[] pesos = new float[tiposDeEnemigo.Length];

        for (int i = 0; i < pesos.Length; i++)
        {
            TipoEnemigo tipo = tiposDeEnemigo[i];
            pesos[i] = tipo.prefab == null ? 0f : tipo.peso * Random.Range(0.2f, 1f);
        }

        return pesos;
    }

    private GameObject ElegirPrefab(float[] pesos)
    {
        float total = 0f;
        foreach (float peso in pesos) total += peso;

        float sorteo = Random.Range(0f, total);
        GameObject elegido = null;

        for (int i = 0; i < pesos.Length; i++)
        {
            if (pesos[i] <= 0f) continue;

            elegido = tiposDeEnemigo[i].prefab;
            sorteo -= pesos[i];
            if (sorteo <= 0f) break;
        }

        return elegido;
    }

    private bool BuscarPosicion(out Vector3 posicion)
    {
        for (int i = 0; i < IntentosDePosicion; i++)
        {
            posicion = MyUtilities.RandomRangeInCircle2D(
                jugador.transform.position, distanciaMinima, distanciaMaxima);

            bool dentro = zonaPermitida == null || zonaPermitida.OverlapPoint(posicion);
            bool libre = Physics2D.OverlapCircle(posicion, radioLibre, capasObstaculos) == null;

            if (dentro && libre) return true;
        }

        posicion = Vector3.zero;
        return false;
    }

    private void InstanciarEnemigo(GameObject prefab, Vector3 posicion)
    {
        GameObject instancia = Instantiate(prefab, posicion, Quaternion.identity);

        if (instancia.TryGetComponent(out Enemies enemigo))
        {
            vivos.Add(enemigo);
            enemigo.OnEnemyDied += QuitarEnemigo;
            enemigosVivos = vivos.Count;
        }
        else
        {
            Debug.LogWarning($"Oleadas: '{prefab.name}' no tiene el componente Enemies y no se contará.", this);
        }

        ActualizarFaltantes();
    }

    private void QuitarEnemigo(Enemies enemigo)
    {
        enemigo.OnEnemyDied -= QuitarEnemigo;
        vivos.Remove(enemigo);
        enemigosVivos = vivos.Count;
        ActualizarFaltantes();
    }

    // También descarta enemigos destruidos sin avisar con OnEnemyDied,
    // para que la oleada no se quede trabada.
    private int ContarVivos()
    {
        vivos.RemoveWhere(enemigo => enemigo == null);
        enemigosVivos = vivos.Count;
        ActualizarFaltantes();
        return enemigosVivos;
    }

    // Faltantes = los que siguen vivos + los que aún no han salido.
    private void ActualizarFaltantes()
    {
        if (!enCurso) return;

        int faltantes = vivos.Count + porInstanciar;
        if (faltantes == enemigosFaltantes) return;

        enemigosFaltantes = faltantes;
        OnFaltantesCambiaron?.Invoke(faltantes);
    }

    private void TerminarOleadas()
    {
        enCurso = false;
        Debug.Log("Oleadas terminadas");
        OnOleadasTerminadas?.Invoke();
    }

    private bool ConfiguracionValida()
    {
        if (tiposDeEnemigo != null)
        {
            foreach (TipoEnemigo tipo in tiposDeEnemigo)
                if (tipo.prefab != null && tipo.peso > 0f) return true;
        }

        Debug.LogError("Oleadas: agrega al menos un enemigo con prefab y peso mayor que 0.", this);
        return false;
    }

    // Solo se ve en el editor, nunca en el juego final.
    // Rojo: más cerca que esto no aparecen. Verde: más lejos que esto tampoco.
    private void OnDrawGizmos()
    {
        if (!mostrarRadio) return;

        GameObject centro = jugador != null ? jugador : GameObject.FindGameObjectWithTag("Player");
        if (centro == null) return;

        DibujarCirculo(centro.transform.position, distanciaMinima, Color.red);
        DibujarCirculo(centro.transform.position, distanciaMaxima, Color.green);
    }

    private static void DibujarCirculo(Vector3 centro, float radio, Color color)
    {
        const int lados = 64;
        Gizmos.color = color;
        Vector3 anterior = centro + Vector3.right * radio;

        for (int i = 1; i <= lados; i++)
        {
            float angulo = i * Mathf.PI * 2f / lados;
            Vector3 siguiente = centro + new Vector3(Mathf.Cos(angulo), Mathf.Sin(angulo)) * radio;
            Gizmos.DrawLine(anterior, siguiente);
            anterior = siguiente;
        }
    }

    private void OnDestroy()
    {
        foreach (Enemies enemigo in vivos)
            if (enemigo != null) enemigo.OnEnemyDied -= QuitarEnemigo;
    }
}