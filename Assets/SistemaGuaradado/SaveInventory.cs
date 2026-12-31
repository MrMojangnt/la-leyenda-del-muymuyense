using System;
using System.Collections.Generic;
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

    public override string Capture()
    {
        throw new NotImplementedException();
    }

    public override void Restore(string json)
    {
        throw new NotImplementedException();
    }
}