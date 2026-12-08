using TMPro;
using UnityEngine;

public class UiManager : MonoBehaviour
{
    public Movimiento Dinerito;
    public TMP_Text BucksText;
    public GameObject PanelRelaciones;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        BucksText.text = Dinerito._bucks.ToString() + "$";
    }
    public void SalirPanelRelaciones()
    {
        PanelRelaciones.SetActive(false);
    }
    public void EntrarPanelRelaciones()
    {
        PanelRelaciones.SetActive(true);
    }
}
