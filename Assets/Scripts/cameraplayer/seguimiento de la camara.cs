using UnityEngine;

public class SeguimientoCamara2DMundo : MonoBehaviour
{
    [Header("Objeto")]
    [SerializeField] private Transform objetivo;
    [SerializeField] private Vector3 offset = new Vector3(0f, 0f, -10f);

    [Header("Suavizado")]
    [SerializeField][Min(0.01f)] private float tiempoSuavizado = 0.15f;

    [Header("Dialogos (si se dejan vacíos, se buscan en el objetivo)")]
    public InteractuablePlayer PlayerInteractuable;
    public DialogWave DialogoWave;

    private Vector3 velocidadActual;

    private void Awake()
    {
        if (Mathf.Approximately(offset.z, 0f))
        {
            offset.z = transform.position.z;
        }

        if (objetivo == null)
        {
            Debug.LogWarning("SeguimientoCamara2DMundo: falta asignar el objetivo.", this);
            return;
        }

        if (PlayerInteractuable == null) PlayerInteractuable = objetivo.GetComponent<InteractuablePlayer>();
        if (DialogoWave == null) DialogoWave = objetivo.GetComponent<DialogWave>();
    }

    private void LateUpdate()
    {
        if (objetivo == null || HayDialogoAbierto()) return;

        Vector3 posicionDeseada = objetivo.position + offset;
        posicionDeseada.z = offset.z;

        transform.position = Vector3.SmoothDamp(
            transform.position,
            posicionDeseada,
            ref velocidadActual,
            tiempoSuavizado
        );
    }

    // Mientras hay un diálogo, la cámara la mueve MovimientoCamaraCD.
    private bool HayDialogoAbierto()
    {
        if (PlayerInteractuable != null && !PlayerInteractuable.CanInteract) return true;
        if (DialogoWave != null && !DialogoWave.CanInteract) return true;
        return false;
    }
}