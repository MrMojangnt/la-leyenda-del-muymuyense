using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar: MonoBehaviour
{
    public Image Lifefill;
    private Characters HealthCharacter;
    private float vidaMaxima;

    void Start()
    {
        if (HealthCharacter == null)
        {
            HealthCharacter = GetComponentInParent<Characters>();
        }

        if (HealthCharacter == null)
        {
            HealthCharacter = GameObject.Find("Character").GetComponent<Characters>();
        }

        vidaMaxima = HealthCharacter.MaxHP;
        

    } 

    void Update()
    {
        Lifefill.fillAmount = HealthCharacter.CurrentHP / vidaMaxima;
    }
}
