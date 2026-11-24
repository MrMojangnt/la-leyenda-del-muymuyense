using UnityEngine;
using UnityEngine.InputSystem;

public class ParallaxMenu : MonoBehaviour
{
    [SerializeField ] private Transform montanas;
    [SerializeField] private Transform bosque;
    [SerializeField] private Transform primerPlano;
    [SerializeField] private float amplitud = 0.10f;

    private Vector3 inicioMontanas;
    private Vector3 inicioBosque;
    private Vector3 inicioPrimerPlano;
    private float desplazamiento;

    private void Awake()
    {
        if (montanas == null || bosque == null || primerPlano == null)
        {
            Debug.LogWarning("Asigna las tres capas del parallax en el inspector.", this);
            enabled = false;
            return;
        }
        inicioMontanas = montanas.localPosition;
        inicioBosque = bosque.localPosition;
        inicioPrimerPlano = primerPlano.localPosition;
    }

    private void Update()
    {
        if (Mouse.current == null)
        return;

        float mouseX = Mouse.current.position.ReadValue().x;
        float posicion = Mathf.Clamp01(mouseX / Screen.width);
        float objetivo = (0.5f - posicion) * 2f * amplitud;

        desplazamiento = Mathf.Lerp(desplazamiento, objetivo, 8f * Time.unscaledDeltaTime);

        montanas.localPosition = inicioMontanas + Vector3.right * (desplazamiento * 0.2f);
        bosque.localPosition = inicioBosque + Vector3.right * (desplazamiento * 0.5f);
        primerPlano.localPosition = inicioPrimerPlano + Vector3.right * desplazamiento;
    }
}
