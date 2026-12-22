using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Camera))]
public class ZoomCamara : MonoBehaviour
{
    [Header("Limites (tamaño ortografico)")]
    [SerializeField] float tamanoMinimo = 3f;
    [SerializeField] float tamanoMaximo = 12f;

    [Header("Zoom")]
    [SerializeField] float pasoZoom = 1f;
    [SerializeField] float suavizado = 10f;

    [Header("Pixel art (opcional)")]
    [SerializeField] bool escalaEntera = false;
    [SerializeField] float pixelesPorUnidad = 16f;

    Camera cam;
    float objetivo;
    void Awake()
    {
        cam = GetComponent <Camera>();
        objetivo = Mathf.Clamp(cam.orthographicSize, tamanoMinimo, tamanoMaximo);
    }
    void LateUpdate()
    {
        if (cam == null || !cam.orthographic) return;

        float dir = Time.timeScale > 0f ? LeerZoom() : 0f;

        if (dir != 0f)
        {
            if (escalaEntera)
            {
                int k = Mathf.Max(1, Mathf.RoundToInt(Screen.height / (2f * pixelesPorUnidad * objetivo)));
                k = Mathf.Max(1, k + (dir > 0f ? 1 : -1));
                objetivo = Screen.height / (2f * pixelesPorUnidad * k); 
            }
            else
            {
                objetivo -= dir * pasoZoom;
            }
            objetivo = Mathf.Clamp(objetivo, tamanoMinimo, tamanoMaximo);
        }
        float t = 1f - Mathf.Exp(-suavizado * Time.unscaledDeltaTime);
         cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, objetivo, t);
    }
    float LeerZoom()
    {
        float dir = 0f;

        Mouse raton = Mouse.current;
        if (raton != null)
        {
            float y = raton.scroll.ReadValue().y;
            if (Mathf.Abs(y) > 0.01) dir = Mathf.Sign(y);
        }
        Keyboard teclado  = Keyboard.current;
        if (teclado != null)
        {
            if (teclado.equalsKey.wasPressedThisFrame || teclado.numpadPlusKey.wasPressedThisFrame) dir = 1f;
            if (teclado.minusKey.wasPressedThisFrame || teclado.numpadMinusKey.wasPressedThisFrame) dir = -1f;

        }
        return dir;
    }
}
