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
        NormalizarSlots();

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

        SetearBotones();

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

        jugadorScript._speed = 0f;
        canvasCofreUI.enabled = true;
        CofreAbierto = true;
        SetearSlots();
    }

    private void DesactivarCofre()
    {
        if (CofreAbierto == false) return;

        if (canvasCofreUI == null) return;

        canvasCofreUI.enabled = false;
        CofreAbierto = false;
        jugadorScript._speed = originalSpeed;
    }

    private void SetearBotones()
    {
        if (slotsCofre == null) return;

        for (int i = 0; i < slotsCofre.Length; i++)
        {
            Button boton = slotsCofre[i].botonItem;
            if (boton == null)
            {
                continue;
            }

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
        if (slotsCofre == null || indice < 0 || indice >= slotsCofre.Length)
        {
            return;
        }

        SlotCofre slot = slotsCofre[indice];
        if (slot.item != null && slot.cantidadItem > 0)
        {
            if (inventarioBolsa != null && inventarioBolsa.InventarioAbierto == false
            && VerificarItemRepetido(inventarioBolsa.indiceItemSelected, indice) == true)
            {
                EquiparItemSelected(indice);
                return;
            }

            DesequiparAInventario(indice);
            return;
        }

        EquiparItemSelected(indice);
    }

    private bool VerificarItemRepetido(int indiceSlotInventario, int indiceSlotCofre)
    {
        if (inventarioBolsa == null || inventarioBolsa.slots == null)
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

        SlotCofre slotCofre = slotsCofre[indiceSlotCofre];
        SlotInventario slotInventario = inventarioBolsa.slots[indiceSlotInventario];

        if (slotCofre.item == null || slotInventario == null || slotInventario.item == null)
        {
            return false;
        }


        return slotCofre.item == slotInventario.item;
    }

    private bool EquiparItemSelected(int indice)
    {
        if (inventarioBolsa == null || inventarioBolsa.slots == null)
        {
            return false;
        }

        if (inventarioBolsa.InventarioAbierto == true)
        {
            return false;
        }

        int indiceBolsa = inventarioBolsa.indiceItemSelected;
        if (indiceBolsa < 0 || indiceBolsa >= inventarioBolsa.slots.Count)
        {
            return false;
        }

        bool itemGuardado;//para mantener la logica de acceso rapido

        itemGuardado = EquiparDesdeInventario(indiceBolsa, indice);

        if (itemGuardado == true && inventarioBolsa.slots[indiceBolsa].item == null)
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
            SetearIndiceSelected();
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

        SlotCofre inventarioOrigen = slotsCofre[indice];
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

    private void SetearIndiceSelected()
    {
        if (inventarioBolsa == null || inventarioBolsa.slots == null)
        {
            return;
        }

        if (inventarioBolsa.slots.Count == 0)
        {
            inventarioBolsa.indiceItemSelected = 0;
            return;
        }

        if (inventarioBolsa.indiceItemSelected >= inventarioBolsa.slots.Count)
        {
            inventarioBolsa.indiceItemSelected = inventarioBolsa.slots.Count - 1;
        }

        if (inventarioBolsa.indiceItemSelected < 0)
        {
            inventarioBolsa.indiceItemSelected = 0;
        }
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

    private void NormalizarSlots()
    {
        if (slotsCofre == null)
        {
            slotsCofre = new SlotCofre[TotalSlots];
            return;
        }

        if (slotsCofre.Length == TotalSlots)
        {
            return;
        }

        SlotCofre[] nuevoArray = new SlotCofre[TotalSlots];
        int limite = slotsCofre.Length;
        if (limite > TotalSlots)
        {
            limite = TotalSlots;
        }

        for (int i = 0; i < limite; i++)
        {
            nuevoArray[i] = slotsCofre[i];
        }

        slotsCofre = nuevoArray;
    }
}