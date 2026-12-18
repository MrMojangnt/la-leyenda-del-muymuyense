using UnityEngine;
using UnityEngine.UI;

public class Cofre : MonoBehaviour
{
    public Image PanelInventario;

    public bool CofreAbierto;
    private mainCharacter jugadorScript;
    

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