using System.Threading;
using UnityEngine;

public class CursorChangeOnPass : MonoBehaviour
{
    public Texture2D TexturaAcambiar;
    public Texture2D TexturaACambiarPresionada;
    public Texture2D TexturaNormal;
    public CursorChange cursorChange;
    public bool ClickDerechoCambia;
    public Texture2D TexturaACambiarDe;
    public Texture2D TexturaACambiarDePresionada;
    public float Timering;
    
    private bool dentro = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        bool hayClic = Input.GetMouseButton(0) || Input.GetMouseButton(1);
        Timering += Time.deltaTime;
        if (Input.GetMouseButtonDown(0) && dentro== true)
        {
            Cursor.SetCursor(TexturaACambiarPresionada, Vector2.zero, CursorMode.Auto);
        }
        if (dentro == true && Input.GetMouseButtonUp(0))
        {
            Cursor.SetCursor(TexturaAcambiar, Vector2.zero, CursorMode.Auto);
        }
        if (dentro == true && hayClic !=true)
        {
            Timering += Time.deltaTime;
            if (Timering >= 1)
            {
                Cursor.SetCursor(TexturaACambiarDe, Vector2.zero, CursorMode.Auto);
            } else
            {
                Cursor.SetCursor(TexturaAcambiar, Vector2.zero,CursorMode.Auto );
            }
            if (Timering >= 2)
            {
                Timering =0;
            }
        }
        else
        {
            Timering = 0;
        }
    }
    void OnMouseEnter()
    {
        dentro = true;
        Cursor.SetCursor(TexturaAcambiar, Vector2.zero, CursorMode.Auto);
    }
    void OnMouseExit()
    {
        dentro = false;
        Cursor.SetCursor(TexturaNormal, Vector2.zero, CursorMode.Auto);
    }
}
