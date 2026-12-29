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

    // Se asignan solos cuando el jugador se acerca. Basta con que tenga uno de los dos.
    public InteractuablePlayer PlayerInt;
    public DialogWave PlayerDialogo;

    private bool JugadorCerca => PlayerInt != null || PlayerDialogo != null;

    private bool PuedeInteractuar =>
        (PlayerInt != null && PlayerInt.ObjetoInteractuador != null) ||
        (PlayerDialogo != null && PlayerDialogo.ObjetoInteractuador != null);

    void Update()
    {
        Timering += Time.deltaTime;
        if (!JugadorCerca) return;

        bool hayClic = Input.GetMouseButton(0) || Input.GetMouseButton(1);
        bool sobreNpc = dentro && PuedeInteractuar;

        if (dentro && !ClickDerechoCambia)
        {
            CambiarCursor(TexturaAcambiar);
        }

        //Mouse izquierdo
        if (sobreNpc && Input.GetMouseButtonDown(0)) CambiarCursor(TexturaACambiarPresionada);
        if (sobreNpc && Input.GetMouseButtonUp(0)) CambiarCursor(TexturaAcambiar);

        //Mouse derecho
        if (sobreNpc && ClickDerechoCambia && Input.GetMouseButtonDown(1)) CambiarCursor(TexturaACambiarDePresionada);
        if (sobreNpc && ClickDerechoCambia && Input.GetMouseButtonUp(1)) CambiarCursor(TexturaACambiarDe);

        //Alterna la textura mientras no hay clic
        if (sobreNpc && ClickDerechoCambia && !hayClic)
        {
            Timering += Time.deltaTime;
            CambiarCursor(Timering >= 1 ? TexturaACambiarDe : TexturaAcambiar);
            if (Timering >= 2) Timering = 0;
        }
        else
        {
            Timering = 0;
        }
    }

    private void CambiarCursor(Texture2D textura)
    {
        Cursor.SetCursor(textura, Vector2.zero, CursorMode.Auto);
    }

    void OnMouseEnter()
    {
        dentro = true;
    }

    void OnMouseExit()
    {
        dentro = false;
        CambiarCursor(TexturaNormal);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out InteractuablePlayer jugador)) PlayerInt = jugador;
        if (collision.TryGetComponent(out DialogWave dialogo)) PlayerDialogo = dialogo;
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out InteractuablePlayer _)) PlayerInt = null;
        if (collision.TryGetComponent(out DialogWave _)) PlayerDialogo = null;
    }
}