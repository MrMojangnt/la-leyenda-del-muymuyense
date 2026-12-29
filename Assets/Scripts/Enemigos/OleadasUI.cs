using System.Collections;
using TMPro;
using UnityEngine;

// Va en un objeto que siempre esté activo, por ejemplo el Canvas.
public class OleadasUI : MonoBehaviour
{
    [SerializeField] private Oleadas oleadas;

    [Header("Textos")]
    [SerializeField] private TMP_Text textoOla;
    [SerializeField] private TMP_Text textoAdvertencia;
    [SerializeField] private TMP_Text textoFaltantes;

    [Header("Colores")]
    [SerializeField] private Color colorAdvertencia = new Color(1f, 0.85f, 0.2f);
    [SerializeField] private Color colorCompletada = new Color(0.4f, 1f, 0.45f);
    [SerializeField] private Color colorFaltantes = Color.white;
    [SerializeField] private Color colorPocosFaltantes = new Color(1f, 0.35f, 0.3f);
    [Tooltip("Con esta cantidad o menos, el contador cambia de color.")]
    [SerializeField, Min(0)] private int pocosFaltantes = 3;

    [Header("Efectos")]
    [SerializeField, Min(0.01f)] private float duracionEntrada = 0.4f;
    [SerializeField, Min(0f)] private float duracionVisible = 1.6f;
    [SerializeField, Min(0.01f)] private float duracionSalida = 0.5f;
    [Tooltip("Cuánto sube la advertencia al desaparecer.")]
    [SerializeField] private float subidaAlSalir = 40f;
    [SerializeField, Min(0.01f)] private float duracionGolpe = 0.25f;
    [Tooltip("Cuánto crecen los textos al actualizarse. 0.3 = 30 %.")]
    [SerializeField, Min(0f)] private float fuerzaGolpe = 0.3f;

    private Vector3 escalaOla;
    private Vector3 escalaAdvertencia;
    private Vector3 escalaFaltantes;
    private Vector2 posicionAdvertencia;

    private Coroutine animOla;
    private Coroutine animAdvertencia;
    private Coroutine animFaltantes;

    private void Awake()
    {
        escalaOla = textoOla.rectTransform.localScale;
        escalaAdvertencia = textoAdvertencia.rectTransform.localScale;
        escalaFaltantes = textoFaltantes.rectTransform.localScale;
        posicionAdvertencia = textoAdvertencia.rectTransform.anchoredPosition;

        textoOla.alpha = 0f;
        textoAdvertencia.alpha = 0f;
        textoFaltantes.alpha = 0f;
    }

    private void OnEnable()
    {
        oleadas.OnOleadaIniciada += MostrarInicio;
        oleadas.OnFaltantesCambiaron += MostrarFaltantes;
        oleadas.OnOleadaCompletada += MostrarCompletada;
        oleadas.OnOleadasTerminadas += MostrarFinal;
        oleadas.OnOleadasCanceladas += OcultarContadores;
    }

    private void OnDisable()
    {
        if (oleadas == null) return;

        oleadas.OnOleadaIniciada -= MostrarInicio;
        oleadas.OnFaltantesCambiaron -= MostrarFaltantes;
        oleadas.OnOleadaCompletada -= MostrarCompletada;
        oleadas.OnOleadasTerminadas -= MostrarFinal;
        oleadas.OnOleadasCanceladas -= OcultarContadores;
    }

    // ---------- Qué dice cada texto ----------

    private void MostrarInicio(int numero, int cantidad)
    {
        textoOla.text = $"Ola Número: {numero}";
        Animar(ref animOla, Golpe(textoOla, escalaOla));

        string mensaje = cantidad == 1 ? "¡Viene 1 enemigo!" : $"¡Vienen {cantidad} enemigos!";
        Anunciar(mensaje, colorAdvertencia);
    }

    private void MostrarFaltantes(int cantidad)
    {
        textoFaltantes.text = $"Enemigos faltantes: {cantidad}";
        CambiarColor(textoFaltantes, cantidad <= pocosFaltantes ? colorPocosFaltantes : colorFaltantes);
        Animar(ref animFaltantes, Golpe(textoFaltantes, escalaFaltantes));
    }

    private void MostrarCompletada(int numero)
    {
        Anunciar($"¡Ola {numero} completada!", colorCompletada);
    }

    private void MostrarFinal()
    {
        Anunciar("¡Sobreviviste a todas las olas!", colorCompletada);
        OcultarContadores();
    }

    private void OcultarContadores()
    {
        Animar(ref animOla, Desvanecer(textoOla));
        Animar(ref animFaltantes, Desvanecer(textoFaltantes));
    }

    // ---------- Efectos ----------

    private void Anunciar(string mensaje, Color color)
    {
        textoAdvertencia.text = mensaje;
        CambiarColor(textoAdvertencia, color);
        Animar(ref animAdvertencia, Anuncio());
    }

    // Entra creciendo con rebote, se queda un momento y sale subiendo.
    private IEnumerator Anuncio()
    {
        RectTransform rect = textoAdvertencia.rectTransform;
        rect.anchoredPosition = posicionAdvertencia;

        for (float t = 0f; t < 1f; t += Time.deltaTime / duracionEntrada)
        {
            textoAdvertencia.alpha = Mathf.Clamp01(t * 2f);
            rect.localScale = escalaAdvertencia * Rebote(t);
            yield return null;
        }

        textoAdvertencia.alpha = 1f;
        rect.localScale = escalaAdvertencia;
        yield return new WaitForSeconds(duracionVisible);

        for (float t = 0f; t < 1f; t += Time.deltaTime / duracionSalida)
        {
            textoAdvertencia.alpha = 1f - t;
            rect.anchoredPosition = posicionAdvertencia + Vector2.up * (subidaAlSalir * t);
            yield return null;
        }

        textoAdvertencia.alpha = 0f;
        rect.anchoredPosition = posicionAdvertencia;
    }

    // Crece y vuelve a su tamaño. Si estaba oculto, también aparece.
    private IEnumerator Golpe(TMP_Text texto, Vector3 escalaBase)
    {
        float alfaInicial = texto.alpha;

        for (float t = 0f; t < 1f; t += Time.deltaTime / duracionGolpe)
        {
            texto.alpha = Mathf.Lerp(alfaInicial, 1f, t);
            texto.rectTransform.localScale = escalaBase * (1f + fuerzaGolpe * Mathf.Sin(t * Mathf.PI));
            yield return null;
        }

        texto.alpha = 1f;
        texto.rectTransform.localScale = escalaBase;
    }

    private IEnumerator Desvanecer(TMP_Text texto)
    {
        float alfaInicial = texto.alpha;

        for (float t = 0f; t < 1f; t += Time.deltaTime / duracionSalida)
        {
            texto.alpha = Mathf.Lerp(alfaInicial, 0f, t);
            yield return null;
        }

        texto.alpha = 0f;
    }

    private void Animar(ref Coroutine actual, IEnumerator nueva)
    {
        if (actual != null) StopCoroutine(actual);
        actual = StartCoroutine(nueva);
    }

    // Cambia el color sin tocar la transparencia, que la manejan los efectos.
    private static void CambiarColor(TMP_Text texto, Color color)
    {
        color.a = texto.alpha;
        texto.color = color;
    }

    // Va de 0 a 1 pasándose un poco antes de asentarse.
    private static float Rebote(float t)
    {
        const float exceso = 1.70158f;
        float x = t - 1f;
        return 1f + (exceso + 1f) * x * x * x + exceso * x * x;
    }
}