using System;
using NUnit.Framework.Constraints;
using Unity.VisualScripting;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
using UnityEngine.InputSystem;

public class LluviaProcedural : MonoBehaviour
{
    public static LluviaProcedural Instancia { get; private set; }

    [Header("Control")]
    [SerializeField, Range(0f, 1f)] float intensidad = 0f;
    [SerializeField] float suavizado = 2f;
    [SerializeField] Key teclaPrueba = Key.L;
    [SerializeField] Camera camara;

    [Header("Gotas")]
    [SerializeField] Color colorGota = new Color(0.75f, 0.85f, 1f, 0.7f);
    [SerializeField] float gotasPorUnidad2 = 2.5f;
    [SerializeField] float velocidadCaida = 22f;
    [SerializeField] float tamanoGota = 0.07f;
    [SerializeField] float largoEstela = 0.02f;

    [SerializeField] float vidaGota = 0.55f;
    [SerializeField, Range(-1, 1f)] float inclinacion = -0.25f;
    
    [Header("Salpicaduras en el suelo")]
    [SerializeField] bool usarSalpicaduras = true;
    [SerializeField] Color colorSalpicadura = new Color(0.85f, 0.92f, 1f, 0.6f);
    [SerializeField] float salpicadurasPorUnidad2 = 0.6f;
    [SerializeField] float tamanoSalpicadura = 0.4f;
    [SerializeField] float vidaSalpicadura = 0.3f;

    [Header("Cielo y sonido")]
    [SerializeField] bool oscurecerCiclo = true;
    [SerializeField] Color colorCielo = new Color(0.10f, 0.14f, 0.22f, 1f); 
    [SerializeField, Range(0f, 0.8f)] float oscurecimientoMax = 0.28f;
    [SerializeField] AudioClip sonidoLLuvia;
    [SerializeField, Range(0f, 1f)] float volumenMax = 0.7f;

    [Header("Orden de dibujo")]
    [SerializeField] int ordenDibujo = 40;

    public float Intensidad => actual;
    public bool Lloviendo => actual > 0.02f;

    GameObject raiz;
    ParticleSystem gotas;
    ParticleSystem salpicaduras;
    ParticleSystemRenderer rendGotas;
    ParticleSystemRenderer rendSalp;
    AudioSource audioLluvia;

    SpriteRenderer cielo;
    Texture2D texSalpicadura;
    Texture2D texCielo;
    Sprite spriteCielo;
    Material matGotas;
    Material matSalp;
    Material matCielo;

    float actual;
    Vector2 ultimaVista = Vector2.zero;

    void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(this);
            return;
        }
        Instancia = this;
    }
    void Start()
    {
        Crear();
    }
    void OnDestroy()
    {
        if (Instancia == this) Instancia = null;
        if (raiz != null) Destroy(raiz);
        if (cielo != null) Destroy(cielo.gameObject);
        if (texSalpicadura != null) Destroy(texSalpicadura);
        if (texCielo != null) Destroy (spriteCielo);
        if (spriteCielo != null) Destroy(spriteCielo);
        if (matGotas != null) Destroy(matGotas);
        if (matSalp != null) Destroy(matSalp);
        if (matCielo != null) Destroy(matCielo);
    }
    public void SetIntensidad(float valor)
    {
        intensidad = Mathf.Clamp01(valor);
    }

    public void Empezar (float valor = 0.8f)
    {
        SetIntensidad(valor);
    }
    public void Parar()
    {
        SetIntensidad(0f);
    }
    public void SetInclinacion(float valor)
    {
        inclinacion = Mathf.Clamp(valor, -1f, 1f);
    }

    void Crear()
    {
        raiz = new GameObject("LLuviaParticulas");

        GameObject goGotas = new GameObject("Gotas");
        goGotas.transform.SetParent(raiz.transform, false);
        gotas = goGotas.AddComponent<ParticleSystem>();
        gotas.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        matGotas = new Material(Shader.Find("Sprite/Default"));
        rendGotas = gotas.GetComponent<ParticleSystemRenderer>();
        rendGotas.sharedMaterial = matGotas;
        rendGotas.renderMode = ParticleSystemRenderMode.Stretch;
        rendGotas.velocityScale = largoEstela;
        rendGotas.velocityScale = 1f;
        ConfigurarOrden(rendGotas, ordenDibujo);

        var mg = gotas.main;
        mg.loop = true;
        mg.simulationSpace = ParticleSystemSimulationSpace.World;
        mg.startLifetime = vidaGota;
        mg.startSpeed = 0f;
        mg.startSize = tamanoGota;
        mg.startColor = colorGota;
        mg.maxParticles = 4000;

        var sg = gotas.shape;
        sg.enabled = true;
        sg.shapeType = ParticleSystemShapeType.Box;

        var cg = gotas.colorOverLifetime;
        cg.enabled = true;
        cg.color = new ParticleSystem.MinMaxGradient(GradienteAparecer());

        GameObject goSalp = new GameObject("Salpicaduras");
        goSalp.transform.SetParent(raiz.transform, false);
        salpicaduras = goSalp.AddComponent<ParticleSystem>();
        salpicaduras.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        texSalpicadura = CrearTexturaAnillo(8);
        matSalp = new Material(Shader.Find("Sprite/Defaul"));
        matSalp.mainTexture = texSalpicadura;
        rendSalp = salpicaduras.GetComponent<ParticleSystemRenderer>();
        rendSalp.sharedMaterial = matSalp;
        rendSalp.renderMode = ParticleSystemRenderMode.Billboard;
        ConfigurarOrden(rendSalp, ordenDibujo - 1);

        var ms = salpicaduras.main;
        ms.loop = true;
        ms.simulationSpace = ParticleSystemSimulationSpace.World;
        ms.startLifetime = vidaSalpicadura;
        ms.startSpeed = 0f;
        ms.startSize = tamanoSalpicadura;
        ms.startColor = colorSalpicadura;
        ms.maxParticles = 1500;

        var ss = salpicaduras.shape;
        ss.enabled = true;
        ss.shapeType = ParticleSystemShapeType.Box;

        var tamLife = salpicaduras.sizeOverLifetime;
        tamLife.enabled = true;
        tamLife.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.5f, 1f, 1.4f));

        var cs = salpicaduras.colorOverLifetime;
        cs.enabled = true;
        cs.color = new ParticleSystem.MinMaxGradient(GradienteDesvanecer());

        gotas.Play();
        salpicaduras.Play();

        if (sonidoLLuvia != null)
        {
            audioLluvia = raiz.AddComponent<AudioSource>();
            audioLluvia.clip = sonidoLLuvia;
            audioLluvia.loop = true;
            audioLluvia.playOnAwake = false;
            audioLluvia.spatialBlend = 0f;
            audioLluvia.volume = 0f;
        }
    }
    void ConfigurarOrden(ParticleSystemRenderer r, int orden)
    {
        SortingLayer[] capas = SortingLayer.layers;
        r.sortingLayerID = capas[capas.Length - 1].id;
        r.sortingOrder = orden;
    }
    Gradient GradienteDesvanecer()
    {
        Gradient g = new Gradient();
        g.SetKeys(
            new GradientColorKey[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new GradientAlphaKey[]
            {
                new GradientAlphaKey
            }
            
        
    }

}


