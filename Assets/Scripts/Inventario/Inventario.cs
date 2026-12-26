using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;

[Serializable]
public class SlotInventario
{
    public ItemData item;
    public int cantidad;
}

public class Inventario : MonoBehaviour
{
    public Image PanelBolsaInventario;
    public Image iconoItem;
    public TMP_Text textoCantidadItem;
    public Sprite[] spritesBolsaInventario;

    private float tiempoPorFrameInventario = 0.04f;

    private int maxSlots = 16;
    public List<SlotInventario> slots = new List<SlotInventario>();
    public int indiceItemSelected = 0;
    public bool InventarioAbierto;

    private float originalSpeed;
    private bool cambiandoItem;

    private void Start()
    {
        if (PanelBolsaInventario != null)
        {
            PanelBolsaInventario.enabled = true;
        }

        InventarioAbierto = false;
    }

    private void Update()
    {
        if (InventarioAbierto == false)
        {
            return;
        }

        if (cambiandoItem == true)
        {
            return;
        }

        var teclado = Keyboard.current;
        if (teclado == null)
        {
            return;
        }

        if (teclado.iKey.wasPressedThisFrame == true)
        {
            IrAItemAnterior();
            return;
        }

        if (teclado.pKey.wasPressedThisFrame == true)
        {
            IrAItemSiguiente();
            return;
        }
    }

    public void AbrirInventario(mainCharacter jugador)
    {
        if (jugador == null) return;
        if (InventarioAbierto == true) return;
        if (PanelBolsaInventario == true) return;

        PanelBolsaInventario.enabled = true;
        InventarioAbierto = true;

        originalSpeed = jugador._speed;
        jugador._speed = 0f;

        SetearInventario();
    }

    public void IrAItemAnterior()
    {
        if (slots.Count <= 1)
        {
            return;
        }

        int nuevoIndice = indiceItemSelected - 1;
        if (nuevoIndice < 0)
        {
            nuevoIndice = slots.Count - 1;
        }

        StartCoroutine(CambiarSlot(nuevoIndice));
    }

    public void IrAItemSiguiente()
    {
        if (slots.Count <= 1)
        {
            return;
        }

        int nuevoIndice = indiceItemSelected + 1;
        if (nuevoIndice >= slots.Count)
        {
            nuevoIndice = 0;
        }

        StartCoroutine(CambiarSlot(nuevoIndice));
    }

    public SlotInventario ObtenerSlotActual()
    {
        if (slots.Count == 0)
        {
            return null;
        }

        if (indiceItemSelected < 0)
        {
            indiceItemSelected = 0;
        }

        if (indiceItemSelected >= slots.Count)
        {
            indiceItemSelected = slots.Count - 1;
        }

        return slots[indiceItemSelected];
    }

    public bool AgregarItem(ItemData itemInfo, int cantidad)
    {
        if (itemInfo == null) return false;
        if (cantidad <= 0) return false;

        bool isEmpty = false;
        if (slots.Count == 0)
        {
            isEmpty = true;
        }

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

            if (restante == 0)
            {
                if (InventarioAbierto == true)
                {
                    SetearInventario();
                }

                return true;
            }
        }

        while (restante > 0)
        {
            if (slots.Count >= maxSlots)
            {
                if (InventarioAbierto == true)
                {
                    SetearInventario();
                }

                return false;
            }

            cantidadAAgregar = Mathf.Min(maxStack, restante);
            SlotInventario nuevoSlot = new SlotInventario();
            nuevoSlot.item = itemInfo;
            nuevoSlot.cantidad = cantidadAAgregar;
            slots.Add(nuevoSlot);
            restante -= cantidadAAgregar;
        }

        if (isEmpty == true)
        {
            indiceItemSelected = 0;
        }

        if (InventarioAbierto == true)
        {
            SetearInventario();
        }

        return true;
    }

    private IEnumerator CambiarSlot(int nuevoIndice)
    {
        cambiandoItem = true;

        if (iconoItem != null)
        {
            iconoItem.enabled = false;
        }

        if (textoCantidadItem != null)
        {
            textoCantidadItem.text = "";
        }

        if (PanelBolsaInventario != null && spritesBolsaInventario != null && spritesBolsaInventario.Length > 0)
        {
            for (int i = spritesBolsaInventario.Length -1; i >=0; i--)
            {
                PanelBolsaInventario.sprite = spritesBolsaInventario[i];
                yield return new WaitForSeconds(tiempoPorFrameInventario);
            }
        }

        indiceItemSelected = nuevoIndice;

        if(PanelBolsaInventario != null && spritesBolsaInventario != null && spritesBolsaInventario.Length > 0)
        {
            for(int i = 0; i< spritesBolsaInventario.Length; i++)
            {
                PanelBolsaInventario.sprite = spritesBolsaInventario[i];
                yield return new WaitForSeconds(tiempoPorFrameInventario);
            }
        }

        SetearInventario();
        cambiandoItem = false;
    }

    private void SetearInventario()
    {
        if (InventarioAbierto == false)
        {
            if (iconoItem != null)
            {
                iconoItem.enabled = false;
            }

            if (textoCantidadItem != null)
            {
                textoCantidadItem.text = "";
            }

            return;
        }

        SlotInventario slotActual = ObtenerSlotActual();

        if (slotActual == null || slotActual.item == null)
        {
            if (iconoItem != null)
            {
                iconoItem.enabled = false;
                iconoItem.sprite = null;
            }

            if (textoCantidadItem != null)
            {
                textoCantidadItem.text = "";
            }

            if (PanelBolsaInventario != null && spritesBolsaInventario.Length > 0)
            {
                PanelBolsaInventario.sprite = spritesBolsaInventario[0];
            }
        }
    }

}