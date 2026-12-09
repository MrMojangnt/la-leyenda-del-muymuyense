using UnityEngine;

public class AudioMenu : MonoBehaviour
{
    [Header("Fuentes de audio")]
    [SerializeField] private AudioSource musica;
    [SerializeField] private AudioSource efectos;

    [Header("Efectos de sonido")]
    [SerializeField] private AudioClip sonidoHover;
    [SerializeField] private AudioClip sonidoClick;

    private void Start()
    {
        if(musica != null && !musica.isPlaying)
        {
            musica.loop = true;
            musica.Play();
        }
    }

    public void ReproducirHover()
    {
        ReproducirEfecto(sonidoHover);
    }

    public void ReproducirClick()
    {
        ReproducirEfecto(sonidoClick);
    }

    private void ReproducirEfecto(AudioClip sonido)
    {
        if(efectos == null || sonido == null)
        return;

        efectos.PlayOneShot(sonido);

    }
}
