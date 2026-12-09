using UnityEngine;
using UnityEngine.EventSystems;

public class SonidoBoton : MonoBehaviour,
IPointerEnterHandler, IPointerClickHandler,
ISelectHandler, ISubmitHandler
{
    [SerializeField] private AudioMenu audioMenu;

    public void OnPointerEnter(PointerEventData eventData)
    {
        audioMenu?.ReproducirHover();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if(eventData.button == PointerEventData.InputButton.Left)
        {
            audioMenu?.ReproducirClick();
        }
    }

    public void OnSelect(BaseEventData eventData)
    {
        audioMenu?.ReproducirHover();
    }
    public void OnSubmit(BaseEventData eventData)
    {
        audioMenu?.ReproducirClick();
    }

    
     
}
