using UnityEngine;
using System.Collections;
using Unity.VisualScripting;
using System;

public class MarcadorVisualEntorno : MonoBehaviour
{
    private static Sprite spriteCuadrado;
    private SpriteRenderer sr;
    private Color colorInicial;
    private float duracionTotal;


    // este es un metodo estatico parainviocarle en 1 linea desde cualquier sistema
    public static GameObject Crear(Vector3 posicion, Vector2 tamano, Color color, float duracion, int sortingOrder = 5, bool desvanecer = true)
    {
        GameObject obj = new GameObject($"Marcador_{color}");
        obj.transform.position = new Vector3(posicion.x, posicion.y, 0f);
        obj.transform.localScale = new Vector3(tamano.x, tamano.y, 1f);

        var marcador = obj.AddComponent<MarcadorVisualEntorno>();
        marcador.Inicializar(color, duracion, sortingOrder, desvanecer);
        return obj;

    }

    private void Inicializar(Color color, float duracion, int sortingOrder, bool desvanecer)
    {
        if (spriteCuadrado == null)
        {
            Texture text = new Texture2D(1, 1);
            tex.SetPixel(0, 0, Color.white);
            tex.Apply();
            spriteCuadrado = Sprite.Create(text, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
        }

        sr = gameObject.AddComponent<SpriteRenderer>();
        sr.sprite = spriteCuadrado;
        sr.color = color;
        sr.sortingOrder = sortingOrder;

        colorInicial = color;
        duracionTotal = Math.Max( 0.1f, duracion);

        if (desvanecer)
        {
            StartCoroutine(DesvanecerYDestruir());
        }

        else if (duracion > 0f)
        {
            Destroy(gameObject, duracionTotal);
        }
    }

    private IEnumerator DesvanecerYDestruir()
    {
        float t = 0f;
        while (t < duracionTotal)
        {
            t += Time.deltaTime;
            float alfa = Mathf.Lerp(colorInicial.a, 0f, t / duracionTotal);
            sr.color = new Color(colorInicial.r, colorInicial.g, colorInicial.b, alfa);
            yield return null;
        }
        Destroy(gameObject);
    }
 
}
