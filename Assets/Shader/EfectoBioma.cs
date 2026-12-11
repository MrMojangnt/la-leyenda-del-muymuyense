using System.Runtime.ExceptionServices;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering.Universal;

public class EfectoBioma : MonoBehaviour
{
    [SerializeField] BiomaZona zona;
    [SerializeField] bool incluirHijos = true;
    [SerializeField] AnimationCurve curva = AnimationCurve.Linear(0f, 0f, 1f, 1f);

    ParticleSystem[] sistemas;
    float[] tasas;
    SpriteRenderer[] sprites;
    float[] alfas;
    Light2D[] luces;
    float[] intensidades;
    AudioSource[] audios;
    float[] volumenes;

    void Awake()
    {
        if(zona == null) zona = 
        GetComponentInParent<BiomaZona>();
        sistemas = incluirHijos ?
        GetComponentsInChildren<ParticleSystem>(true) :
        GetComponents<ParticleSystem>();
        sprites = incluirHijos ?
        GetComponentsInChildren<SpriteRenderer>(true) :
        GetComponents<SpriteRenderer>();
        luces = incluirHijos ?
        GetComponentsInChildren<Light2D>(true) : GetComponents<Light2D>();
        audios = incluirHijos ?
        GetComponentsInChildren<AudioSource>(true) :
        GetComponents<AudioSource>();

        tasas = new float[sistemas.Length];
        for (int i = 0; i < sistemas.Length; i++)
        tasas[i] =

        sistemas[i].emission.rateOverTimeMultiplier;

        alfas = new float[sprites.Length];
        for (int i = 0; i < sprites.Length; i++)
        alfas[i] = sprites[i].color.a;

        intensidades = new float[luces.Length];
        for (int i = 0; i < luces.Length; i++)
        intensidades[i] = luces[i].intensity;

        volumenes = new float[audios.Length];
        for (int i = 0; i < audios.Length; i++)
        volumenes[i] = audios[i].volume;
    }
    void Update()
    {
        float p = zona != null ?
        Mathf.Clamp01(curva.Evaluate(zona.Peso)) : 0f;
        bool visible = p > 0.001f;

        for (int i = 0; i < sistemas.Length; i++)
        {
            ParticleSystem ps = sistemas[i];
            var em = ps.emission;
            em.rateOverTimeMultiplier = tasas[i] * p;

            if (visible && !ps.isPlaying && ps.particleCount == 0) ps.Stop(false, ParticleSystemStopBehavior.StopEmitting); 
            else if (!visible && !ps.isPlaying && ps.particleCount == 0) ps.Stop(false,ParticleSystemStopBehavior.StopEmitting);            
        }
        for (int i = 0; i < sprites.Length; i++)
        {
            Color c = sprites[i].color;
            c.a = alfas[i] * p;
            sprites[i].color = c;
            sprites[i].enabled = visible;
        }
        for (int i = 0; i < luces.Length; i++)
        {
            luces[i].intensity = intensidades[i] * p;
            luces[i].enabled = visible;
        }
        for (int i = 0; i < luces.Length; i++)
        {
            luces[i].intensity = intensidades[i] * p;
            luces[i].enabled = visible; 
        }
        for (int i = 0; i < audios.Length; i++)
        {
            audios[i].volume = volumenes[i] * p;
            if (visible && !audios[i]. isPlaying) audios[i].Play();
            else if (!visible && audios[i].isPlaying) audios[i].Stop();
        }
    }
}
