using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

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
        SetearSlots();

        canvasCofreUI.enabled = false;
        CofreAbierto = false;
    }


    private void OnMouseDown()
    {
        if (CofreAbierto == true) return;

        ActivarCofre();
    }

    private void Update()
    {
        var teclado = Keyboard.current;

        if (teclado == null) return;

        if (teclado.escapeKey.wasPressedThisFrame && CofreAbierto)
        {
            DesactivarCofre();
        }
    }

    public void ActivarCofre()
    {
        if (CofreAbierto == true) return; //doble verificacion xdddd

        if (canvasCofreUI == null) return;

        if (jugadorScript != null)
        {
            jugadorScript._speed = 0f;
        }
        UIState.UIsAbiertas++;

        canvasCofreUI.enabled = true;
        CofreAbierto = true;
        SetearSlots();
    }

    public void DesactivarCofre()
    {
        if (CofreAbierto == false) return;

        if (canvasCofreUI == null) return;

        canvasCofreUI.enabled = false;
        CofreAbierto = false;

        if (jugadorScript != null)
        {
            jugadorScript._speed = originalSpeed;
        }

        jugadorScript._speed = originalSpeed;
        UIState.UIsAbiertas--;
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
            if (inventarioBolsa != null && inventarioBolsa.InventarioAbierto == true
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

        if (inventarioBolsa.InventarioAbierto == false)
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
        if (itemGuardado == false)
        {
            return false;
        }

        if (inventarioBolsa.slots.Count == 0)
        {
            inventarioBolsa.indiceItemSelected = 0;
            inventarioBolsa.AnimarCambioSlot(0);
            return true;
        }

        SetearIndiceSelected();
        inventarioBolsa.AnimarCambioSlot(inventarioBolsa.indiceItemSelected);
        return true;
    }

    public bool EquiparDesdeInventario(int indiceSlotInventario, int indiceSlotCofre)
    {
        if (inventarioBolsa == null || inventarioBolsa.slots == null)
        {
            return false;
        }

        if (inventarioBolsa.InventarioAbierto == false)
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
        if (inventarioOrigen == null || inventarioOrigen.item == null || inventarioOrigen.cantidad <= 0)
        {
            return false;
        }

        SlotCofre inventarioDestino = slotsCofre[indiceSlotCofre];

        if (inventarioDestino.item != null && inventarioDestino.cantidadItem > 0)
        {
            if (inventarioDestino.item == inventarioOrigen.item)
            {
                inventarioDestino.cantidadItem += 1;
            }
            else
            {
                inventarioBolsa.AgregarItem(inventarioDestino.item, inventarioDestino.cantidadItem);
                inventarioDestino.item = inventarioOrigen.item;
                inventarioDestino.cantidadItem = 1;
            }
        }
        else
        {
            inventarioDestino.item = inventarioOrigen.item;
            inventarioDestino.cantidadItem = 1;
        }

        slotsCofre[indiceSlotCofre] = inventarioDestino;

        inventarioOrigen.cantidad -= 1;
        if (inventarioOrigen.cantidad <= 0)
        {
            inventarioBolsa.slots.RemoveAt(indiceSlotInventario);
            SetearIndiceSelected();
        }

        SetearSlots();
        if (inventarioBolsa.InventarioAbierto == true)
        {
            inventarioBolsa.SetearInventario();
        }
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
        slotsCofre[indice] = inventarioOrigen;

        SetearSlots();
        if (inventarioBolsa.InventarioAbierto == true)
        {
            inventarioBolsa.SetearInventario();
        }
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
            if (slot.iconoItem == null) continue;

            if (slot.item != null && slot.cantidadItem > 0)
            {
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

            slotsCofre[i] = slot;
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