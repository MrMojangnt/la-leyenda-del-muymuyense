using UnityEngine;
using UnityEngine.Rendering.Universal;

[DefaultExecutionOrder(1000)]
public class SolNoche : MonoBehaviour
{
    [SerializeField] private Light2D luzGlobal;
    [SerializeField] private float intensidadSolDia = 1f;
    [SerializeField] private float globalNoche = 0.35f;
    [SerializeField] private float globalDia = 0.8f;

    private Light2D sol;

    private void Awake()
    {
        sol = GetComponent<Light2D>();
    }
    private void LateUpdate()
    {
        if (sol == null || luzGlobal == null)
        {
            Debug.LogWarning("SolNoche: falta sol o luzGlobal", this);
            return;
        }
        float t = Mathf.InverseLerp(globalNoche, globalDia, luzGlobal.intensity);
        sol.intensity = intensidadSolDia * t;
        //Debug.Log("SolNoche t=" + t + "  sol ahora=" + sol.intensity, this);
    }
}

