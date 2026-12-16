using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class SistemaGeneralDeAtaques : MonoBehaviour
{
    public DatosGeneralesEnemigos Data;
    [Header("Para Atacar")]
    public int ataqueInicial;
    public int AtaqueTotal;
    private int Extra;
    [Header("Probabilidades")]
    public int RNDProbabilidades;
    public int MinProbabilidadesCR;
    public int MaxProbabilidadesCR;
    public int MinProbabilidadesMID;
    public int MaxProbabilidadesMID;
    [Header("Valor de los ataques")]
    public int critico;
    public int mid;
    [Header("Comprobadores antes del ataque")]
    public bool TocadoParaAtacar = false;
    public bool Atacando = false;
    public bool ActivarAtaqueSpecial = false;
    public float timering;
    [Header("Para el UI")]
    public TMP_Text TextoDano;
    [UnitHeaderInspectable("Player")]
    public Movimiento Jugador;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        AtaqueTotal = ataqueInicial;
        Data = GetComponent<DatosGeneralesEnemigos>();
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
            RNDProbabilidades = Random.Range(MinProbabilidadesCR,MaxProbabilidadesCR);
            if (RNDProbabilidades >= MaxProbabilidadesCR / 1.2)
            {
                AtaqueTotal += critico;
            }
            RNDProbabilidades = Random.Range(MinProbabilidadesMID, MaxProbabilidadesMID);
            if (RNDProbabilidades >= MaxProbabilidadesMID / 2)
            {
                AtaqueTotal += mid;
            }
            
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        TocadoParaAtacar=true;
        
    }
}
