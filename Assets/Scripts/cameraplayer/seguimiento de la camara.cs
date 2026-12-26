using UnityEngine;

public class SeguimientoCamara2DMundo : MonoBehaviour

{
    [Header("Objeto")]
    [SerializeField] private Transform objetivo;
    [SerializeField] private Vector3 offset = new Vector3(0f, 0f, -10f);

    [Header("Suavizado")]
    [SerializeField][Min(0.01f)] private float tiempoSuavizado = 0.15f;
    public InteractuablePlayer PlayerInteractuable;
    private Vector3 velocidadActual;

    private void Awake()
    {
        if (Mathf.Approximately(offset.z, 0f))
        {
            offset.z = transform.position.z;
        }
    }

    private void LateUpdate()
    {
        if (objetivo == null) return;

        Vector3 posicionDeseada = objetivo.position + offset;
        posicionDeseada.z = offset.z;
        if (PlayerInteractuable.CanInteract == true)
        {
            transform.position = Vector3.SmoothDamp(
                transform.position,
                posicionDeseada,
                ref velocidadActual,
                tiempoSuavizado
            );
        }
    }
}
