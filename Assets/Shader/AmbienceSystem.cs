using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public enum AmbientZone
{
    Pradera,
    Bosque,
    Montana,
    Cumbre,
    Agua,
    Aldea
}
[System.Serializable]
public class ZoneAmbience
{
    public string nombre;
    [Header("Musica")]
    public AudioClip musica;
    [Range(0f, 1f)] public float volumenMusica = 0.6f;

    [Header("Sonido ambiente (se repite en bucle)")]
    public AudioClip ambienteDia;
    [Tooltip("Opcional: si esta vacio se usa el de dia tambien de noche")]
    public AudioClip ambienteNoche;
    [Range(0f, 1f)] public float volumenAmbiente = 0.7f;
    
    [Header("Efectos visuales (particulas u objetos que se encienden en esta zona)")]
    public GameObject[] efectos;
    [Tooltip("Solo se encienden de noche (por ejemplo luciernagas)")]
    public GameObject[] efectosSoloNoche;

    [Header("Tono de color sobre la pantalla (el alfa es la intensidad, usa valores bajos)")]
    public Color tinte = new Color(1f, 1f, 1f, 0f);

    [Header("Clima")]
    public bool permiteLluvia = true;
}

public class AmbienceSystem : MonoBehaviour
{
    [Header("Referencias")]
    public ChunkManager world;
    public Transform player;

    [Header("Zonas (se crea una por cada tipo de zona)")]
    public ZoneAmbience[] zonas;

    [Header("Transiciones")]
    [Tooltip("Segundos que dura el fundido entre zonas")]
    public float fadeSeconds = 2.5f;
    [Tooltip("Segundos que debes estar en una zona nueva antes de que cambie el ambiente (evita parpadeos en los bordes)")]
    public float switchDelay = 1.5f;
    public float checkInterval = 0.25f;
    [Tooltip("A cuantas celdas de agua cuenta como 'orilla'")]
    public int waterDetectRadius = 6;

    [Header("Volumen general (para el menu de opciones)")]
    [Range(0f, 1f)] public float musicMaster = 1f;
    [Range(0f, 1f)] public float ambientMaster = 1f;
    
    [Header("Dia y noche")]
    [Tooltip("Tu DayNighyController puede ponerlo en true/false con SetNIghy(bool)")]
    public bool isNight;

    [Header("Lluvia")]
    public bool lluviaActiva = true;
    [Tooltip("Objetos de lluvia (ej: tu objeto 'Lluvia')")]
    public GameObject[] lluviaEfectos;
    public AudioClip lluviaSonido;
    [Range(0f, 1f)] public float lluviaVolumen = 0.7f;
    [Tooltip("0.7 = llueve poco; 0.4 = llueve mucho")]
    [Range(0f, 1f)] public float lluviaUmbral = 0.7f;
    [Tooltip("Segundos que tarda en cambiar el clima")]
    public float climaCicloSegundos = 120f;
    
    [Header("Efectos y tono")]
    [Tooltip("Mueve los efectos para que sigan el jugador. Dejalo apagado si tus efectos ya son hijos de la camara")]
    public bool effectsFollowPlayer = false;
    [Tooltip("Imagen a pantalla completa para tenir la escena (opcional). Desactiva su Raycast Target")]
    public Image tintOverlay;

    [Header("Depuracion")]
    public bool mostrarDebug = true;

    class AudioLayer
    {
        readonly AudioSource a, b;
        AudioSource cur;
        AudioClip clip;
        float targetVol;

        public AudioLayer(GameObject host)
        {
            a = host.AddComponent<AudioSource>();
            b = host.AddComponent<AudioSource>();
            Setup(a);
            Setup(b);
            cur = a;
        }

