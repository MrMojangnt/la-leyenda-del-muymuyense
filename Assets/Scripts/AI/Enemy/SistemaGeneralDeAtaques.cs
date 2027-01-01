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
        if (Data == null)
        {
            ataqueInicial = Random.Range(10, 20);
            AtaqueTotal = ataqueInicial;
            cooldownAtaque = 1.5f;
            return;
        }
        ataqueInicial = Data.strenght;
        AtaqueTotal = ataqueInicial;
        if (Data.Enemigos != null)
        {
            cooldownAtaque = Data.Enemigos.cooldownAtaque;
        }
        else
        {
            cooldownAtaque = 1.5f;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Data != null && Data.enemigoScript != null && Data.enemigoScript.IsDead)
        {
            return;
        }
        if (Jugador == null)
        {
            Atacando = false;
            TocadoParaAtacar = false;
            CouldBe = false;
            timering = 0f;
            AtaqueTotal = ataqueInicial;
            return;
        }

        if (!Atacando) return;

        CouldBe = true;
        timering -= Time.deltaTime;

        if (timering <= 0f)
        {
            Atacar();
            timering = cooldownAtaque;
        }
    }

    private void Atacar()
    {
        AtaqueTotal = ataqueInicial;
        if (TieneAtaqueEspecial == true)
        {
            RNDProbabilidades = Random.Range(0, 40);
            ActivarAtaqueSpecial = RNDProbabilidades > 40 / 1.3f;
            Debug.Log(ActivarAtaqueSpecial.ToString());
            if (ActivarAtaqueSpecial == true)
            {
                AtaqueTotal = Mathf.RoundToInt(ataqueInicial * 1.5f); //mientras raul no lo haya resuelto
            }

        }


        RNDProbabilidades = Random.Range(0, MaxProbabilidadesCR);
        if (RNDProbabilidades >= MaxProbabilidadesCR / 1.2f)
        {
            AtaqueTotal += critico;
        }
        RNDProbabilidades = Random.Range(0, MaxProbabilidadesMID);
        if (RNDProbabilidades >= MaxProbabilidadesMID / 1.7f)
        {
            AtaqueTotal += mid;
        }

        if (Data.enemigoScript != null && Data.enemigoScript.animatorController != null)
        {
            Data.enemigoScript.animatorController.ActivarAtaque();
        }


        Jugador.RecibirDano(Jugador, damageType.Enemy, AtaqueTotal, Data.enemigoScript);
        Debug.Log($"El enemigo {gameObject.name} a quitado " + AtaqueTotal + $" de vida a {Jugador}: " + RNDProbabilidades);

        timering = cooldownAtaque;
        CouldBe = false;
        AtaqueTotal = ataqueInicial;

    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent(out Movimiento pj))
        {
            Jugador = pj;
            TocadoParaAtacar = false;
            Atacando = true;
            CouldBe = true; 

            Atacar();
            timering = cooldownAtaque;
        }

    }
    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent(out Movimiento pj))
        {
            Jugador = null;
            Atacando = false;
            TocadoParaAtacar = false;
            CouldBe = false;
            timering = 0f;
            AtaqueTotal = ataqueInicial;
        }

    }
}
