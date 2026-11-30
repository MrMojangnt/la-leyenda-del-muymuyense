using UnityEngine;
using System.Collections;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

public class SelectorIdioma : MonoBehaviour
{
    public void CambiarIdioma(string codigo)
    {
        StartCoroutine(SeleccionarIdioma(codigo));
    }

    private IEnumerator SeleccionarIdioma(string codigo)
    {
        yield return LocalizationSettings.InitializationOperation;

        Locale idioma = LocalizationSettings.AvailableLocales.GetLocale(new LocaleIdentifier(codigo));

        if (idioma == null)
        {
                 Debug.LogWarning("Idioma no encontrado: " + codigo);
                 yield break;
        }
            LocalizationSettings.SelectedLocale = idioma;
       
       }
}
