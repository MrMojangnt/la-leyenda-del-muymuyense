using UnityEngine;
using UnityEngine.InputSystem;

public class AgarrarItem: MonoBehaviour
{
    public GameObject jugador;
    public Transform jugadorParent;
    public Collider2D colliderItem;
    public bool agarrado;
    private float Distancia;

    private void Start()
    {
        jugador = GameObject.FindGameObjectWithTag("Player");

        if(jugador == null) return;

        jugadorParent = jugador.transform.root;
        if(jugadorParent == null) return;
        

        colliderItem = gameObject.GetComponent<Collider2D>();
        if(colliderItem == null) colliderItem = gameObject.GetComponentInChildren<Collider2D>();
        if(colliderItem == null) colliderItem = gameObject.GetComponentInParent<Collider2D>();       
        if(colliderItem == null)
        {
            Debug.Log("Por ahora esto sirve con collider así que no seás caballo y ponele su collider component");
            return;
        }
    }

    private void Update()
    {
        if(agarrado == true)
        {
            colliderItem.enabled = false;
            return;
        }
        else
        {
            colliderItem.enabled = true;
        }
        OnMouseRightDown();
    }

    private bool ComprobarPuntero()
    {
        if(Mouse.current.rightButton == null) return false;
        Vector3 mousePos = Mouse.current.position.ReadValue();
        mousePos.z = Camera.main.nearClipPlane;

        var pointer = Camera.main.ScreenToWorldPoint(mousePos);

        var punto = Physics2D.OverlapPoint(pointer);
        if(punto == null) return false;

        if(punto.transform.root == transform.root) return true;
        else{return false;}
    }

    private void OnMouseRightDown()
    {       
        if(ComprobarPuntero() == false) return;

        if(CalcularDistancia() == false) return;
        


        if(Mouse.current != null && Mouse.current.rightButton.isPressed == true)
        {
            
            agarrado = true;
            transform.SetParent(jugadorParent);
        }
    }

    private bool CalcularDistancia()
    {
        Vector3 itemPos = transform.position;
        Vector3 jugadorPos = jugadorParent.transform.position;

        Distancia = Vector3.Distance(itemPos, jugadorPos);

        if(Distancia < 1)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

}