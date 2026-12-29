using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Image Lifefill;
    
    public Characters HealthCharacter;

    public float vidaMaxima;
    public bool isAnEnemy;


    void Start()
    {
        if(HealthCharacter == null)
        {
            HealthCharacter = GetComponentInParent<Characters>();
        
            if(HealthCharacter != null)
            {
                isAnEnemy = VerificarDuenoHealthBar();
            }
            else
            {
                Debug.Log("Kavayo, como diria Ivancito");
                isAnEnemy = false;

                HealthCharacter = GameObject.FindGameObjectWithTag("Player").GetComponent<Characters>();
            }
        }

        if (HealthCharacter == null)
        {
            HealthCharacter = GetComponentInChildren<mainCharacter>();
        }

        vidaMaxima = HealthCharacter.MaxHP;
    }

    void Update()
    {
        if(HealthCharacter == null) return;

        if(Lifefill != null && vidaMaxima > 0)
        {
            Lifefill.fillAmount = HealthCharacter._currentHP / vidaMaxima;
        }
    }

    private bool VerificarDuenoHealthBar()
    {
        if(HealthCharacter is Movimiento || HealthCharacter is mainCharacter)
        {
            return false;//no es un enemigo
        }
        else
        {
            return true;//si es un enemigo
        }
    }
}
