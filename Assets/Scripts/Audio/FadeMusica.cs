using UnityEngine;
using System.Collections;

public class FadeMusic : MonoBehaviour
{
    [SerializeField] private AudioSource fuente;
    [SerializeField] private float duracion = 1f;

    private Coroutine fadeActual;

    public void CambiarVolumen(float volumenObjetivo)
    {
        if(fuente == null)
            return;
        
        if(fadeActual != null)
        StopCoroutine(fadeActual);

        fadeActual = StartCoroutine(TransicionVolumen(Mathf.Clamp01(volumenObjetivo)));

    }

    private IEnumerator TransicionVolumen(float objetivo)
    {
        float volumenInicial = fuente.volume;
        float tiempo = 0f;

        while(tiempo < duracion)
        {
            tiempo += Time.unscaledDeltaTime;

            fuente.volume = Mathf.Lerp(volumenInicial,
            objetivo, tiempo / duracion);

            yield return null;
        }

        fuente.volume = objetivo;
        fadeActual = null;
        
    }

}
