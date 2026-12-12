using System.Collections.Generic;
using NUnit.Framework.Constraints;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CursorChange : MonoBehaviour
{
    [SerializeField] private Texture2D Cursor2dNormal;
    [SerializeField] private Texture2D Cursor2dNormalPress;
    [SerializeField] private Texture2D Cursor2dHover;
    [SerializeField] private Texture2D Cursor2dHoverPress;
    
    [SerializeField] private Vector2 PuntoCursor = Vector2.zero;
    public readonly List<RaycastResult> resultados = new List<RaycastResult>();
    public Texture2D Actual;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.visible = true;
        Cursor.SetCursor(Cursor2dNormal, PuntoCursor, CursorMode.Auto);
    }

    // Update is called once per frame
    void Update()
    {
        bool presionado = Input.GetMouseButton(0);

        if (SobreElBoton())
        {
            cambiar(presionado?Cursor2dHoverPress: Cursor2dHover);
        }
        else
        {
            cambiar(presionado?Cursor2dNormalPress: Cursor2dNormal);
        }

    }
    void cambiar(Texture2D Nuevo)
    {
        if (Nuevo == Actual) return;
        Actual =Nuevo;
        Cursor.SetCursor(Nuevo, PuntoCursor, CursorMode.Auto);
    }
    bool SobreElBoton()
    {
        if (EventSystem.current == null) return false;
        var puntero= new PointerEventData(EventSystem.current)
        {
            position =Input.mousePosition
        };
        resultados.Clear();
        EventSystem.current.RaycastAll(puntero, resultados);
        if (resultados.Count == 0) return false;
        Button boton = resultados[0].gameObject.GetComponentInParent<Button>();
        return boton!=null && boton.interactable;
    }
}
