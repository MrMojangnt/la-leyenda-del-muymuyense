using UnityEngine;

public enum TipoSuperficie
{
    Normal,
    Resbaladizo,
    Pesado
}

public class SuperficieTerreno : MonoBehaviour
{
    public Rigidbody2D jugadorRb;

    //control de pausa
    public bool juegoPausado = false;

    //tipo de suelo actual
    public TipoSuperficie superficieActual = TipoSuperficie.Normal;

    //Valores por frenado o inercia
    //freno estandar
    public float dampingNormal = 0.05f; 

    //valor bajo para deslizarse o patinar mas
    public float dampingResbaladizo = 0.01f;

    //valor mas pesado o frenar mas rapido
    public float dampingPesado = 3f;

    //resistencia en suelo pesado
    public float resistenciaAvancepesado = 6f;


    private void Start()
    {
        AplicarConfiguracionSuperficie();
    }

    private void OnValidate()
    {
        //Actualiza el damping al cambiar el tipo de suelo
        if (jugadorRb != null && !Application.isPlaying)
        {
            AplicarConfiguracionSuperficie();
        }
    }

    // Update is called once per frame
    private void Update()
    {
        if (juegoPausado || jugadorRb == null) return;

        // si el suelo es pesado, se aplica resistencia
        if (superficieActual == TipoSuperficie.Pesado && Mathf.Abs(jugadorRb.linearVelocity.x) > 0.05f)
        {
            float direccionFreno = -Mathf.Sign(jugadorRb.linearVelocity.x);
            jugadorRb.AddForce(new Vector2(direccionFreno * resistenciaAvancepesado, 0f), ForceMode2D.Force);
        }
    }

    public void AplicarConfiguracionSuperficie()
    {
        if (jugadorRb == null) return;

        switch (superficieActual)
        {
            case TipoSuperficie.Resbaladizo:
            jugadorRb.linearDamping = dampingResbaladizo;
            break;

            case TipoSuperficie.Pesado:
            jugadorRb.linearDamping = dampingPesado;
            break;

            default:
            jugadorRb.linearDamping = dampingNormal;
            break;
        }
    }

    public void CambiarSuperficie(TipoSuperficie nuevaSuperficie)
    {
        superficieActual = nuevaSuperficie;
        AplicarConfiguracionSuperficie();
    }

    public void EstablecerPausa(bool pausado)
    {
        juegoPausado = pausado;
    }
}
