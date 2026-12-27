using UnityEngine;
using UnityEngine.InputSystem;

public class AgarrarItem : MonoBehaviour
{
    public GameObject jugador;
    public Transform jugadorParent;
    public Collider2D colliderItem;
    public bool agarrado;
    [SerializeField] private float distanciaParaAgarrarItem;

    private Camera camaraPrincipal;
    private ItemController itemControllerScript;
    private Inventario inventarioJugador;

    private void Start()
    {
        if (SetearVariables() == false)
        {
            Debug.LogError($"Hay variables nulas en {gameObject.name}");
            return;
        }

        agarrado = false;
    }

    private void Update()
    {
        if (agarrado == true)
        {
            if (colliderItem != null)
            {
                colliderItem.enabled = false;
            }

            return;
        }

        OnMouseRightDown();
    }

    private bool ComprobarPuntero()
    {
        if (Mouse.current == null || Mouse.current.rightButton == null)
        {
            return false;
        }

        if (camaraPrincipal == null)
        {
            camaraPrincipal = Camera.main;
        }

        if (camaraPrincipal == null)
        {
            return false;
        }

        Vector3 mousePos = Mouse.current.position.ReadValue();
        mousePos.z = Mathf.Abs(camaraPrincipal.transform.position.z - transform.position.z);

        var pointer = camaraPrincipal.ScreenToWorldPoint(mousePos);
        var puntoColision = Physics2D.OverlapPoint(pointer);

        if (puntoColision == null)
        {
            return false;
        }

        if (puntoColision == colliderItem)
        {
            return true;
        }

        if (puntoColision.gameObject == gameObject)
        {
            return true;
        }

        return false;
    }

    public void OnMouseRightDown()
    {
        if (Mouse.current == null || Mouse.current.rightButton == null) return;

        if (Mouse.current.rightButton.wasPressedThisFrame == false) return;

        if (ComprobarPuntero() == false) return;

        if (jugadorParent == null) return;

        if (MyUtilities.VerificarDistancia(jugadorParent.gameObject, gameObject, distanciaParaAgarrarItem) == false) return;
    
        if (itemControllerScript == null) return;

        if (inventarioJugador == null) return;

        if (itemControllerScript.SePuedeRecoger(inventarioJugador.gameObject) == false) return;

        AgarrarXItem();
    }

    private void AgarrarXItem()
    {
        agarrado = true;

        if(colliderItem != null)
        {
            colliderItem.enabled = false;
        }

        Destroy(gameObject);
    }


    private bool SetearVariables()// las validaciones
    {
        camaraPrincipal = Camera.main;

        if (camaraPrincipal == null)
        {
            Debug.LogError("No hay cámara principal xddd");
            return false;
        }

        itemControllerScript = GetComponent<ItemController>();
        if (itemControllerScript == null)
        {
            itemControllerScript = GetComponentInChildren<ItemController>();
        }
        if (itemControllerScript == null)
        {
            itemControllerScript = GetComponentInParent<ItemController>();
        }

        if (itemControllerScript == null)
        {
            Debug.LogWarning($"Hace falta un ItemController en {name}");
            return false;
        }

        //jugador
        if (jugador == null || jugador.CompareTag("Player") == false)
        {
            jugador = GameObject.FindGameObjectWithTag("Player");
        }

        if (jugador == null)
        {
            Debug.LogWarning($"Hace falta el jugador en [{name}] xd");
            return false;
        }

        //jugadorParent
        if (jugadorParent == null)
        {
            jugadorParent = jugador.transform.root;
        }

        if (jugadorParent == null)
        {
            Debug.LogError($"No está asignado el transform del jugador");
            return false;
        }

        inventarioJugador = jugador.GetComponent<Inventario>();
        if (inventarioJugador == null)
        {
            inventarioJugador = jugador.GetComponentInChildren<Inventario>();
        }

        if (inventarioJugador == null)
        {
            inventarioJugador = jugador.GetComponentInParent<Inventario>();
        }

        if (inventarioJugador == null)
        {
            Debug.LogError($"El jugador no tiene inventario xd");
            return false;
        }

        //distancia
        if (distanciaParaAgarrarItem == 0)
        {
            distanciaParaAgarrarItem = 1.1f;
        }

        //collider
        if (colliderItem == null)
        {
            colliderItem = gameObject.GetComponent<Collider2D>();
        }

        if (colliderItem == null)
        {
            colliderItem = gameObject.GetComponentInChildren<Collider2D>();
        }

        if (colliderItem == null)
        {
            colliderItem = gameObject.GetComponentInParent<Collider2D>();
        }

        if (colliderItem == null)
        {
            Debug.LogError($"{gameObject.name} no tiene un collider2D");
            return false;
        }

        return true;
    }
}