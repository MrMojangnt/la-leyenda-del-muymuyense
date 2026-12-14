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

    //los slots de la mesa creo yo
    public Button Slot1;
    public Button Slot2;
    public Button Slot3;

    private void Start()
    {
        progressPotionBar.enabled = false;//para que esté desactivado mientras no esté crafteandose
        botonCraftear.onClick.AddListener(EmpezarCrafteo);
    }   

    private void Update()
    {
        ActualizarPotionBar();
    }


    private void ActualizarPotionBar()
    {
        if(progressPotionBar == null) return;
        if(pocionEnCurso == false) return;

        TemporizadorPocion += Time.deltaTime;
        progressPotionBar.fillAmount = TemporizadorPocion / maxDuracion;

        if(TemporizadorPocion >= maxDuracion) TerminarCrafteo();

    }
    private void EmpezarCrafteo()
    {
        if(pocionEnCurso == true) return;

        if (VerificarCrafteo())
        {
            maxDuracion = Random.Range(25f, 35f);

            TemporizadorPocion = 0f;
            progressPotionBar.fillAmount = 0f;

            pocionEnCurso = true;
            progressPotionBar.enabled = true;
        }

        
    }

    private void TerminarCrafteo()
    {
        pocionEnCurso = false;
        progressPotionBar.enabled = false;
        TemporizadorPocion = 0f;
        progressPotionBar.fillAmount = 0f;
    }

    private void SetearBoton(Button btn)
    {
        
    }
    public bool VerificarCrafteo()
    {
        //if se puede craftear xd, no están hechos los scriptable objects
        if(Slot1) return false; //para evitar error de compilacion xd
        return true;
    }
    
}