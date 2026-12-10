using System;
using UnityEngine;

public class PocionController : MonoBehaviour
{
    public PocionData pocionInfo;
    public string NombrePocionActual;
    public float tiempoEfectoActual; // no es el temporizador, sino cuanto durará el efecto de la poción
    public int statActual;
    public PocionData.TipoEfecto tipoEfectoActual;
    private SpriteRenderer imagenPocion;
    private bool pocionTomada;
    private bool EfectoTerminado;
    private bool EfectoContinuo;//como cuando va curandose o perdiendo vida conforme pasa el tiempo

    private mainCharacter jugador;

    [SerializeField] private float TemporizadorEfecto;

    private void Start()
    {
        imagenPocion = GetComponentInParent<SpriteRenderer>();
        SetearPocionInfo();
    }

    private void Update()
    {
        if(TemporizadorEfecto > 0) TemporizadorEfecto -= Time.deltaTime;

        if(TemporizadorEfecto <= 0 && pocionTomada == true)
        {
            DetenerEfecto();
        }

    }
    private void SetearPocionInfo()
    {
        if (pocionInfo == null)
        {
            NombrePocionActual = "Botella de Agua";
            tiempoEfectoActual = 0f;
            statActual = 0;
        }
        else
        {
            NombrePocionActual = $"Poción de {pocionInfo.tipoPocion}";
            imagenPocion.sprite = pocionInfo.pocionImagen;

            tipoEfectoActual = pocionInfo.tipoPocion;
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
                Personaje._speed += statActual; ;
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

    private void DetenerEfecto()
    {
        if(EfectoTerminado == true) return;

        Characters Personaje = gameObject.GetComponentInParent<Characters>();

        if(Personaje == null) return;

        switch (tipoEfectoActual)
        {
            case PocionData.TipoEfecto.Curacion:
                break;
            case PocionData.TipoEfecto.Velocidad:
                Personaje._speed -= statActual;
                Personaje._status = statusEffect.normal;
                break;
            case PocionData.TipoEfecto.Fuerza:
                Personaje._strenght -= statActual;
                Personaje._status = statusEffect.normal;
                break;
            case PocionData.TipoEfecto.Veneno:
                Personaje._status = statusEffect.normal;
                break;
            case PocionData.TipoEfecto.Ebriedad:
                Personaje._status = statusEffect.normal;
                break;
        }
        EfectoTerminado = true;
        Personaje._status = statusEffect.normal;
    }

    private void ActivarEfectoVeneno(Characters Personaje)
    {
        if(Personaje._currentHP <= 0)
        {
            Personaje.Morir(Personaje);
        }
        else
        {
          if(EfectoTerminado == false && TemporizadorEfecto % 2 == 0)
            {
                Personaje._currentHP -= statActual;
                EfectoContinuo = true;
            }
        }

    }

    private void ActivarEfectoEbrio(Characters Personaje)
    {
        Personaje._status = statusEffect.ebrio;
        Personaje._speed = UnityEngine.Random.Range(2, 15);
    }

    public void BeberPocion(mainCharacter personaje)
    {
        if (pocionTomada == true) return;
        AplicarStat(personaje);
        pocionTomada = true;
        TemporizadorEfecto = tiempoEfectoActual;
        //activar animacion de beber xd
    }
}