using UnityEngine;

public class DetectarColisionMousePadre : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public CursorChangeOnPass Cursore;
    void Start()
    {
        Cursore = GetComponentInChildren<CursorChangeOnPass>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnMouseEnter()
    {
        Cursore.dentro = true;
    }
    void OnMouseExit()
    {
        Cursore.dentro = false;
        Cursor.SetCursor(Cursore.TexturaNormal, Vector2.zero, CursorMode.Auto);
    }
}
