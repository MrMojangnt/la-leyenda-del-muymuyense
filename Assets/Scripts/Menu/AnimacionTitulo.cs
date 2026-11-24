using System;
using UnityEditor;
using UnityEngine;

public class animacionTitulo : MonoBehaviour
{
    
    [SerializeField] private float amplitud = 8f;
    [SerializeField] private float velocidad = 1.5f; 

    private RectTransform rectTransform;
    private Vector2 posicionOriginal;

    private void Awake( )
    {
        rectTransform = GetComponent<RectTransform>();
        posicionOriginal = rectTransform.anchoredPosition;
    }


    private void Update()
    {
        float movimiento = Mathf.Sin(Time.unscaledTime 
        * velocidad) * amplitud;

        rectTransform.anchoredPosition =
        posicionOriginal + Vector2.up * movimiento;
    }
}
