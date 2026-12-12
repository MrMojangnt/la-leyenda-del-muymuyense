using UnityEngine;

[CreateAssetMenu(fileName = "Bioma_Nuevo", menuName = 
"Muymuyense/Bioma")]
public class BiomaDatos : ScriptableObject
{
    [Header("Color (post-procesado)")]
    public Color tinteColor = Color.white;
    [Range(-100f, 100f)] public float saturacion = 0f;
    [Range(-100, 100f)] public float contraste = 0f;
    [Range(-2f, 2f)] public float exposicion = 0f;

    [Header("Viñeta")]
    [Range(0f, 1f)] public float vineta = 0f;
    public Color colorVineta = Color.black;

    [Header("Bloom")]
    [Min(0f)] public float bloom = 0f;
    public Color tinteBloom = Color.white;

    [Header("Niebla")]
    public Color colorNiebla = new Color(0.8f, 0.85f, 0.9f, 1f);

    [Range(0f, 1f)] public float densidadNiebla = 0f;

    [Header("Luz ambiente (para el DayNIghtController)")]
    public Color tinteLuz = Color.white;
    [Range(0f, 2f)] public float multiplicadorLuz = 1f;
}
