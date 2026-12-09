using System;
using UnityEngine;

public class PocionController : MonoBehaviour
{
    public PocionData pocionInfo;
    public string NombrePocionActual;
    public float tiempoEfectoActual;
    public int statActual;
    public PocionData.TipoEfecto tipoEfectoActual; 
    private SpriteRenderer imagenPocion;

    private void Start()
    {
        imagenPocion = GetComponentInParent<SpriteRenderer>();
        SetearPocionInfo();
    }

    private void SetearPocionInfo()
    {
        if(pocionInfo == null)
        {
            NombrePocionActual = "Botella de Agua";
            tiempoEfectoActual = 0f;
            statActual = 0;
        }
        else
        {
            NombrePocionActual = $"Poción de {pocionInfo.tipoPocion}";
            imagenPocion.sprite = pocionInfo.pocionImagen;

            tiempoEfectoActual = pocionInfo.tiempoEfecto;
            statActual = pocionInfo.Stat;
        }
        
    }

    private void AplicarStat(Characters Personaje)
    {
        switch (tipoEfectoActual)
        {
            case PocionData.TipoEfecto.Curacion:
                Personaje._currentHP += statActual;
                Personaje._status = statusEffect.boosted;
                break;
            case PocionData.TipoEfecto.Velocidad:
                Personaje._speed += statActual;;
                Personaje._status = statusEffect.boosted;
                break;
            case PocionData.TipoEfecto.Fuerza:
                Personaje._strenght += statActual;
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