using UnityEngine;
using UnityEngine.UI;

public class Cofre
{
    public Sprite CofreSprite;
    public Image CofreImagen;

    public bool CofreAbierto;

    private void OnMouseDown()
    {
        if(CofreAbierto == true) return;

        ActivarCofre();
    }

    private void ActivarCofre()
    {
        if(CofreAbierto == true) return; //doble verificacion xdddd

        CofreAbierto = true;
    }

    private void DesactivarCofre()
    {
        
    }
}