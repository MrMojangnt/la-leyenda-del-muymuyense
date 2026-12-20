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
        camaraPrincipal = Camera.main;
        itemControllerScript = GetComponent<ItemController>();
        if (itemControllerScript == null) itemControllerScript = GetComponentInChildren<ItemController>();

        if (itemControllerScript == null) itemControllerScript = GetComponentInParent<ItemController>();

        if (itemControllerScript == null)
        {
            Debug.LogWarning($"Hace falta un ItemController en {name}");
        }

        if (jugador == null || jugador.CompareTag("Player") == false)
        {
            jugador = GameObject.FindGameObjectWithTag("Player");
        }

        if (jugador == null)
        {
            Debug.LogWarning($"Hace falta el jugador en [{name}], xd");
            return;
        }

        jugadorParent = jugador.transform.root;


        inventarioJugador = jugador.GetComponent<Inventario>();
        if (inventarioJugador == null) inventarioJugador = jugador.GetComponentInChildren<Inventario>();

        if (inventarioJugador == null) inventarioJugador = jugador.GetComponentInParent<Inventario>();

        if (inventarioJugador == null) Debug.LogWarning($"No hay un \"Inventario\" en {name}");


        if (distanciaParaAgarrarItem == 0)
        {
            distanciaParaAgarrarItem = 1.1f;
        }

        colliderItem = gameObject.GetComponent<Collider2D>();

        if (colliderItem == null) colliderItem = GetComponentInChildren<Collider2D>();

        if (colliderItem == null) colliderItem = GetComponentInParent<Collider2D>();

        if (colliderItem == null)
        {
            Debug.LogWarning($"Hace falta un collider en [{name}] xd");
            return;
        }
    }

    private void Update()
    {
        if (agarrado == true)
        {
            if (colliderItem != null) colliderItem.enabled = false;
            return;
        }

        if (colliderItem != null) colliderItem.enabled = true;

        OnMouseRightDown();
    }

    private bool ComprobarPuntero()
    {
        if (Mouse.current == null || Mouse.current.rightButton == null) return false;

        if (camaraPrincipal == null) camaraPrincipal = Camera.main;
        if (camaraPrincipal == null) return false;

        Vector3 mousePos = Mouse.current.position.ReadValue();
        mousePos.z = Mathf.Abs(camaraPrincipal.transform.position.z - transform.position.z);

        var pointer = camaraPrincipal.ScreenToWorldPoint(mousePos);

        var puntoColision = Physics2D.OverlapPoint(pointer);

        if (puntoColision == null) return false;

        if (puntoColision.transform.root == transform.root) return true;
        else { return false; }

    }

    public void OnMouseRightDown()
    {
        if (Mouse.current == null || Mouse.current.rightButton == null) return;

        if (Mouse.current.rightButton.wasPressedThisFrame == false) return;

        if (ComprobarPuntero() == false) return;

        if (jugadorParent == null) return;

        if (MyUtilities.VerificarDistancia(jugadorParent.gameObject, gameObject, distanciaParaAgarrarItem) == false) return;

        if (itemControllerScript == null) return;

        if(inventarioJugador == null) return;

        if(itemControllerScript.SePuedeRecoger(inventarioJugador.gameObject) == false) return;

        AgarrarXItem();
    }

    private void AgarrarXItem()
    {
        agarrado = true;
        Destroy(gameObject);
        //transform.SetParent(jugadorParent);
    }

}