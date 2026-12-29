using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ExperienciaBar : MonoBehaviour
{
    public Image XPFill;
    public TMP_Text nivelTexto;

    public mainCharacter xpCharacter;
    public int maxXP;
    private int nivelPlayer;

    void Start()
    {
        if (xpCharacter == null)
        {
            xpCharacter = GetComponentInParent<mainCharacter>();
        }

        if(xpCharacter == null)
        {
            xpCharacter = GetComponentInChildren<mainCharacter>();
        }

        if (xpCharacter == null)
        {
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player == null)
            {
                Debug.LogError("El objeto del player no tiene asignado la tag \"Player\"");
                return;
            }
            xpCharacter = player.GetComponent<mainCharacter>();
        }

        if (xpCharacter == null)
        {
            Debug.LogWarning("La barra de xp no encontró un mainCharacter");
            return;
        }

        nivelPlayer = xpCharacter.nivel;
        maxXP = xpCharacter.maxXP;

        if (XPFill != null && maxXP > 0)
        {
            XPFill.fillAmount = Mathf.Clamp01((float)xpCharacter.XP / maxXP);
        }
    }

    void Update()
    {
        if (xpCharacter == null) return;

        if (xpCharacter.nivel != nivelPlayer)
        {
            ActualizarNivelMaximo();
        }
        else if (xpCharacter.maxXP > 0)
        {
            maxXP = xpCharacter.maxXP;
        }

        if (nivelTexto != null)
        {
            nivelTexto.text = $"Nv. {nivelPlayer}";
        }

        if (XPFill != null && maxXP > 0)
        {
            XPFill.fillAmount = Mathf.Clamp01((float)xpCharacter.XP / maxXP);
        }
    }

    private void ActualizarNivelMaximo()
    {
        nivelPlayer = xpCharacter.nivel;
        maxXP = xpCharacter.maxXP;
    }
}