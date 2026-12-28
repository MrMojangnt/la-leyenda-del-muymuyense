using UnityEngine;


public class AnimatorForObject : MonoBehaviour
{
    public string Utilidad;
    [SerializeField] public Sprite[] frames;
    [SerializeField] private float TiempoPorsegundo;
    public bool SeRepite;
    public float TiempoEnELQueTerminaraTimerSR;
    public bool TieneDisparador;
    public bool Disparador;
    public SpriteRenderer spriteRenderer;
    private float Timer;
    public bool conclusion = false;
    public int PosicionDelSprite;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInParent<SpriteRenderer>();
        }
    }
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

        if (frames.Length == 0) return;
        if (TieneDisparador == false)
        {
            if (SeRepite == true)
            {
                Timer += Time.deltaTime;
                if (Timer >= 1f / TiempoPorsegundo)
                {
                    Timer -= 1f / TiempoPorsegundo;
                    PosicionDelSprite = (PosicionDelSprite + 1) % frames.Length;
                    spriteRenderer.sprite = frames[PosicionDelSprite];
                }
            }
            if (SeRepite == false && conclusion == false)
            {
                Timer += Time.deltaTime;
                if (Timer >= TiempoEnELQueTerminaraTimerSR)
                {
                    PosicionDelSprite = PosicionDelSprite + 1;
                    Timer = 0;
                    if (PosicionDelSprite >= frames.Length)
                    {
                        Timer = 0;
                        conclusion = true;
                        return;
                    }
                    else
                    {
                        spriteRenderer.sprite = frames[PosicionDelSprite];
                    }
                }
            }
        }
        if (TieneDisparador == true)
        {
            if (SeRepite == true && Disparador == true)
            {
                Timer += Time.deltaTime;
                if (Timer >= 1f / TiempoPorsegundo)
                {
                    Timer -= 1f / TiempoPorsegundo;
                    PosicionDelSprite = (PosicionDelSprite + 1) % frames.Length;
                    spriteRenderer.sprite = frames[PosicionDelSprite];
                }
            }
            if (SeRepite == false && conclusion == false && Disparador == true)
            {
                Timer += Time.deltaTime;
                if (Timer >= TiempoEnELQueTerminaraTimerSR)
                {
                    PosicionDelSprite = PosicionDelSprite + 1;
                    Timer = 0;
                    if (PosicionDelSprite >= frames.Length)
                    {
                        Timer = 0;
                        conclusion = true;
                        return;
                    }
                    else
                    {
                        spriteRenderer.sprite = frames[PosicionDelSprite];
                    }
                }
            }
        }
    }
}
