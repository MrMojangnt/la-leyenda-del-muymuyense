using System;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar: MonoBehaviour
{
    public Image Lifefill;
    
    private Characters HealthCharacter;
    private float vidaMaxima;
    private bool isAnEnemy;
    
    void Start()
    {
        isAnEnemy = false;
        //cuando hereda busca un objeto padre (para enemies)
        if (HealthCharacter == null)
        {
            HealthCharacter = GetComponentInParent<Characters>();
            if(HealthCharacter != null) isAnEnemy = true;
        }
    
        //cuando no encuentra objeto padre busca al prota
        if (!isAnEnemy)
        {
            HealthCharacter = GameObject.Find("Character").GetComponent<Characters>();
        }

        vidaMaxima = HealthCharacter.MaxHP;
        

    } 



    void Update()
    {        
        if(HealthCharacter == null) return;

        if(Lifefill != null&& vidaMaxima > 0)
        {
            Lifefill.fillAmount = HealthCharacter._currentHP / vidaMaxima;
        }
        
        


    }
}
