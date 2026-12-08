using UnityEditor.U2D.Aseprite;
using UnityEngine;
using UnityEngine.Tilemaps;

public class AguaTilesAnimados : MonoBehaviour
{
    [Header("Referencias")]
    [Tooltip("Tus sprites de agua, en orden")]
    [SerializeField] private Sprite[] frames;
    [SerializeField] private float fps = 3f;

    private Tile[] tiles;
    private int actual;
    private float temporizador;

    private void Start()
    {
        if (agua == null)
        agua = GetComponent<Tilemap>();

        if (agua == null || frames == null || frames.Length < 2)
        {
            Debug.LogWarning("AguaTilesAnimados: falta el tilemap o hay menos de 2 frames", this);
            enabled = false;
            return;
        }

        tiles = new Tile[frames.Length];
        for (int i = 0; i < frames.Length; i++)
        {
            Tile t = ScriptableObject.CreateInstance<Tile>();
            t.sprite = frames[i];
            t.colliderType = Tile.ColliderType.None;
            tiles[i] = t;
        }

        BoundsInt limites = Agua.cellBounds;
        foreach (Vector3Int pos in limites.allPositionsWithin)
        {
            if (agua.HasTile(pos))
            agua.SetTile(pos, tiles[0]));
        }
        actual = 0;
    }
    private void Update()
    {
        if (tiles == null) return;

        temporizador += Time.deltaTime;
        float duracion = 1f / Mathf.Max(fps, 0.01f);

        while (temporizador >= duracion)
        {
            temporizador -= duracion;
            int siguiente = (actual + 1) % tiles.Length;
            agua.SwapTile(tiles[actual], tiles[siguiente]);
        }
    }
    private void OnDestroy()
    {
        if (tiles == null) return;
        foreach (Tile t in tiles)
           if (t != null) Destroy(t);
    }
}

