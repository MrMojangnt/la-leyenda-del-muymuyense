using UnityEngine;
using UnityEngine.UI;

public class PausaComponents : MonoBehaviour
{
    public Image PanelPausa;
    public Button botonResume;
    public Button botonSalir;

    private void Awake()
    {
        if (PanelPausa == null)
            PanelPausa = GetComponentInChildren<Image>();

        if (PanelPausa == null)
        {
            Debug.LogError($"El prefab de la pausa '{name}' no tiene su panel pausa lol");
            return;
        }

        if (botonResume == null || botonSalir == null)
        {
            var botones = GetComponentsInChildren<Button>();

            if (botones != null && botones.Length >= 0)
            {
                if (botones[0] != null)
                    botonResume = botones[0];

                if (botones[1])
                    botonSalir = botones[1];
            }
        }
    }
}