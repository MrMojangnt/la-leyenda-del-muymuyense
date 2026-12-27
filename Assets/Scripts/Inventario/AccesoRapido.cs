using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum TipoSlotAccesoRapido
{
    Casco,
    Pechera,
    Pantalones,
    Botas,
    Pocion,
    Arma
}

[Serializable]
public class SlotAccesoRapido
{
    public TipoSlotAccesoRapido tipoSlot;
    public ItemData item;
    public int cantidadItem;
    public Button boton;
    public Image iconoItem;
}

public class AccesoRapido : MonoBehaviour
{
    public Inventario inventarioBolsa;
    public mainCharacter jugador;
    public SlotAccesoRapido[] slotsAccesoRapido;

    private GameObject playerObject;

    private void Start()
    {
        playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject == null)
        {
            Debug.LogWarning("El objeto del jugador no tiene la tag asignada y no se puede abrir el inventario de acceso rapido");
            return;
        }

        if (jugador == null)
        {
            jugador = playerObject.GetComponent<mainCharacter>();
        }

        if (inventarioBolsa == null)
        {
            if (jugador != null && jugador.inventarioJugador != null)
            {
                inventarioBolsa = jugador.inventarioJugador;
            }
            else
            {
                inventarioBolsa = FindAnyObjectByType<Inventario>();
            }
        }

        SetearSlots();
    }

    public bool EquiparDesdeInventario(int indiceSlotInventario, int indiceSlotAccesoRapido)
    {
        if (inventarioBolsa == null || inventarioBolsa.slots == null)
        {
            return false;
        }

        if (indiceSlotInventario < 0 || indiceSlotInventario >= inventarioBolsa.slots.Count)
        {
            return false;
        }

        if (slotsAccesoRapido == null || indiceSlotAccesoRapido < 0 || indiceSlotAccesoRapido >= slotsAccesoRapido.Length)
        {
            return false;
        }

        SlotInventario inventarioOrigen = inventarioBolsa.slots[indiceSlotInventario];
        SlotAccesoRapido inventarioDestino = slotsAccesoRapido[indiceSlotAccesoRapido];

        if (inventarioOrigen == null || inventarioOrigen.item == null || inventarioOrigen.cantidad <= 0)
        {
            return false;
        }

        if (inventarioDestino.item != null)
        {
            inventarioBolsa.AgregarItem(inventarioDestino.item, inventarioDestino.cantidadItem);
            inventarioDestino.item = null;
            inventarioDestino.cantidadItem = 0;
        }

        inventarioDestino.item = inventarioOrigen.item;
        inventarioDestino.cantidadItem = 1;

        inventarioOrigen.cantidad -= 1;
        if (inventarioOrigen.cantidad <= 0)
        {
            inventarioBolsa.slots.RemoveAt(indiceSlotInventario);

        }

        SetearSlots();
        return true;
    }

    private void SetearSlots()
    {
        if (slotsAccesoRapido == null)
        {
            return;
        }

        for (int i = 0; i < slotsAccesoRapido.Length; i++)
        {
            SlotAccesoRapido slot = slotsAccesoRapido[i];
            if (slot == null) continue;

            if (slot.iconoItem != null)
            {
                slot.iconoItem.sprite = slot.item.iconoItem;
                slot.iconoItem.enabled = true;
            }
            else
            {
                slot.iconoItem.sprite = null;
                slot.iconoItem.enabled = false;
            }
        }

    }
}