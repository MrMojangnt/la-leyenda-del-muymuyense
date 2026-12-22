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
        if (PuedeAtacar.CouldBe == true)
        {
            Probabilidades = Random.Range(0, ProbabilidadDeAtaqueEspecial);
            if (Probabilidades > ProbabilidadDeAtaqueEspecial / 1.2)
            {
                PuedeAtacar.ActivarAtaqueSpecial = true;
                Instantiate(ObjetoLanzado, PuedeAtacar.Jugador.gameObject.transform.position, Quaternion.identity);
            }
        }
    }
}