        static void Setup(AudioSource s)
        {
            s.loop = true;
            s.playOnAwake = false;
            s.spatialBlend = 0f;
            s.volume = 0f;
        }
        public void Set(AudioClip c, float vol)
        {
            targetVol = vol;
            if (c == clip) return;
            clip = c;
            
            var next = cur == a ? b : a;
            if (c != null)
            {
                next.clip = c;
                next.volume = 0f;
                next.Play();
            }
            cur = next;
        }
        public void Tick(float dt, float fadeSeconds, float master)
        {
            float step = dt / Mathf.Max(0.01f, fadeSeconds);
            Fade(cur, clip != null  ? targetVol * master : 0f, step);

            var other = cur == a ? b : a;
            Fade(other, 0f, step);
            if (other.isPlaying && other.volume <= 0.001f) other.Stop();
        }
        static void Fade(AudioSource s, float target, float step)
        {
            s.volume = Mathf.MoveTowards(s.volume, target, step);
        }
    }
    AudioLayer musicLayer, ambientLayer, rainLayer;
    readonly List<GameObject> allEffects = new List<GameObject>();

    AmbientZone zone = AmbientZone.Pradera;
    AmbientZone candidate = AmbientZone.Pradera;
    float candidateTime;
    bool started;
    bool dirty = true;
    bool lastNight;
    bool raining;
    float timer;
    float weatherOffset;
    Color tintTarget = new Color(1f, 1f, 1f, 0f);

    public AmbientZone CurrentZone => zone;
    public bool IsRaining => raining;

