using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.UI;
public class MenuPrincipal : MonoBehaviour
{
    [SerializeField] private TransicionEscena transicion;

    public void Jugar()
    {
        MostrarPanel(PanelJugar);
    }
        [SerializeField] private GameObject PanelJugar;
        [SerializeField] private GameObject panelPrincipal;
        [SerializeField] private GameObject panelOpciones;
        [SerializeField] private GameObject panelCreditos;
        [Header("Al abrir jugar")]
        [SerializeField] private GameObject buttonPlay;
        private string Chooser;

        private void Start()
    {
        VolverAlMenu();
    }

    private void Update()
    {
        if(Keyboard.current ==null)
        return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if(panelOpciones.activeSelf || panelCreditos.activeSelf)
            {
                PlayerPrefs.Save();
                VolverAlMenu();
            }
        }
    }
    public void ModosDeJuego(string Mode)
    {
        Chooser = Mode;
        buttonPlay.SetActive(true);
    }
    public void JugarModo()
    {
        if (Chooser == "Ola")
        {
            transicion.CargarEscena("Wave");
        }
        if (Chooser == "Procedural")
        {
            transicion.CargarEscena("Prueba Procedural");
        }
        if (Chooser == "Historia")
        {
            transicion.CargarEscena("Escena Mauricio");
        }
    }
    public void AbrirOpciones()
    {
        MostrarPanel(panelOpciones);
    }

    public void AbrirCreditos()
    {
        MostrarPanel(panelCreditos);
    }

    public void VolverAlMenu()
    {
        MostrarPanel(panelPrincipal);
    }

    private void MostrarPanel(GameObject panel)
    {
        PanelJugar.SetActive(panel == PanelJugar);
        panelPrincipal.SetActive(panel == panelPrincipal);
        panelOpciones.SetActive(panel == panelOpciones);
        panelCreditos.SetActive(panel == panelCreditos);
    }

    public void Salir()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }    
}
