using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class SlotInventario
{
    public ItemData item;
    public int cantidad;
}

public class Inventario : MonoBehaviour
{
    public Image PanelInventario;
    public ItemController itemControllerScript;

    public bool InventarioAbierto;
    private float originalSpeed;

    [SerializeField] private int maxSlots = 20;
    public List<SlotInventario> slots = new List<SlotInventario>();

    private void Start()
    {
        if (itemControllerScript == null)
        {
            Debug.Log($"{name} no tiene itemController asignado");
            //return;
        }

        if (PanelInventario == null)
        {
            Debug.LogWarning($"{name} no tiene asignado PanelInventario (el sprite del panel)");
            //por ahora esto se dejará pasar
            //return;
        }

        if (PanelInventario != null)
        {
            PanelInventario.enabled = false;
            InventarioAbierto = false;
        }
    }

    public void AbrirInventario(mainCharacter jugador)
    {
        if (jugador == null) return;

        if (InventarioAbierto == true) return;

        if (PanelInventario == null) return;

        PanelInventario.enabled = true;
        InventarioAbierto = true;

        originalSpeed = jugador._speed;
        jugador._speed = 0f;
    }

    public void CerrarInventario(mainCharacter jugador)
    {
        if (jugador == null) return;

        if (InventarioAbierto == false) return; //por si acaso xddd

        if (PanelInventario == null) return;

        PanelInventario.enabled = false;
        InventarioAbierto = false;

        jugador._speed = originalSpeed;
    }

    public bool AgregarItem(ItemData itemInfo, int cantidad)
    {
        if (itemInfo == null) return false;

        if (cantidad <= 0) return false;

        int maxStack = itemInfo.cantidadMaximaStackeable;

        if (maxStack <= 0)
        {
            maxStack = 1;
        }

        int restante = cantidad;
        int cantidadAAgregar;

        for (int i = 0; i < slots.Count; i++)
        {
            SlotInventario slot = slots[i];

            if (slot == null) continue;

            if (slot.item != itemInfo) continue;

            if (slot.cantidad >= maxStack) continue;

            int espacioLibre = maxStack - slot.cantidad;
            cantidadAAgregar = Mathf.Min(espacioLibre, restante);
            slot.cantidad += cantidadAAgregar;
            restante -= cantidadAAgregar;

            if (restante == 0) return true;
        }

        while (restante > 0)
        {
            if (slots.Count >= maxSlots)
            {
                return false;
            }

            cantidadAAgregar = Mathf.Min(maxStack, restante);
            SlotInventario nuevoSlot = new SlotInventario();
            nuevoSlot.item = itemInfo;
            nuevoSlot.cantidad = cantidadAAgregar;
            slots.Add(nuevoSlot);
            restante -= cantidadAAgregar;
        }

        return true;
    }

}
