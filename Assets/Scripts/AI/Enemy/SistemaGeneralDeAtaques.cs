using TMPro;
using UnityEngine;

public class SistemaGeneralDeAtaques : MonoBehaviour
{
    public DatosGeneralesEnemigos Data;
    [Header("Para Atacar")]
    public int ataqueInicial;
    public int RNDProbabilidades;
    public int MinProbabilidadesCR;
    public int MaxProbabilidadesCR;
    public int AtaqueTotal;
    private int Extra;
    [Header("Valor de los ataques")]
    public int critico;
    [Header("Comprobadores")]
    public bool TocadoParaAtacar = false;
    public bool Atacando = false;
    public bool ActivarAtaqueSpecial = false;
    public float timering;
    [Header("Para el UI")]
    public TMP_Text TextoDano;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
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
                AtaqueTotal = ataqueInicial + critico;
            }
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        TocadoParaAtacar=true;
        
    }
}
