using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class RayosBosque : MonoBehaviour
{
    [SerializeField] Transform jugador;
    [SerializeField] Collider2D zonaBosque;
    [SerializeField] float velocidadFade = 2f;
    [SerializeField] SpriteRenderer[] rayosSprite;
    [SerializeField] Light2D[] rayosLuz;

    float[] alfaOriginal;

    float[] intensidadOriginal;
    float t;

    void Awake()
    {
        alfaOriginal = new float[rayosSprite.Length];
        for (int i = 0; i < rayosSprite.Length; i++)
          alfaOriginal[i] = rayosSprite[i].color.a;

        intensidadOriginal = new float[rayosLuz.Length];
        for (int i = 0; i < rayosLuz.Length; i++)
            intensidadOriginal[i] = rayosLuz[i].intensity;
    } 

    void Update()
    {
        bool dentro = zonaBosque.OverlapPoint(jugador.position);
        t = Mathf.MoveTowards(t, dentro ? 1f : 0f, velocidadFade * Time.deltaTime);

        for (int i = 0; i < rayosSprite.Length; i++)
        {
            var c = rayosSprite[i].color;
            c.a = alfaOriginal[i] * t;
            rayosSprite[i].color = c;
            rayosSprite[i].enabled = t > 0f;
        }
        for (int i = 0; i < rayosLuz.Length; i++)
        {
            rayosLuz[i].intensity = intensidadOriginal[i] * t;
            rayosLuz[i].enabled = t > 0f;
        }
    }
}
