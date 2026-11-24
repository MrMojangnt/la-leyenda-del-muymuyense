using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar: MonoBehaviour
{
    public Image Lifefill;
    private Characters playerController;
    private float vidaMaxima;

    void Start()
    {
        playerController = GameObject.Find("Character").GetComponent<Characters>();
        vidaMaxima = playerController.MaxHP;
    } 

    void Update()
    {
        Lifefill.fillAmount = playerController.CurrentHP / vidaMaxima;
    }
}
