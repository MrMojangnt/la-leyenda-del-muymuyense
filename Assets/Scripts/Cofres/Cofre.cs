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

        CofreAbierto = true;
    }

    private void DesactivarCofre()
    {
        if (CofreAbierto == false) return;

        if (canvasCofreUI == null) return;

        canvasCofreUI.enabled = false;
        CofreAbierto = false;
    }

    private bool SetearSlots()
    {
        if (slotsCofre == null)
        {
            return false;
        }

        for (int i = 0; i < TotalSlots; i++)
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