using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    public void Jugar()
    {
        SceneManager.LoadScene("para_Testar");
    }

        [SerializeField] private GameObject panelPrincipal;
        [SerializeField] private GameObject panelOpciones;
        [SerializeField] private GameObject panelCreditos;

        private void Start()
    {
        VolverAlMenu();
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
