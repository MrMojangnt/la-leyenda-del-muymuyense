using UnityEngine;

public static class UIState
{
    //por si se me olvida después. Cuando se active el inventario verificará que ninguna otra cosa esté abierta. La única excepcion será
    //si está abierto inventory. Esto va para acceso rapido como para inventory
    public enum States
    {
        Jugando,
        Menu,
        Pausa,
        Inventory,
        Chest,
        Dialog
    }

    public static bool HayAlgoAbierto => UIsAbiertas > 0;
    public static int UIsAbiertas;
    public static bool PausaAbierta;

}