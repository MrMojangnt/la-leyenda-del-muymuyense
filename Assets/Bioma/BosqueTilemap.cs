using UnityEngine;
using UnityEngine.Tilemaps;



#if UNITY_EDITOR
using UnityEditor;
#endif
 


public class BosqueTilemap : MonoBehaviour
{
    [Header("Tilemap")]
    public Tilemap tilemapArboles;

    [Tooltip("Opcional: tilemap de decoración (pasto/flores) para limpiar bajo el bosque.")]
    public Tilemap tilemapDecoracion;

    [Header("Tiles")]
    public TileBase[] arboles;

    [Header("Area (en celdas)")]
    public Vector2Int origen = new Vector2Int(0, 0);
    public Vector2Int tamano = new Vector2Int(20, 12);

    [Header("Densidad")]
    [Tooltip("Cada cuántas celdas en X se pone un arbol. Menor que el ancho del arbol = solape.")]
    [Min(1)] public int pasoX = 1;
    [Min(1)] public int pasoY = 1;
    [Tooltip("Desplaza las filas impares para forma el zigzag.")]
    public bool zigzag = true;

    [Tooltip("Probalidad de dejar un hueco (0 = bosque totalmente cerrado).")]
    [Range(0f, 0.6f)] public float probHueco = 0.05f;

    [Tooltip("Movimiento aletorio de +1 celda en X.")]
    public bool jitterX = true;

    [Header("Limpieza")]
    public bool limpiarDecoracion = true;

    [Header("Aletario")]
    public int semilla = 1;

    [ContextMenu("Pintar bosque")]
    public void Pintar()
    {
        if (tilemapArboles == null)
        {
            Debug.LogWarning("BosqueTilemap: asigna el Tilemap de árboles.");
            return;
        }
        if (arboles == null || arboles.Length == 0)
        {
            Debug.LogWarning("BosqueTilemap: asigna al menos un Tile en 'Arboles'.");
            return;
        }
        #if UNITY_EDITOR
        Undo.RegisterCompleteObjectUndo(tilemapArboles,"Pintar bosque");
        if (tilemapDecoracion != null)
        Undo.RegisterCompleteObjectUndo(tilemapArboles, "Pintar bosque");
        #endif

        var rng = new System.Random(semilla);

        if (limpiarDecoracion && tilemapDecoracion != null)
        {
            for (int x = origen.x - 2; x < origen.x + tamano.x + 2; x++)
            for (int y = origen.y -2; y < origen.y + tamano.y + 2; y++)
            tilemapDecoracion.SetTile(new Vector3Int(x, y, 0), null);
        }
        int fila = 0;
        for (int y = origen.y + tamano.y - 1; y >= origen.y; y -= pasoY, fila++)
        {
            int desplazo = (zigzag && fila % 2 == 1) ? Mathf.Max(1, pasoX / 2) : 0;

            for (int x = origen.x + desplazo; x < origen.x + tamano.x; x += pasoX)
            {
                if (rng.NextDouble() < probHueco) continue;

                int px = x;
                if (jitterX) px += rng.Next(-1, 2);

                var tile = arboles[rng.Next(arboles.Length)];
                tilemapArboles.SetTile(new Vector3Int(px, y, 0), tile);
            }
        }
    }
    [ContextMenu("Borrar bosque")]
    public void Borrar()
    {
        if(tilemapArboles == null) return;

        Vector3 a = tilemapArboles.CellToWorld(new Vector3Int(origen.x, origen.y, 0));
        Vector3 b = tilemapArboles.CellToWorld(new Vector3Int(origen.x + tamano.x, origen.y + tamano.y, 0));

        Gizmos.color = new Color(0f, 1f, 0f, 0.5f);
        Gizmos.DrawWireCube((a + b) * 0.5f, new Vector3(Mathf.Abs(b.x - a.x), Mathf.Abs(b.y - a.y), 0f));
    }
}
