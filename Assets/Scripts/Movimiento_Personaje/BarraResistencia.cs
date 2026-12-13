using System.Numerics;
using UnityEngine;
using UnityEngine.UI;

public class BarraResistencia : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] Resistencia fuente;
    [SerializeField] Transform seguir;

    [SerializeField] Camera camara;

    [Header("Posicion")]
    [SerializeField] bool sobreElJugador = true;
    [SerializeField] Vector2 desplazamientoMundo = new Vector2(0f, 1.6f);
    [SerializeField] Vector2 posicionPantalla = new Vector2(40f, 40f);

    [Header("Tamaño (referencias 1920x1080)")]
    [SerializeField] Vector2 tamano = new Vector2(90f, 10f);
    [SerializeField] int borde = 2f;

    [Header("Colores")]
    [SerializeField] Color colorFondo = new Color(0f, 0f, 0f, 0.7f);
    [SerializeField] Color colorRechazo = new Color(0.8f, 0.1f, 0.1f, 0.9f);
    [SerializeField] Color colorLleno = new Color(0.35f, 0.85f, 0.4f, 1f);
    [SerializeField] Color colorMedio = new Color(0.95f, 0.8f, 0.25f, 1f);
    
}
