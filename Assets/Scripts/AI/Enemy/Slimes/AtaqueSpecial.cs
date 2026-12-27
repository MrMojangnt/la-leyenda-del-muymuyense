using UnityEngine;

public class AtaqueSpecial : MonoBehaviour
{
    public SistemaGeneralDeAtaques PuedeAtacar;
    public int ProbabilidadDeAtaqueEspecial;
    public int Probabilidades;
    public int danoProducido;
    public GameObject ObjetoLanzado;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PuedeAtacar = GetComponent<SistemaGeneralDeAtaques>();
    }

    // Update is called once per frame
    void Update()
    {
        if (PuedeAtacar.ActivarAtaqueSpecial == true)
        {
            Instantiate(ObjetoLanzado, PuedeAtacar.Jugador.gameObject.transform.position, Quaternion.identity);
            PuedeAtacar.ActivarAtaqueSpecial = false;
        }
    }
}
