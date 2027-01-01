using UnityEngine;
using UnityEngine.InputSystem;

public class PausaController : MonoBehaviour
{
    [SerializeField] private GameObject pausaObject;
    [SerializeField] private PausaComponents pausaComponents;

    private void Awake()
    {
        if (pausaObject == null)
        {
            pausaObject = GameObject.FindGameObjectWithTag("Pausa");
        }

        if (pausaObject != null)
        {
            if (pausaComponents == null)
            {
                pausaComponents = pausaObject.GetComponent<PausaComponents>();
            }
        }

        if (pausaObject != null)
        {
            pausaObject.SetActive(false);
        }
    }

    private void Update()
    {
        var teclado = Keyboard.current;
        if (teclado == null || pausaObject == null || pausaComponents == null) return;

        if (teclado.escapeKey.wasPressedThisFrame)
        {
            if (UIState.HayAlgoAbierto) return;

            if (!UIState.PausaAbierta)
                ActivarPausa();
            else
                DesactivarPausa();
        }
    }

    private void ActivarPausa()
    {
        UIState.PausaAbierta = true;
        pausaObject.SetActive(true);
        Time.timeScale = 0f;
    }

    private void DesactivarPausa()
    {
        UIState.PausaAbierta = false;
        pausaObject.SetActive(false);
        Time.timeScale = 1f;
    }
}