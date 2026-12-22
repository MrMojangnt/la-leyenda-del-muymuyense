using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine.UIElements;

public enum AmbientZone
{
    Pradera,
    Bosque,
    Montana,
    Cumbre,
    Agua,
    Aldea
}
[System.Serializable]
public class ZoneAmbience
{
    public string nombre;
    [Header("Musica")]
    public AudioClip musica;
    [Range(0f, 1f)] public float volumenMusica = 0.6f;

    [Header("Sonido ambiente (se repite en bucle)")]
    public AudioClip ambienteDia;
    [Tooltip("Opcional: si esta vacio se usa el de dia tambien de noche")]
    public AudioClip ambienteNoche;
    [Range(0f, 1f)] public float volumenAmbiente = 0.7f;
    
    [Header("Efectos visuales (particulas u objetos que se encienden en esta zona)")]
    public GameObject[] efectos;
    [Tooltip("Solo se encienden de noche (por ejemplo luciernagas)")]
    public GameObject[] efectosSoloNoche;

    [Header("Tono de color sobre la pantalla (el alfa es la intensidad, usa valores bajos)")]
    public Color tinte = new Color(1f, 1f, 1f, 0f);

    [Header("Clima")]
    public bool permiteLluvia = true;
}

public class AmbienceSystem : MonoBehaviour
{
    [Header("Referencias")]
    public ChunkManager world;
    public Transform player;

    [Header("Zonas (se crea una por cada tipo de zona)")]
    public ZoneAmbience[] zonas;

    [Header("Transiciones")]
    [Tooltip("Segundos que dura el fundido entre zonas")]
    public float fadeSeconds = 2.5f;
    [Tooltip("Segundos que debes estar en una zona nueva antes de que cambie el ambiente (evita parpadeos en los bordes)")]
    public float switchDelay = 1.5f;
    public float checkInterval = 0.25f;
    [Tooltip("A cuantas celdas de agua cuenta como 'orilla'")]
    public int waterDetectRadius = 6;

    [Header("Volumen general (para el menu de opciones)")]
    [Range(0f, 1f)] public float musicMaster = 1f;
    [Range(0f, 1f)] public float ambientMaster = 1f;
    
    [Header("Dia y noche")]
    [Tooltip("Tu DayNighyController puede ponerlo en true/false con SetNIghy(bool)")]
    public bool isNight;

    [Header("Lluvia")]
    public bool lluviaActiva = true;
}
