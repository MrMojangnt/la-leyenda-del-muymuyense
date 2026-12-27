using System;
using UnityEngine;
using UnityEngine.InputSystem;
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
    [Range(0, 1)]
    public int cantidadItem = 0;
    public Button boton;
    public Image iconoItem;
}

public class AccesoRapido : MonoBehaviour
{
    public Inventario inventarioBolsa;
    public mainCharacter jugador;

    public const int TotalSlots = 6;
    public Canvas canvasAccesoRapido;
    public SlotAccesoRapido[] slotsAccesoRapido;

    public bool AccesoRapidoAbierto = false;
    public bool armaEnMano;

    private GameObject instanciaArma; //instancia del arma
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

        armaEnMano = false;

        SetearTiposSlots();

        if (canvasAccesoRapido != null)
        {
            canvasAccesoRapido.enabled = AccesoRapidoAbierto;
        }

        SetearSlots();
        SetearBotones();
    }

    private void Update()
    {
        var teclado = Keyboard.current;

        if (teclado == null) return;

        if (teclado.tabKey.wasPressedThisFrame)
        {
            if (AccesoRapidoAbierto == false)
            {
                AbrirAccesoRapido();
            }
            else
            {
                CerrarAccesoRapido();
            }
        }
    }

    private void FixedUpdate()
    {
        VerificarArma();
    }

    private void VerificarArma()
    {
        if (armaEnMano == true) return;

        if (slotsAccesoRapido == null || slotsAccesoRapido.Length <= 1) return;

        if (slotsAccesoRapido[1].cantidadItem > 0)//es fijo pero igual valido por si acaso
        {
            if (slotsAccesoRapido[1].tipoSlot != TipoSlotAccesoRapido.Arma) return;

            instanciaArma = Instantiate(slotsAccesoRapido[1].item.prefabItem, playerObject.transform);
            armaEnMano = true;
        }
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

        if (inventarioDestino == null)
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
        inventarioDestino.cantidadItem = 1;

        inventarioOrigen.cantidad -= 1;
        if (inventarioOrigen.cantidad <= 0)
        {
            inventarioBolsa.slots.RemoveAt(indiceSlotInventario);
            SetearIndiceSelected();
        }

        SetearSlots();
        return true;
    }

    private void SetearBotones()
    {
        if (slotsAccesoRapido == null)
        {
            return;
        }

        for (int i = 0; i < TotalSlots; i++)
        {
            if (slotsAccesoRapido[i] == null) continue;

            if (slotsAccesoRapido[i].boton != null)
            {
                int indice = i;
                slotsAccesoRapido[i].boton.onClick.RemoveAllListeners();
                slotsAccesoRapido[i].boton.onClick.AddListener(delegate
                {
                    OnClickSlotAccesoRapido(indice);
                });
            }
        }
    }

    private void OnClickSlotAccesoRapido(int indice)
    {
        if (indice < 0 || indice >= slotsAccesoRapido.Length)
        {
            return;
        }

        SlotAccesoRapido slotActual = slotsAccesoRapido[indice];
        if (slotActual == null)
        {
            return;
        }

        if (slotActual.item != null && slotActual.cantidadItem > 0)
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

        int indiceBolsa = inventarioBolsa.indiceItemSelected;

        bool equipado;// si el item puede ser equipado o no

        switch (slotsAccesoRapido[indice].tipoSlot)
        {
            case TipoSlotAccesoRapido.Arma:
                if (inventarioBolsa.slots[indiceBolsa].item.tipoItem != TipoItem.Arma)
                {
                    return false;
                }
                else
                {
                    equipado = EquiparDesdeInventario(inventarioBolsa.indiceItemSelected, indice);
                    break;
                }
            case TipoSlotAccesoRapido.Pocion:
                if (inventarioBolsa.slots[indiceBolsa].item.tipoItem != TipoItem.Pocion)
                {
                    return false;
                }
                else
                {
                    equipado = EquiparDesdeInventario(inventarioBolsa.indiceItemSelected, indice);
                    break;
                }
            case TipoSlotAccesoRapido.Casco:
            case TipoSlotAccesoRapido.Pechera:
            case TipoSlotAccesoRapido.Pantalones:
            case TipoSlotAccesoRapido.Botas:
                if (inventarioBolsa.slots[indiceBolsa].item.tipoItem != TipoItem.Armadura)
                {
                    return false;
                }
                else
                {
                    equipado = EquiparDesdeInventario(inventarioBolsa.indiceItemSelected, indice);
                    break;
                }
            default:
                equipado = false;
                break;
        }

        if (equipado == true)
        {
            inventarioBolsa.IrAItemSiguiente();
            jugador.VerificarArma();
        }

        return equipado;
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

    public bool DesequiparAInventario(int indiceSlotAccesoRapido)
    {
        if (inventarioBolsa == null || slotsAccesoRapido == null)
        {
            return false;
        }

        if (indiceSlotAccesoRapido < 0 || indiceSlotAccesoRapido >= slotsAccesoRapido.Length)
        {
            return false;
        }

        SlotAccesoRapido inventarioOrigen = slotsAccesoRapido[indiceSlotAccesoRapido];
        if (inventarioOrigen == null || inventarioOrigen.item == null || inventarioOrigen.cantidadItem <= 0)
        {
            return false;
        }
        
        if (inventarioOrigen.item.tipoItem == TipoItem.Arma)
        {
            Destroy(instanciaArma);
            instanciaArma = null;
        }
        
        inventarioBolsa.AgregarItem(inventarioOrigen.item, inventarioOrigen.cantidadItem);
        inventarioOrigen.item = null;
        inventarioOrigen.cantidadItem = 0;
        armaEnMano = false;//mejor de ultimo por si acaso se vuelve a instanciar despues

        SetearSlots();
        return true;
    }

    public void AbrirAccesoRapido()
    {
        if (AccesoRapidoAbierto == true)
        {
            return;
        }

        if (canvasAccesoRapido == null) return;

        canvasAccesoRapido.enabled = true;
        AccesoRapidoAbierto = true;
    }

    public void CerrarAccesoRapido()
    {
        if (AccesoRapidoAbierto == false)
        {
            return;
        }

        if (canvasAccesoRapido == null) return;

        canvasAccesoRapido.enabled = false;
        AccesoRapidoAbierto = false;
    }

    private void SetearTiposSlots()
    {
        if (slotsAccesoRapido == null || slotsAccesoRapido.Length != TotalSlots)
        {
            SlotAccesoRapido[] newArray = new SlotAccesoRapido[TotalSlots];

            if (slotsAccesoRapido != null)
            {
                int limite = slotsAccesoRapido.Length;
                if (limite > TotalSlots)
                {
                    limite = TotalSlots;
                }

                for (int i = 0; i < limite; i++)
                {
                    newArray[i] = slotsAccesoRapido[i];
                }
            }

            slotsAccesoRapido = newArray;
        }

        TipoSlotAccesoRapido[] tipos = new TipoSlotAccesoRapido[TotalSlots]
        {
            TipoSlotAccesoRapido.Pocion,
            TipoSlotAccesoRapido.Arma,
            TipoSlotAccesoRapido.Casco,
            TipoSlotAccesoRapido.Pechera,
            TipoSlotAccesoRapido.Pantalones,
            TipoSlotAccesoRapido.Botas
        };

        for (int i = 0; i < TotalSlots; i++)
        {
            if (slotsAccesoRapido[i] == null)
            {
                slotsAccesoRapido[i] = new SlotAccesoRapido();
                slotsAccesoRapido[i].tipoSlot = tipos[i];
            }
        }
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

            if (slot.iconoItem == null) continue;

            if (slot.item && slot.cantidadItem > 0)
            {
                slot.cantidadItem = 1;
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
    }

}