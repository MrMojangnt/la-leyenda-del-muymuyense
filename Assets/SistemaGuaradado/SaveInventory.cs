using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using Unity.VisualScripting;
using UnityEngine;

public class SaveInventory : SaveableBehaviour
{
    [Serializable]
    private struct SavedSlot
    {
        public string itemID;
        public int cantidad;
    }

    [Serializable]
    private struct SavedQuickSlot //para el acceso rapido
    {
        public TipoSlotAccesoRapido tipoSlot;
        public string itemID;
        public int cantidadItem;
    }

    [Serializable]
    private struct Payload
    {
        public int indiceItemSelected;
        public List<SavedSlot> slots;
        public List<SavedQuickSlot> quickSlots;
    }

    public ItemCatalog catalog;
    public Inventario inventario;
    public AccesoRapido accesoRapido;

    private void BuscarInventarios(string tipoInv)
    {
        var player = GameObject.FindGameObjectWithTag("Player");
        if (tipoInv == "quick")
        {
            accesoRapido = player.GetComponentInChildren<AccesoRapido>();
            if (accesoRapido == null)
            {
                Debug.LogError($"El jugador no tiene el objeto hijo que contiene el script del acceso rapido, o tal vez no tiene el prefab");
                return;
            }
        }
        else
        {
            inventario = player.GetComponentInChildren<Inventario>();
            if (inventario == null)
            {
                Debug.LogError($"El jugador no tiene el objeto hijo que contiene el script del inventario, o tal vez no tiene el prefab");
                return;
            }
        }
    }

    public override string Capture()
    {
        if (inventario == null)
        {
            BuscarInventarios("inv");
        }

        if (accesoRapido == null)
        {
            BuscarInventarios("quick");
        }
        int indice = 0;
        if (inventario != null)
        {
            indice = inventario.indiceItemSelected;
        }

        var Payload = new Payload
        {
            indiceItemSelected = indice,
            slots = new List<SavedSlot>(),
            quickSlots = new List<SavedQuickSlot>()
        };

        if (inventario != null && inventario.slots != null)
        {
            foreach (var i in inventario.slots)
            {
                if (i == null || i.item == null || i.cantidad <= 0) continue;
                Payload.slots.Add(new SavedSlot
                {
                    itemID = i.item.itemID,
                    cantidad = i.cantidad
                });
            }
        }

        if (accesoRapido != null && accesoRapido.slotsAccesoRapido != null)
        {
            foreach (var i in accesoRapido.slotsAccesoRapido)
            {
                if (i == null || i.item == null || i.cantidadItem <= 0) continue;
                Payload.quickSlots.Add(new SavedQuickSlot
                {
                    tipoSlot = i.tipoSlot,
                    itemID = i.item.itemID,
                    cantidadItem = i.cantidadItem
                });
            }
        }

        return JsonUtility.ToJson(Payload);
    }

    public override void Restore(string json)
    {
        if (string.IsNullOrEmpty(json) || catalog == null) return;

        var Payload = JsonUtility.FromJson<Payload>(json);

        if (inventario != null)
        {
            inventario.slots.Clear();
            if (Payload.slots != null)
            {
                foreach (var i in Payload.slots)
                {
                    var item = catalog.Get(i.itemID);
                    if (item == null || i.cantidad <= 0) continue;

                    inventario.slots.Add(new SlotInventario
                    {
                        item = item,
                        cantidad = i.cantidad
                    });
                }
            }

            if (inventario.InventarioAbierto)
            {
                inventario.SetearInventario();
            }
        }

        if (accesoRapido != null && accesoRapido.slotsAccesoRapido != null && Payload.quickSlots != null)
        {
            for (int i = 0; i < AccesoRapido.TotalSlots; i++)
            {
                var target = accesoRapido.slotsAccesoRapido[i];
                var saved = Payload.quickSlots[i];

                if (target == null) continue;
                if (saved.tipoSlot != target.tipoSlot) continue;

                var item = catalog.Get(saved.itemID);

                if (item != null && saved.cantidadItem > 0)
                {
                    target.item = item;
                    target.cantidadItem = 1;
                }
                else
                {
                    target.item = null;
                    target.cantidadItem = 0;
                }
            }
        }

        accesoRapido.SendMessage("SetearSlots", SendMessageOptions.DontRequireReceiver);
        if (accesoRapido.jugador != null)
        {
            accesoRapido.jugador.VerificarArma();
        }
    }
}