using TMPro;
using UnityEngine;
using System.Collections;
public class ReproducirDialogo : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [Header("Menu de dialogo")]
    public GameObject PanelDialogo;
    public TMP_Text TextoDeDialogo;
    public TMP_Text Motivo;
    public GameObject ImagenMotivo;
    [Header("Caja de texto")]
    public string[] Dialogue;
    [Header("Referente a la historia")]
    public bool Sevio;
    public GameObject[] PuntosDeDialogoAAbrir;
    [Header("Camara")]
    public MovimientoCamaraCD MovimientoCamara;
    public Vector3 SitioDeCamara;
    public float Duracion;
    //No se ven
    private bool Entro = false;
    private int index;
    private Movimiento JugadorSpeed;
    public IEnumerator Escribir(string mensaje)
    {
        TextoDeDialogo.text = mensaje;
        TextoDeDialogo.maxVisibleCharacters = 0;
        TextoDeDialogo.ForceMeshUpdate(); // para que textInfo tenga el conteo correcto

        int total = TextoDeDialogo.textInfo.characterCount;
        for (int i = 0; i <= total; i++)
        {
            TextoDeDialogo.maxVisibleCharacters = i;
            yield return new WaitForSeconds(0.04f);
        }
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void Activar()
    {
        for (int i =0; i < PuntosDeDialogoAAbrir.Length; i++)
        {
            PuntosDeDialogoAAbrir[i].SetActive(true);
        }
    }
    void Aumentar()
    {
        index ++;
        if (index >= Dialogue.Length)
        {
            PanelDialogo.SetActive(false);
            Sevio = true;
        }
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Movimiento mv))
        {
            JugadorSpeed = mv;
            JugadorSpeed._speed = 0;
            PanelDialogo.SetActive(true);
        }
    }
}
