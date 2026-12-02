using TMPro;
using UnityEngine;

public class Tiempito : MonoBehaviour
{
    public DayNightController DayNightController;
    public TMP_Text TextoHora;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        TextoHora.text = DayNightController.HoraTexto;
    }
}