    public void SetNight(bool night)
    {
        isNight = night;
    }
    void OnValide()
    {
        int n = System.Enum.GetValues(typeof(AmbientZone)).Length;
        if (zonas == null || zonas.Length != n) System.Array.Resize(ref zonas, n);
        for (int i = 0; i < n; i++)
        {
            if (zonas[i] == null) zonas[i] = new ZoneAmbience();
            zonas[i].nombre = ((AmbientZone)i).ToString();
        }
    }
    void Start()
    {
        musicLayer = new AudioLayer(gameObject);
        ambientLayer = new AudioLayer(gameObject);
        rainLayer = new AudioLayer(gameObject);

        CollectEffects();
        lastNight = isNight;

        if (world != null && world.settings != null)
            weatherOffset = (world.settings.seed % 997) * 0.37f;
    }
    void CollectEffects()
    {
        var seen = new HashSet<GameObject>();
        System.Action<GameObject[]> add = list =>
        {
            if (list == null) return;
            foreach (var go in list)
            if (go != null && seen.Add(go)) allEffects.Add(go);
        };

        if (zonas != null)
           foreach (var z in zonas)
            {
                if (z == null) continue;
                add(z.efectos);
                add(z.efectosSoloNoche);
            }
            add(lluviaEfectos);
    }
        void Udpate()
        {
            float dt = Time.unscaledDeltaTime;

            if (musicLayer != null)
            {
                musicLayer.Tick(dt, fadeSeconds, musicMaster);
                ambientLayer.Tick(dt, fadeSeconds, ambientMaster);
                rainLayer.Tick(dt, fadeSeconds, ambientMaster);
            }
            if (tintOverlay != null)
                tintOverlay.color = Color.Lerp(tintOverlay.color, tintTarget, Mathf.Clamp01(dt / Mathf.Max(0.01f, fadeSeconds)));

            if (player == null || world == null || world.Gen == null || zonas.Length == 0) return;

            timer += dt;
            if (timer < checkInterval) return;
            float step = timer;
            timer = 0f;

            UpdateWeather();

            var detected = DetectZone();
            if (!started)
            {
                started = true;
                SetZone(detected);
            }
            else if (detected != zone)
            {
                if (detected != candidate)
                {
                candidate = detected;
                  candidateTime = 0f;
                }
            
                else
                {
                  candidateTime += step;
                  if (candidateTime >= switchDelay) SetZone(detected);
                }
            }
            else
            {
                candidate = zone;
                candidateTime = 0f;
            }            
            if (isNight != lastNight)
            {
                lastNight = isNight;
                dirty = true;
            }
            if (dirty)
            {
                dirty = false;
                Apply();
            }
        } 
    void LateUpdate()
    {
        if (!effectsFollowPlayer || player == null) return;
        foreach (var go in allEffects)
        {
            if (go == null) continue;
            var p = go.transform.position;
            go.transform.position = new Vector3(player.position.x, player.position.y, p.z);
        }
    }
    void SetZone(AmbientZone z)
    {
        zone = z;
        candidate = z;
        candidateTime = 0f;
        dirty = true;
    }
    AmbientZone DetectZone()
    {
        var gen = world.Gen;
        int x = Mathf.FloorToInt(player.position.x);
        int y = Mathf.FloorToInt(player.position.y);

        var c = gen.Sample(x, y);
        if (c.inVillage) return AmbientZone.Aldea;
        if (NearWater(x, y)) return AmbientZone.Agua;
        if (c.level >= 2) return AmbientZone.Cumbre;
        if (c.level == 1) return AmbientZone.Montana;
        if (c.forestDensity > 0.55f) return AmbientZone.Bosque;
        return AmbientZone.Pradera;
    }
    bool NearWater(int x, int y)
    {
        var gen = world.Gen;
        if (gen.SampleTerrain(x, y).water) return true;
        
        int r = Mathf.Max(1, waterDetectRadius);
        for (int i = 0; i < 8; i++)
        {
            float ang = i * Mathf.PI / 4;
            int sx = x + Mathf.RoundToInt(Mathf.Cos(ang) * r);
            int sy = y + Mathf.RoundToInt(Mathf.Sin(ang) * r);
            if (gen.SampleTerrain(sx, sy).water) return true;
        }
        return false;
    }
    void UpdateWeather()
    {
        if (!lluviaActiva)
        {
            if (raining)
            {
                raining = false;
                dirty = true;
            }
            return;
        }
        float n = Mathf.PerlinNoise(Time.time / Mathf.Max(1f, climaCicloSegundos) + weatherOffset, 0.37f);
        float v = Mathf.InverseLerp(0.3f, 0.7f, n);
        bool rainNow = raining ? v > lluviaUmbral - 0.05f : v > lluviaUmbral;

        if (rainNow != raining)
        {
            raining = rainNow;
            dirty = true;
        }
    }
    void Apply()
    {
        int idx = Mathf.Clamp((int)zone, 0, zonas.Length - 1);
        var z = zonas[idx];
        if (z == null) return;  

        bool rain = raining && z.permiteLluvia;

        var wanted = new HashSet<GameObject>();
        AddAll(wanted, z.efectosSoloNoche);
        if (rain) AddAll(wanted, lluviaEfectos);

        foreach (var go in allEffects) SetEffect(go, wanted.Contains(go));
        
        musicLayer.Set(z.musica, z.volumenMusica);
        var amb = (isNight && z.ambienteNoche != null) ? z.ambienteNoche : z.ambienteDia;
        ambientLayer.Set(amb, z.volumenAmbiente);
        rainLayer.Set(rain ? lluviaSonido : null, lluviaVolumen);

        tintTarget = z.tinte;
    }

    static void AddAll(HashSet<GameObject> set, GameObject[] list)
    {
        if (list == null) return;
        foreach (var go in list)
        if (go != null) set.Add(go);
    }

    static void SetEffect(GameObject go, bool on)
    {
        if (go == null) return;

        var systems = go.GetComponentsInChildren<ParticleSystem>(true);
        if (systems.Length == 0)
        {
            if (go.activeSelf != on) go.SetActive(on);
            return;
        }
        if (on && !go.activeSelf) go.SetActive(true);
        if (!go.activeSelf) return;

        foreach (var ps in systems)
        {
            var em = ps.emission;
            em.enabled = on;
            if (on && !ps.isPlaying) ps.Play();
        }
    }
    #if UNITY_EDITOR
    void OnGUI()
    {
        if (!mostrarDebug) return;
        string text = "Zona: " + zone + (isNight ? " (noche)" : "") + (raining ? " | lluvia" : "");
        GUI.Label(new Rect(10, 10, 420, 24), text);
    }
    #endif
}
