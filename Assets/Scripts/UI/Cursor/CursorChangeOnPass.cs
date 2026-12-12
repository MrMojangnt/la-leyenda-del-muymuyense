using System;
using UnityEngine;

public class CursorChangeOnPass : MonoBehaviour
{
    public bool dentro = false;
    public Texture2D TexturaAcambiar;
    public Texture2D TexturaACambiarPresionada;
    public Texture2D TexturaNormal;
    public CursorChange cursorChange;
    public bool ClickDerechoCambia;
    public Texture2D TexturaACambiarDe;
    public Texture2D TexturaACambiarDePresionada;
    public float Timering;
    public InteractuablePlayer PlayerInt;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        bool hayClic = Input.GetMouseButton(0) || Input.GetMouseButton(1);
        Timering += Time.deltaTime;
        if (PlayerInt != null){
            if (dentro == true && ClickDerechoCambia == false)
            {
                Cursor.SetCursor(TexturaAcambiar, Vector2.zero, CursorMode.Auto);
            }
            if (Input.GetMouseButtonDown(0) && dentro== true && PlayerInt.ObjetoInteractuador !=null)
            {
                Cursor.SetCursor(TexturaACambiarPresionada, Vector2.zero, CursorMode.Auto);
            }
            if (dentro == true && Input.GetMouseButtonUp(0) && PlayerInt.ObjetoInteractuador !=null)
            {
                Cursor.SetCursor(TexturaAcambiar, Vector2.zero, CursorMode.Auto);
            }
            //Mouse derecho
            if (Input.GetMouseButtonDown(1) && dentro== true && PlayerInt.ObjetoInteractuador !=null && ClickDerechoCambia == true)
            {
                Cursor.SetCursor(TexturaACambiarDePresionada, Vector2.zero, CursorMode.Auto);
            }
            if (dentro == true && Input.GetMouseButtonUp(1) && PlayerInt.ObjetoInteractuador !=null && ClickDerechoCambia == true)
            {
                Cursor.SetCursor(TexturaACambiarDe, Vector2.zero, CursorMode.Auto);
            }
            //Cambio de textura segun click
            if (dentro == true && hayClic !=true && PlayerInt.ObjetoInteractuador !=null && ClickDerechoCambia == true)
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
        else {
            Debug.Log("No esta el player");
        }
    }
    void OnMouseEnter()
    {
        dentro = true;
    }
    void OnMouseExit()
    {
        dentro = false;
        Cursor.SetCursor(TexturaNormal, Vector2.zero, CursorMode.Auto);
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out InteractuablePlayer IntPL))
        {
            PlayerInt = IntPL;
        }
    }
    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out InteractuablePlayer IntPL))
        {
            PlayerInt = null;
        }
    }
}
