using Unity.VisualScripting;
using UnityEngine;

public class PuertaTeleport : MonoBehaviour
{
    public Transform UbicacionDelAdentro;
    public bool CanUserEnter;
    public SpriteRenderer spriteRender;
    [SerializeField] private Sprite[] framesAbiertoCerrado;
    public int Index;
    public float timering;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (spriteRender.sprite == framesAbiertoCerrado[1])
        {
            timering += Time.deltaTime;
            if (timering >= 2f)
            {
                spriteRender.sprite = framesAbiertoCerrado[0];
                timering = 0f;
            }
        }
    }
    //Teletransportarse a la ubicacion de una casa
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && CanUserEnter == true)
        {
            other.transform.position = UbicacionDelAdentro.position;
            spriteRender.sprite = framesAbiertoCerrado[1];

        }
        if (other.CompareTag("NPC"))
        {
            other.transform.position = UbicacionDelAdentro.position;
            spriteRender.sprite = framesAbiertoCerrado[1];
        }
    }


}
