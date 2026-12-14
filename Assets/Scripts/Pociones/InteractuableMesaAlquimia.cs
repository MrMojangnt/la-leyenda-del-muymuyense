using UnityEngine;

public class InteractuableMesaAlquimia : MonoBehaviour
{
    public bool IsActive;
    public GameObject jugadorObject;
    public Canvas GrimorioParent;

    void Start()
    {
        if(jugadorObject == null)
        {
            jugadorObject = GameObject.FindGameObjectWithTag("Player");
        }

        if (GrimorioParent == null)
        {
            GrimorioParent = gameObject.GetComponentInParent<Canvas>();
        }
    }

    public void MarcarActivo()
    {
        //isactive = tatatata
        if(IsActive == true)
        {
            var barrita = BuscarLifeHealthBar();

            barrita.enabled = false; //para que la barra de vida no se vea mientras el está haciendo la pocion

            GrimorioParent.enabled = true;
        }
    }

    public Canvas BuscarLifeHealthBar()
    {
        Canvas HealthBarPlayer = null;
        var CanvasEnJugadorObject = jugadorObject.transform.GetComponentsInChildren<Canvas>(true);

        foreach(var i in CanvasEnJugadorObject)
        {
            if(i.CompareTag("HealthBar") == true)
            {
                HealthBarPlayer = i;
                break;
            }
        }



        return HealthBarPlayer;
    }
}
