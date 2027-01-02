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

    [SerializeField] public mainCharacter player;

    private float tiempoPorFrameInventario = 0.04f;

    private int maxSlots = 16;
    public List<SlotInventario> slots = new List<SlotInventario>();
    public int indiceItemSelected = 0;
    public bool InventarioAbierto;

    private float originalSpeed;
    private bool cambiandoItem;

    private Coroutine rutinaCambioSlot;

    private void Start()
    {
        if (PanelBolsaInventario != null)
        {
            PanelBolsaInventario.enabled = false;
        }

        InventarioAbierto = false;

        SetearInventario();
    }

    private void Update()
    {
        if (cambiandoItem == true)
        {
            return;
        }

        var teclado = Keyboard.current;
        if (teclado == null)
        {
            return;
        }

        if (teclado.eKey.wasPressedThisFrame && InventarioAbierto == false)
        {
            AbrirInventario(player);
        }

        if (InventarioAbierto == false)
        {
            return;
        }

        if (teclado.escapeKey.wasPressedThisFrame || teclado.eKey.wasPressedThisFrame
        && InventarioAbierto == true)
        {
            CerrarInventario(player);
        }

        if (teclado.iKey.wasPressedThisFrame == true && InventarioAbierto == true)
        {
            IrAItemAnterior();
            return;
        }

        if (teclado.pKey.wasPressedThisFrame == true && InventarioAbierto == true)
        {
            IrAItemSiguiente();
            return;
        }

    }

    public void AbrirInventario(mainCharacter jugador)
    {
        if (jugador == null) return;
        if (InventarioAbierto == true) return;
        if (PanelBolsaInventario == null) return;
        if (cambiandoItem == true) return;
        UIState.UIsAbiertas++;

        InventarioAbierto = true;
        originalSpeed = jugador._speed;
        jugador._speed = 0f;

        StartCoroutine(AbrirInventarioAnimado());
    }

    public void CerrarInventario(mainCharacter jugador)
    {
        if (jugador == null) return;
        if (InventarioAbierto == false) return;
        if (PanelBolsaInventario == null) return;
        if (cambiandoItem == true) return;

        StartCoroutine(CerrarInventarioAnimado());
        UIState.UIsAbiertas--;
    }

    private IEnumerator AbrirInventarioAnimado()
    {
        cambiandoItem = true;

        PanelBolsaInventario.enabled = true;

        if (iconoItem != null)
        {
            iconoItem.enabled = false;
        }

        if (textoCantidadItem != null)
        {
            textoCantidadItem.text = "";
        }

        if (spritesBolsaInventario != null && spritesBolsaInventario.Length > 0)
        {
            for (int i = 0; i < spritesBolsaInventario.Length; i++)
            {
                if (spritesBolsaInventario[i] != null)
                {
                    PanelBolsaInventario.sprite = spritesBolsaInventario[i];
                }

                yield return new WaitForSeconds(tiempoPorFrameInventario);
            }
        }

        cambiandoItem = false;
        SetearInventario();
    }

    private IEnumerator CerrarInventarioAnimado()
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

        if (spritesBolsaInventario != null && spritesBolsaInventario.Length > 0)
        {
            for (int i = spritesBolsaInventario.Length - 1; i >= 0; i--)
            {
                PanelBolsaInventario.sprite = spritesBolsaInventario[i];
                yield return new WaitForSeconds(tiempoPorFrameInventario);
            }
        }

        PanelBolsaInventario.enabled = false;
        InventarioAbierto = false;

        if (player != null)
        {
            player._speed = originalSpeed;
        }

        cambiandoItem = false;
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
        if (slots.Count == 0)
        {
            indiceItemSelected = 0;
            SetearInventario();
            return;
        }

        if (slots.Count == 1)
        {
            indiceItemSelected = 0;
            SetearInventario();
            return;
        }

        int nuevoIndice = indiceItemSelected + 1;
        if (nuevoIndice >= slots.Count)
        {
            nuevoIndice = 0;
        }

        StartCoroutine(CambiarSlot(nuevoIndice));
    }

    public void AnimarCambioSlot(int nuevoIndice)
    {
        if (InventarioAbierto == false)
        {
            indiceItemSelected = nuevoIndice;
            SetearInventario();
            return;
        }

        if (rutinaCambioSlot != null)
        {
            StopCoroutine(rutinaCambioSlot);
            rutinaCambioSlot = null;
        }

        rutinaCambioSlot = StartCoroutine(CambiarSlot(nuevoIndice));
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

    public bool QuitarItemActual(int cantidad)
    {
        if (cantidad <= 0) return false;

        SlotInventario slotActual = ObtenerSlotActual();
        if (slotActual == null) return false;

        if (slotActual.cantidad < cantidad) return false;

        slotActual.cantidad -= cantidad;

        if (slotActual.cantidad <= 0)
        {
            slots.RemoveAt(indiceItemSelected);

            if (indiceItemSelected >= slots.Count)
            {
                indiceItemSelected = slots.Count - 1;
            }

            if (indiceItemSelected < 0)
            {
                indiceItemSelected = 0;
            }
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
            for (int i = spritesBolsaInventario.Length - 1; i >= 0; i--)
            {
                PanelBolsaInventario.sprite = spritesBolsaInventario[i];
                yield return new WaitForSeconds(tiempoPorFrameInventario);
            }
        }

        indiceItemSelected = nuevoIndice;

        if (PanelBolsaInventario != null && spritesBolsaInventario != null && spritesBolsaInventario.Length > 0)
        {
            for (int i = 0; i < spritesBolsaInventario.Length; i++)
            {
                PanelBolsaInventario.sprite = spritesBolsaInventario[i];
                yield return new WaitForSeconds(tiempoPorFrameInventario);
            }
        }

        SetearInventario();
        cambiandoItem = false;
    }

    public void SetearInventario()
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
                textoCantidadItem.enabled = false;
            }

            if (PanelBolsaInventario != null && spritesBolsaInventario != null && spritesBolsaInventario.Length > 0)
            {
                PanelBolsaInventario.sprite = spritesBolsaInventario[0];
            }

            return;
        }

        if (PanelBolsaInventario != null && spritesBolsaInventario != null && spritesBolsaInventario.Length > 0)
        {
            PanelBolsaInventario.sprite = spritesBolsaInventario[spritesBolsaInventario.Length - 1];
        }

        if (iconoItem != null)
        {
            if (slotActual.item.iconoItem != null)
            {
                iconoItem.sprite = slotActual.item.iconoItem;
                iconoItem.enabled = true;
            }
            else
            {
                iconoItem.enabled = false;
            }
        }

        if (textoCantidadItem != null)
        {
            if (slotActual.cantidad > 1)
            {
                textoCantidadItem.enabled = true;
                textoCantidadItem.text = $"{slotActual.cantidad.ToString()} / {slotActual.item.cantidadMaximaStackeable}";
            }
            else
            {
                textoCantidadItem.enabled = false;
                textoCantidadItem.text = "";
            }
        }
    }

}