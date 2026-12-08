using System;
using UnityEngine;

public class PocionController : MonoBehaviour
{
    public PocionData pocionInfo;
    public string NombrePocionActual;
    public float tiempoEfectoActual;
    public float statActual;
    public PocionData.TipoEfecto tipoEfectoActual; 


    private void SetearPocionInfo()
    {
        if(pocionInfo == null)
        {
            NombrePocionActual = "Botella de Agua";
            tiempoEfectoActual = 0f;
            statActual = 0f;
        }
        else
        {
            NombrePocionActual = pocionInfo.nombrePocion;
            tiempoEfectoActual = pocionInfo.tiempoEfecto;
            statActual = pocionInfo.Stat;
        }
        
    }

    private void AplicarStat(Characters Personaje)
    {
        switch (tipoEfectoActual)
        {
            case PocionData.TipoEfecto.Salud:
                Personaje._currentHP = Personaje._currentHP + Convert.ToInt32(statActual);
                Personaje._status = statusEffect.boosted;
                break;
            case PocionData.TipoEfecto.Velocidad:
                Personaje._speed = Personaje._speed + Convert.ToInt32(statActual);
                Personaje._status = statusEffect.boosted;
                break;
            case PocionData.TipoEfecto.Veneno:
                ActivarEfectoVeneno(Personaje);
                break;
            case PocionData.TipoEfecto.Ebriedad:
                ActivarEfectoEbrio(Personaje);
                break;
                
        }
    }

    private void ActivarEfectoVeneno(Characters Personaje)
    {
        
    }

    private void ActivarEfectoEbrio(Characters Personaje)
    {
        Personaje._status = statusEffect.ebrio;
        Personaje._speed = UnityEngine.Random.Range(2,15);
    }
}