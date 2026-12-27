using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public struct SlotCofre
{
    public GameObject slotObject;
    public ItemData item;
    public Image iconoItem;
    public Button botonItem;
    public int cantidadItem;
}

public class Cofre : MonoBehaviour
{
    public bool CofreAbierto;
    private mainCharacter jugadorScript;
    public Inventario inventarioBolsa;

    public Canvas canvasCofreUI;
    public SlotCofre[] slotsCofre;

    public const int TotalSlots = 12;
    private float originalSpeed;


    private void Start()
    {
        if (SetearSlots() == false)
        {
            Debug.LogWarning($"Falta asignar algunas variables de slots dentro de {name}");
            return;
        }

        var jugadorObject = GameObject.FindGameObjectWithTag("Player");

        if (jugadorObject == null)
        {
            Debug.Log("Ponganle la tag \"Player\" al objeto del jugador");
            return;
        }


        jugadorScript = jugadorObject.GetComponent<mainCharacter>();

        if (jugadorScript == null)
        {
            jugadorScript = jugadorObject.GetComponentInChildren<mainCharacter>();
        }

        if (jugadorScript == null)
        {
            Debug.LogError("El objeto del player no tiene asignado su script de movimiento");
            return;
        }

        if (inventarioBolsa == null)
        {
            inventarioBolsa = jugadorScript.inventarioJugador;
        }

        if (inventarioBolsa == null)
        {
            Debug.LogError($"El {jugadorScript.gameObject} no tiene un inventario Asignado");
            return;
        }

        if (canvasCofreUI == null)
        {
            Debug.LogError($"No está asignado el canvas del cofre en {name}", this);
            return;
        }

        originalSpeed = jugadorScript._speed;

        canvasCofreUI.enabled = false;
        CofreAbierto = false;
    }


    private void OnMouseDown()
    {
        if (CofreAbierto == true) return;

        ActivarCofre();
    }

    private void ActivarCofre()
    {
        if (CofreAbierto == true) return; //doble verificacion xdddd

        if (canvasCofreUI == null) return;

        canvasCofreUI.enabled = true;
        CofreAbierto = true;
    }

    private void DesactivarCofre()
    {
        if (CofreAbierto == false) return;

        if (canvasCofreUI == null) return;

        canvasCofreUI.enabled = false;
        CofreAbierto = false;
    }

    private void SetearBotones()
    {
        if (slotsCofre == null) return;

        for (int i = 0; i < TotalSlots; i++)
        {
            int indice = i;
            slotsCofre[i].botonItem.onClick.RemoveAllListeners();
            slotsCofre[i].botonItem.onClick.AddListener(delegate
            {
                OnClickSlotCofre(indice);
            });
        }
    }

    private void OnClickSlotCofre(int indice)
    {
        if (indice < 0 || indice >= slotsCofre.Length)
        {
            return;
        }

        SlotCofre slot = slotsCofre[indice];

        if (slot.item != null && slot.cantidadItem > 0)
        {
            DesequiparAInventario(indice);
            return;
        }

        EquiparItemSelected(indice);
    }

    private bool EquiparItemSelected(int indice)
    {
        if (inventarioBolsa == null)
        {
            return false;
        }

        if (inventarioBolsa.InventarioAbierto == true)
        {
            return false;
        }

        int indiceBolsa = inventarioBolsa.indiceItemSelected;

        bool itemGuardado;//para mantener la logica de acceso rapido

        itemGuardado = EquiparDesdeInventario(inventarioBolsa.indiceItemSelected, indice);

        if (itemGuardado == true)
        {
            inventarioBolsa.IrAItemSiguiente();
        }

        return itemGuardado;
    }

    public bool EquiparDesdeInventario(int indiceSlotInventario, int indiceSlotCofre)
    {
        if (inventarioBolsa == null || inventarioBolsa.slots == null)
        {
            return false;
        }

        if (inventarioBolsa.InventarioAbierto == true)
        {
            return false;
        }

        if (indiceSlotInventario < 0 || indiceSlotInventario >= inventarioBolsa.slots.Count)
        {
            return false;
        }

        if (slotsCofre == null || indiceSlotCofre < 0 || indiceSlotCofre >= slotsCofre.Length)
        {
            return false;
        }

        SlotInventario inventarioOrigen = inventarioBolsa.slots[indiceSlotInventario];
        SlotCofre inventarioDestino = inventarioDestino = slotsCofre[indiceSlotCofre];

        if (inventarioOrigen == null || inventarioOrigen.item == null || inventarioOrigen.cantidad <= 0)
        {
            return false;
        }

        if (inventarioDestino.item != null)
        {
            inventarioBolsa.AgregarItem(inventarioDestino.item, 1);
            inventarioDestino.item = null;
            inventarioDestino.cantidadItem = 0;
        }

        inventarioDestino.item = inventarioOrigen.item;
        inventarioDestino.cantidadItem++;

        inventarioOrigen.cantidad -= 1;
        if (inventarioOrigen.cantidad <= 0)
        {
            inventarioBolsa.slots.RemoveAt(indiceSlotInventario);
        }

        SetearSlots();
        return true;
    }

    public bool DesequiparAInventario(int indice)
    {
        if (inventarioBolsa == null || slotsCofre == null)
        {
            return false;
        }

        if (indice < 0 || indice >= slotsCofre.Length)
        {
            return false;
        }

        SlotCofre inventarioOrigen =slotsCofre[indice];
        if (inventarioOrigen.item == null || inventarioOrigen.cantidadItem <= 0)
        {
            return false;
        }

        inventarioBolsa.AgregarItem(inventarioOrigen.item, inventarioOrigen.cantidadItem);
        inventarioOrigen.item = null;
        inventarioOrigen.cantidadItem = 0;

        SetearSlots();
        return true;
    }

    private bool SetearSlots()
    {
        if (slotsCofre == null)
        {
            return false;
        }

        for (int i = 0; i < slotsCofre.Length; i++)
        {
            SlotCofre slot = slotsCofre[i];
            //lol eso no me deja
            // if (slot == null) continue;

            if (slot.iconoItem == null) continue;

            if (slot.item && slot.cantidadItem > 0)
            {
                slot.cantidadItem++;
                slot.iconoItem.sprite = slot.item.iconoItem;
                slot.iconoItem.enabled = true;
            }
            else
            {
                slot.item = null;
                slot.cantidadItem = 0;
                slot.iconoItem.sprite = null;
                slot.iconoItem.enabled = false;
            }
        }

        return true;
    }
}