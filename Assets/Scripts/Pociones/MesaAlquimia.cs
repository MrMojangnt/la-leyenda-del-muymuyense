using UnityEngine;
using UnityEngine.UI;   

public class MesaAlquimia : MonoBehaviour
{
    public float TemporizadorPocion;
    private float maxDuracion; //cuanto va a durar hacer la pocion
    public bool pocionEnCurso; //se está haciendo la pocion
    public Image progressPotionBar;
    public Image panelMesaAlquimia;
    public Button botonCraftear;

    private void Start()
    {
        
    }   

    private void Update()
    {
        if(pocionEnCurso == true)
        {
            InicializarTemporizador();
        }
    }

    private void onClick()
    {
        
    }
    private void ActualizarPotionBar()
    {
        if(progressPotionBar == null) return;

        if(pocionEnCurso == true)
        {
            progressPotionBar.fillAmount = TemporizadorPocion / maxDuracion;
        }
    }
    private void InicializarTemporizador()
    {
        TemporizadorPocion += Time.deltaTime;
    }

    private void TerminarTemporizador()
    {
        pocionEnCurso = false;
        TemporizadorPocion = 0f;
    }
    /*
    funcion que no sé si ocuparé

    private IEnumerator EsperarTermineMesaAlquimia()
    {
        var espera = new WaitForSeconds(15f); //digo yo que para que cada 15 segundos suba

        while (pocionEnCurso)
        {
            
        }
    }
    */
}