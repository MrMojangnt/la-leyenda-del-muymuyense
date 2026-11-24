using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ConfiguracionMenu : MonoBehaviour
{
    [SerializeField] private Slider sliderVolumen;
    [SerializeField] private TMP_Text textoPorcentaje;
    [SerializeField] private Toggle toggleSilencio;

    private float volumen;
    private bool silenciado;

    private const string ClaveVolumen = "VolumenGeneral";
    private const string ClaveSilencio = "Silenciado";

    private void Start()
    {
        CargarConfiguracion();

        sliderVolumen.onValueChanged.AddListener(CambiarVolumen);
        toggleSilencio.onValueChanged.AddListener(CambiarSilencio);
    }

    private void CargarConfiguracion()
    {
       volumen = PlayerPrefs.GetFloat(ClaveVolumen, 1f);
       silenciado = PlayerPrefs.GetInt(ClaveSilencio,0) == 1;

       sliderVolumen.SetValueWithoutNotify(volumen);
       toggleSilencio.SetIsOnWithoutNotify(silenciado);

       AplicarAudio();
    }        

    private void CambiarVolumen(float valor)
    {
        volumen = Mathf.Clamp01(valor);
        PlayerPrefs.SetFloat(ClaveVolumen, volumen);
        AplicarAudio();
    }

    private void CambiarSilencio(bool estado)
    {
        silenciado = estado;
        PlayerPrefs.SetInt(ClaveSilencio, estado ? 1 : 0);
        AplicarAudio();
    }

    private void AplicarAudio()
    {
        AudioListener.volume = silenciado ? 0f : volumen;
        int porcentaje = Mathf.RoundToInt(volumen * 100f);
        textoPorcentaje.text = porcentaje + "%";
    }

    public void GuardarConfiguracion()
    {
        PlayerPrefs.Save();
    }

    private void OnDestroy()
    {
        if(sliderVolumen != null)
        sliderVolumen.onValueChanged.RemoveListener(CambiarVolumen);

        if(toggleSilencio != null)
            toggleSilencio.onValueChanged.RemoveListener(CambiarSilencio);
    }

}
