using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class SistemaGeneralDeAtaques : MonoBehaviour
{
    private DatosGeneralesEnemigos Data;
    [Header("Para Atacar")]
    private int ataqueInicial;
    public int AtaqueTotal;
    private int Extra;
    [Header("Probabilidades")]
    public int RNDProbabilidades;
    public int MaxProbabilidadesCR;
    public int MaxProbabilidadesMID;
    [Header("Valor de los ataques")]
    public int critico;
    public int mid;
    [Header("Comprobadores antes del ataque")]
    public bool TocadoParaAtacar = false;
    public bool Atacando = false;
    public bool CouldBe;
    public float timering;
    [Header("Configuracion")]
    public bool TieneAtaqueEspecial;
    public bool ActivarAtaqueSpecial = false;
    [Header("Para el UI")]
    public TMP_Text TextoDano;
    [UnitHeaderInspectable("Player")]
    public Movimiento Jugador;

    //Para el ataque
    public float cooldownAtaque;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Data = GetComponent<DatosGeneralesEnemigos>();
        ataqueInicial = Data.strenght;
        AtaqueTotal = ataqueInicial;
        cooldownAtaque = Data.Enemigos.cooldownAtaque;
    }

    // Update is called once per frame
    void Update()
    {
        if (TocadoParaAtacar == true)
        {
            timering += Time.deltaTime;
            if (timering >= 0.4)
            {
                Atacando = true;
                timering = 0;
                TocadoParaAtacar = false;
            }
        }

        if (Atacando)
        {
            timering += Time.deltaTime;
            CouldBe = true;
            if (timering >= cooldownAtaque)
            {
                if (TieneAtaqueEspecial == true)
                {
                    RNDProbabilidades = Random.Range(0, 40);
                    ActivarAtaqueSpecial = RNDProbabilidades > 40 / 1.3f;
                    Debug.Log(ActivarAtaqueSpecial.ToString());
                    if (ActivarAtaqueSpecial == false)
                    {
                        RNDProbabilidades = Random.Range(0, MaxProbabilidadesCR);
                        if (RNDProbabilidades >= MaxProbabilidadesCR / 1.2)
                        {
                            AtaqueTotal += critico;
                        }
                        RNDProbabilidades = Random.Range(0, MaxProbabilidadesMID);
                        if (RNDProbabilidades >= MaxProbabilidadesMID / 1.7)
                        {
                            AtaqueTotal += mid;
                        }
                        if (Data.enemigoScript.animatorController != null)
                        {
                            Data.enemigoScript.animatorController.ActivarAtaque();
                        }
                        Jugador._currentHP -= AtaqueTotal;
                        Debug.Log($"El enemigo {gameObject.name} a quitado " + AtaqueTotal + $" de vida a {Jugador}: " + RNDProbabilidades);
                        timering = 0;
                        CouldBe = false;
                        AtaqueTotal = ataqueInicial;
                    }
                }
                else
                {
                    RNDProbabilidades = Random.Range(0, MaxProbabilidadesCR);
                    if (RNDProbabilidades >= MaxProbabilidadesCR / 1.2)
                    {
                        AtaqueTotal += critico;
                    }
                    RNDProbabilidades = Random.Range(0, MaxProbabilidadesMID);
                    if (RNDProbabilidades >= MaxProbabilidadesMID / 1.7)
                    {
                        AtaqueTotal += mid;
                    }
                    if (Data.enemigoScript.animatorController != null)
                    {
                        Data.enemigoScript.animatorController.ActivarAtaque();
                    }
                    Jugador._currentHP -= AtaqueTotal;
                    Debug.Log($"El enemigo {gameObject.name} a quitado " + AtaqueTotal + $" de vida a {Jugador}: " + RNDProbabilidades);
                    timering = 0;
                    CouldBe = false;
                    AtaqueTotal = ataqueInicial;
                }
            }
        }
        else if (Atacando == false && TocadoParaAtacar == false)
        {
            AtaqueTotal = ataqueInicial;
            CouldBe = false;
            timering = 0;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        /*ContactPoint2D[] colisiones = collision.contacts;
        
        foreach (ContactPoint2D i in colisiones)
        {
            if (i.collider.gameObject.CompareTag("Player"))
            {
                Jugador = i.collider.gameObject.GetComponent<Movimiento>();
                TocadoParaAtacar = true;
            }
        }*/
        if (collision.gameObject.TryGetComponent(out Movimiento pj))
        {
            Jugador = pj;
            TocadoParaAtacar = true;
        }

    }
    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent(out Movimiento pj))
        {
            Jugador = null;
            Atacando = false;
            TocadoParaAtacar = false;
        }

    }
}
