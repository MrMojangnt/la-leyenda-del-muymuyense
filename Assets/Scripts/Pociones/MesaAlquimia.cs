using UnityEngine;
using UnityEngine.UI;   

public class MesaAlquimia : MonoBehaviour
{
    public float TemporizadorPocion;
    private float maxDuracion; //cuanto va a durar hacer la pocion
    public bool pocionEnCurso; //se está haciendo la pocion
    public Image progressPotionBar;
    public Image panelMesaAlquimia;

    public Collider2D colliderMesaAlquimia;
    
    
    
    //contenedor del prefab
    public GameObject prefabLibroRecetasAlquimia;
    private Vector3 posPrefabLibroRecetasAlquimia;
    private InteractuableMesaAlquimia InteractuableScript;



    private void Start()
    {
        if(prefabLibroRecetasAlquimia == null) return;
        posPrefabLibroRecetasAlquimia.x = 382.5f;
        posPrefabLibroRecetasAlquimia.y  = 239f;
        posPrefabLibroRecetasAlquimia.z = 0f;

        progressPotionBar.enabled = false;//para que esté desactivado mientras no esté crafteandose
        
        
        
    }   

    private void Update()
    {
        ActualizarPotionBar();
    }

    private void SetearPrefab()
    {
        //el nombre del prefab es LibroAlquimia
        
    }

    void OnClick()
    {
        Instantiate(prefabLibroRecetasAlquimia, posPrefabLibroRecetasAlquimia, Quaternion.identity);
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

    public bool VerificarCrafteo()
    {
        //if se puede craftear xd, no están hechos los scriptable objects
       // if(Slot1) return false; //para evitar error de compilacion xd
        return true;
    }
    
}