using UnityEngine;
using System.Collections;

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
    public bool EfectoContinuoActual;//como cuando va curandose o perdiendo vida conforme pasa el tiempo

    private Coroutine rutinaEfectoContinuo;
    private const float intervaloDano = 2f;

    private mainCharacter jugador;

    [SerializeField] private float TemporizadorEfecto;

    private void Start()
    {
        var jugadorObject = GameObject.FindGameObjectWithTag("Player");
        if(jugadorObject != null)
        {
            jugador = jugadorObject.GetComponent<mainCharacter>();
        }

        imagenPocion = GetComponentInParent<SpriteRenderer>();
        SetearPocionInfo();
    }

    private void Update()
    {
        if(TemporizadorEfecto > 0) TemporizadorEfecto -= Time.deltaTime;

        //Debug.Log(EfectoContinuoActual.ToString());
        //Debug.Log(TemporizadorEfecto /2f );

        if(TemporizadorEfecto <= 0 && pocionTomada == true)
        {
            DetenerEfecto();
        }

    }

    private IEnumerator StatPorIntervalo()
    {
        if(EfectoContinuoActual == false) yield break;
        var espera = new WaitForSeconds(intervaloDano);

        while(EfectoContinuoActual == true
        && TemporizadorEfecto > 0f && jugador._currentHP > 0)
        {
            yield return espera;
            if(TemporizadorEfecto  <= 0)
            {
                yield break;
            }
            AplicarStat(jugador);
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
            EfectoContinuoActual = pocionInfo.EfectoContinuo;
        }

    }

    private void AplicarStat(Characters Personaje)
    {
        switch (tipoEfectoActual)
        {
            case PocionData.TipoEfecto.Curacion:
                EfectoContinuoActual = true;
                ActivarEfectoCuracion(Personaje);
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
                EfectoContinuoActual = true;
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

        if(jugador == null) return;

        switch (tipoEfectoActual)
        {
            case PocionData.TipoEfecto.Curacion:
                StopCoroutine(rutinaEfectoContinuo);
                break;
            case PocionData.TipoEfecto.Velocidad:
                jugador._speed -= statActual;
                jugador._status = statusEffect.normal;
                break;
            case PocionData.TipoEfecto.Fuerza:
                jugador._strenght -= statActual;
                jugador._status = statusEffect.normal;
                break;
            case PocionData.TipoEfecto.Veneno:
                StopCoroutine(rutinaEfectoContinuo);
                jugador._status = statusEffect.normal;
                break;
            case PocionData.TipoEfecto.Ebriedad:
                jugador._status = statusEffect.normal;
                break;
        }
        EfectoTerminado = true;
        jugador._status = statusEffect.normal;
    }

    private void ActivarEfectoCuracion(Characters Personaje)
    {
        Personaje._status = statusEffect.boosted;
        if (Personaje._currentHP >= Personaje.MaxHP)
        {
            return;
        }
        else
        {
            Personaje._currentHP += statActual;
            if(Personaje._currentHP >= Personaje.MaxHP) return;
        }

        
    }

    private void ActivarEfectoVeneno(Characters Personaje)
    {
        Personaje._status = statusEffect.poisoned;
        if(Personaje._currentHP <= 0)
        {
            Personaje.Morir(Personaje);
        }
        else
        {
            Personaje._currentHP -= statActual;
            if(Personaje._currentHP <= 0) Personaje.Morir(jugador);
        }

    }

    private void ActivarEfectoEbrio(Characters Personaje)
    {
        Personaje._status = statusEffect.ebrio;
        Personaje._speed = Random.Range(2, 15);
    }

    public void BeberPocion(mainCharacter personaje)
    {
        if (pocionTomada == true) return;
        TemporizadorEfecto = tiempoEfectoActual;
        if(EfectoContinuoActual == true)
        {
            rutinaEfectoContinuo = StartCoroutine(StatPorIntervalo());
        }
        else
        {
            AplicarStat(personaje);
        }

        pocionTomada = true;
        //activar animacion de beber xd
    }
}