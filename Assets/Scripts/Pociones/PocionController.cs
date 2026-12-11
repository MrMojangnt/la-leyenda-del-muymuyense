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

        Debug.Log(EfectoContinuoActual.ToString());
        Debug.Log(TemporizadorEfecto /2f );

        if(TemporizadorEfecto <= 0 && pocionTomada == true)
        {
            DetenerEfecto();
        }

    }

    private IEnumerator DanoPorIntervalo()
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
            Personaje._currentHP -= statActual;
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