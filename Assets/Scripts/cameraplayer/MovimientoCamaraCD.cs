using System.Collections;
using UnityEditor.UI;
using UnityEngine;

public class MovimientoCamaraCD : MonoBehaviour
{
    public InteractuablePlayer interactuablePlayer;
    public Transform Jugador;
    public Camera CamaraPrincipal;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public IEnumerator MoverA(Vector3 destino, float duracion)
    {
        Vector3 inicio = transform.position;
        destino.z = inicio.z; // mantener la Z en 2D
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / duracion;
            transform.position = Vector3.Lerp(inicio, destino, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        
    }
}
