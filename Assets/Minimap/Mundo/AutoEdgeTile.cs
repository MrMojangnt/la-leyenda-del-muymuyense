using NUnit.Framework;
using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "AutoEdgeTile", menuName = "World/Auto Edge Tile")]
public class AutoEdgeTile : TileBase
{
    [Header("Centro y bordes")]
    public Sprite center;
    public Sprite top;
    public Sprite bottom;
    public Sprite left;
    public Sprite right;

    [Header("Esquinas")]
    public Sprite topLeft;
    public Sprite topRight;
    public Sprite bottomLeft;
    public Sprite bottomRight;

    [Header("Colision")]
    [Tooltip("Los tiles del borde de abajo (la roca) bloquean el paso. Necesita un Tilemap Collider 2D en el Tilemap")]
    public bool solidBottom = true;

    public override void RefreshTile(Vector3Int position, ITilemap tilemap)
    {
        base.RefreshTile(position, tilemap);

        for (int dx = -1; dx <= 1; dx++)
        for (int dy = -1; dy <= 1; dy++)
            {
                if (dx == 0 && dy == 0) continue;
                var p = new Vector3Int(position.x + dx, position.y + dy, position.z);
                if (tilemap.GetTile(p) == this) tilemap.RefreshTile(p);
            }
    }
    public override void GetTileData(Vector3Int position, ITilemap tilemap, ref TileData tileData)
    {
        bool up = Has(tilemap, position + Vector3Int.up);
        bool down = Has(tilemap, position + Vector3Int.down);
        bool lf = Has(tilemap, position + Vector3Int.left);
        bool rt = Has(tilemap, position + Vector3Int.right);

        Sprite s;
        bool bottomRow = false;

        if (!up && !lf) s = topLeft;
        else if (!up && !rt) s = topRight;
        else if (!down && !lf) { s = bottomLeft; bottomRow = true; }
        else if (!down && !rt) { s = bottomRight; bottomRow = true; }
        else if (!up) s = top;
        else if (!down) { s = bottom; bottomRow = true; }
        else if  (!lf) s = left;
        else if (!rt) s = right;
        else s = center;

        tileData.sprite = s != null ? s : center;
        tileData.color = Color.white;
        tileData.flags = TileFlags.LockTransform;
        tileData.colliderType = (solidBottom && bottomRow) ? Tile.ColliderType.Grid : Tile.ColliderType.None;
    }

    bool Has(ITilemap tilemap, Vector3Int p)
    {
        return tilemap.GetTile(p) == this;
    }
}
