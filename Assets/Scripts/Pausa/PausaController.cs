using UnityEngine;
using UnityEngine.InputSystem;

public class PausaController : MonoBehaviour
{
    [SerializeField] private TransicionEscena transicionScript;
    [SerializeField] private GameObject pausaObject;
    [SerializeField] private PausaComponents pausaComponents;

    private void Awake()
    {
        if (pausaObject == null)
        {
            pausaObject = GameObject.FindGameObjectWithTag("Pausa");
        }

        if (pausaObject == null)
        {
            Debug.LogWarning("No hay objeto de pausa");
            return;
        }

        if (pausaComponents == null)
        {
            pausaComponents = pausaObject.GetComponent<PausaComponents>();
        }

        if (transicionScript == null)
        {
            Debug.LogError($"El componente 'TransicionEscena' no está asignado en {name}");
        }

        pausaObject.SetActive(false);
    }

    private void Update()
    {
        var teclado = Keyboard.current;
        if (teclado == null || pausaObject == null || pausaComponents == null) return;

        if (UIState.HayAlgoAbierto) return;

        if (teclado.escapeKey.wasPressedThisFrame)
        {
            if (UIState.HayAlgoAbierto) return; //doble validacion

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
        SetearBotones();
        Time.timeScale = 0f;
    }

    private void DesactivarPausa()
    {
        UIState.PausaAbierta = false;
        pausaObject.SetActive(false);
        Time.timeScale = 1f;
    }

    private void SalirAlMenu()
    {
        UIState.PausaAbierta = false;
        transicionScript.CargarEscena("Menu");
        pausaObject.SetActive(false);
        Time.timeScale = 1f;
    }

    private void SetearBotones()
    {
        pausaComponents.botonResume.onClick.RemoveAllListeners();
        pausaComponents.botonSalir.onClick.RemoveAllListeners();

        pausaComponents.botonResume.onClick.AddListener(DesactivarPausa);
        pausaComponents.botonSalir.onClick.AddListener(SalirAlMenu);
    }
}