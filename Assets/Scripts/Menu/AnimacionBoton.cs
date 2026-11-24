using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class AnimacionBoton : MonoBehaviour, 
IPointerEnterHandler, IPointerExitHandler,
IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private float aumento = 1.12f;
    [SerializeField] private float velocidad = 10f;
    [SerializeField] private float escalaPresionado = 0.95f;

    private bool punteroDentro;
    private bool presionado;
    private Vector3 escalaOriginal;
    private Vector3 escalaObjetivo;

    private void Awake()
    {
        escalaOriginal = transform.localScale;
        escalaObjetivo = escalaOriginal;
    }

    private void Update()
    {
        transform.localScale = Vector3.Lerp(transform.localScale,escalaObjetivo, velocidad * Time.unscaledDeltaTime);

    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        punteroDentro = true;
        ActualizarEscalaObjetivo();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        punteroDentro = false;
        ActualizarEscalaObjetivo();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if(eventData.button != PointerEventData.InputButton.Left)
        return;

        presionado = true;
        ActualizarEscalaObjetivo();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left)
        return;

        presionado = false;
        ActualizarEscalaObjetivo();
    }

  
    private void ActualizarEscalaObjetivo()
    {
        float factor = 1f;

        if(punteroDentro)
        {
            factor = presionado ? escalaPresionado : aumento;
        }
        escalaObjetivo = escalaOriginal * factor;
    }
 
    private void OnDisable()
    {
        punteroDentro = false;
        presionado = false;
        
        escalaObjetivo = escalaOriginal;
        transform.localScale =  escalaOriginal; 
    }    
}