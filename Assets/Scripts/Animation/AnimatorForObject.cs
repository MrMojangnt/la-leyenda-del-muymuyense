using UnityEngine;
using UnityEngine.Rendering;

public class AnimatorForObject : MonoBehaviour
{
    [SerializeField] private Sprite[] frames;
    [SerializeField] private float TiempoPorsegundo;

    public SpriteRenderer spriteRenderer;
    private float Timer;
    public int PosicionDelSprite;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (frames.Length == 0) return;
        Timer += Time.deltaTime;
        if (Timer >= 1f / TiempoPorsegundo)
        {
            Timer -= 1f / TiempoPorsegundo;
            PosicionDelSprite = (PosicionDelSprite+1) % frames.Length;
            spriteRenderer.sprite = frames[PosicionDelSprite];
        }
    }
}
