using UnityEngine;
using UnityEngine.Tilemaps;
#if UNITY_EDITOR
using UnityEditor;
#endif
 


public class BosqueTilemap : MonoBehaviour
{
    [Header]("Tilemap")]
    public Tilemap tilemapArboles;

    [Tooltip("Opcional: tilemap de decoración (pasto/flores) para limpiar bajo el bosque.")]
    public Tilemap tilemapDecoracion;

    [Header("Tiles")]
    public TileBase[] arboles;

    [Header("Area (en celdas)")]
    public 
}
