using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TransicionEscena : MonoBehaviour
{
    [SerializeField] private CanvasGroup pantalla;
    [SerializeField] private float duracion = 0.8f;

    private bool enTransicion;

    private void Awake()
    {
        pantalla.alpha = 0f;
        pantalla.blocksRaycasts = false;
    }

    public void CargarEscena(string nombreEscena)
    {
        if(enTransicion)
            return;
        
        enTransicion = true;
        StartCoroutine(Transicion(nombreEscena));
    }

    private IEnumerator Transicion(string nombreEscena)
    {
        pantalla.blocksRaycasts = true;
        float tiempo = 0f;

        while (tiempo < duracion)
        {
            tiempo += Time.fixedUnscaledDeltaTime; 
            pantalla.alpha = Mathf.Lerp(0f, 1f, tiempo / duracion );
            yield return null;
        }

        pantalla.alpha = 1f;
        yield return null;
        yield return SceneManager.LoadSceneAsync(nombreEscena);
    }
}
