using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "WorldSettings", menuName = "World/World Settings")]
public class WorldSettings : ScriptableObject
{
    [Header("General")]
    public int seed = 12345;
    [Tooltip("Celdas por lado de cada chunk")]
    public int chunkSize = 32;

    [Header("Streaming")]
    [Range(1, 8)] public int loadRadius = 3;
    [Range(0, 4)] public int unloadExtra = 1;
    [Range(1, 4)] public int chunksPerFrame = 1;

    [Header("Relieve")]
    public float elevationScale = 0.008f;
    public float moistureScale = 0.012f;
    public float warpScale = 0.02f;
    public float warpStrength = 14f;
    public float contrast = 1.7f;
    [Range(0f, 1f)] public float waterLevel = 0.36f;
    [Range(0f, 1f)] public float plateau1 = 0.60f;
    [Range(0f, 1f)] public float plateau2 = 0.74f;

    [Header("Clima y bioma")]
    [Tooltip("Tamano de las zonas frias y calidas. Menor = zonas mas grandes")]
    public float temperatureScale = 0.006f;
    [Tooltip("Cuanto enfria la altura. Mas alto = mas nieve enb las montanas")]
    [Range(0f, 1f)] public float coolingByElevation = 0.5f;
    [Range(-0.5f, 0.5f)] public float temperatureOffset = 0f;
    [Tooltip("Por debajo de este temperatura hay nieve")]
    [Range(0f, 1f)] public float snowTemperature = 0.36f;
    public bool useBeaches = true;
    [Range(0f, 0.2f)] public float beachWidth = 0.03f;

    [Header("Rios y senderos")]
    public float riverScale = 0.010f;
    [Range(0f, 0.1f)] public float riverWidth = 0.012f;
    public float trailScale = 0.014f;
    [Range(0f, 0.1f)] public float trailWidth = 0.010f;

    [Header("Vegetacion")]
    [Range(0f, 1f)] public float forestMoisture = 0.52f;
    [Tooltip("Tamano del bloque de colocacion de arboles. 2 = denso, 3 = mas aireado")]
    public int treeBlock = 5;
    [Tooltip("Cuando se mueve cada arbol dentro de su bloque. Menos = mas separados y ordenados")]
    [Range(0, 8)] public int treeJitter = 2;
    [Range(0f, 1f)] public float forestTreeChance = 0.75f;
    [Range(0f, 1f)] public float meadowTreeChance = 0.04f;
    [Range(0f, 1f)] public float mountainTreeChance = 0.30f;
    [Range(0f, 1f)] public float snowTreeChance = 0.18f;
    [Range(0f, 1f)] public float beachTreeChance = 0.03f;
    public int rockBlock = 5;
    [Range(0f, 1f)] public float meadowRockChance = 0.05f;
    [Range(0f, 1f)] public float mountainRockChance = 0.40f;
    [Range(0f, 1f)] public float snowRockChance = 0.30f;
    [Range(0f, 1f)] public float grassVariantChance = 0.25f;

    [Header("Bosque denso")]
    [Tooltip("Ancho del borde entre bosque y claro. Menor = bosque mas definido")]
    [Range(0.04f, 0.4f)] public float forestEdgeWidth = 0.18f;
    [Tooltip("Por encima de este valor el bosque es casi todo pinos")]
    [Range(0f, 1f)] public float pineGroveThreshold = 0.56f;
    [Tooltip("Por debajo de este valor el bosque es casi todo hoja ancha. Entre los dos: mezcla")]
    [Range(0f, 1f)] public float broadleafGroveThreshold = 0.44f;
    [Tooltip("Tonos que se mezclan sobre los arboles (olivo, verde oscuro, lima...). Vacio = sin tono")]
    public Color[] treeTints;
    [Range(0f, 1f)] public float tintStrength = 0.35f;
    [Tooltip("Cuantas veces el ancho del camino se despeja de arboles")]
    [Range(1f, 6f)] public float trailClearance = 3f;
    [Tooltip("Parches de tierra: menor = mas tierra")]
    [Range(0f, 1f)] public float dirtPatchThreshold = 0.72f;
    [Tooltip("Tamanos de las zonas de pinos y de hojas ancha. Menor = zonas mas grandes")]
    public float groveScale = 0.02f;
    [Tooltip("Probabilidad de que un arbol tome un tono al azar en vez del de su zona")]
    [Range(0f, 1f)] public float tintRandom = 0.25f;
    public float tintScale = 0.04f;

    [Header ("Sotobosque")]
    public int understoryBlock = 3;
    [Range(0f, 1f)] public float bushChance = 0.45f;
    [Range(0f, 0.2f)] public float logChance = 0.02f;
    [Range(0f, 0.2f)] public float stumpChance = 0.02f;
    [Tooltip("Piedra pequenas junto a los caminos")]
    [Range(0f, 1f)] public float smallRockChance = 0.10f;

    [Header("Aldeas")]
    public int villageRegion = 96;
    [Range(0f, 1f)] public float villageChance = 0.6f;
    public float villageRadius = 12f;
    public float plazaRadius = 3f;

    [Header("Tiles de suelo")]
    [Tooltip("El primero es el paso comun; el resto son variantes")]
    public TileBase[] grassTiles;
    [Tooltip("Opcional: suelo de nieve. Vacio = usa el pasto")]
    public TileBase[] snowTiles;
    [Tooltip("Opcional: arena de playa. Vacio = usa el pasto")]
    public TileBase[] sandTiles;
    [Tooltip("Opcional: suelo de montana (tierra, roca). Vacio = usa el pasto")]
    public TileBase[] mountainGroundTiles;
    [Tooltip("Opcional: suelo oscuro de bosque (hojas, tierra con pasto). Vacio = usa el pasto")]
    public TileBase[] forestFloorTiles;
    [Tooltip("Opcional: parches de tierra. Vacio = sin parches")]
    public TileBase[] dirtTiles;

    [Header("Tiles de agua y relieve")]
    public TileBase waterTile;
    [Tooltip("Opcional: agua congelada en zonas frias")]
    public TileBase iceTile;
    public TileBase pathTile;
    public TileBase cliffTile;
    public TileBase cliffTile2;

    [Header("Tiles de decoracion")]
    public TileBase[] flowers;
    public TileBase[] mushrooms;
    public TileBase[] pebbles;
    [Tooltip("Decoracion sobre la nieve (ramitas, piedras con nieve)")]
    public TileBase[] snowDeco;
    [Tooltip("Hojas y ramitas sobre el suelo del blosque")]
    public TileBase[] leafLitter;

    [Header("Detalle del suelo (hojas, matas, hierbas sueltas)")]
    [Tooltip("Sprites pequenos y transparentes que rellenan el suelo: hojas, matas, hierba. Es lo que evita las zonas vacias")]
    public TileBase[] groundDetail;
    [Tooltip("Cantidad de detalle. 0.4 = medio, 0.7 = muy cargado")]
    [Range(0f, 1f)] public float groundDetailDensity = 0.40f;

    [Header("Prefabs de arboles (pivote en la base del sprite)")]
    public GameObject[] broadleafTrees;
    public GameObject[] pineTrees;
    [Tooltip("Opcional: pinos nevados. Vacio = usa los pinos normales")]
    public GameObject[] snowPineTrees;
    [Tooltip("Opcional: palmeras u otros arboles de playa")]
    public GameObject[] beachTrees;

    [Header("Prefabs de rocas")]
    [Tooltip("Rocas generales. Se usan cuando la lista de un bioma esta vacia")]
    public GameObject[] bigRocks;
    public GameObject[] meadowRocks;
    public GameObject[] mountainRocks;
    public GameObject[] snowRocks;

    [Header("Prefabs de sotobosque")]
    public GameObject[] bushes;
    public GameObject[] logs;
    public GameObject[] stumps;
    [Tooltip("Piedras pequenas para los bordes de los caminos")]
    public GameObject[] smallRocks;

    [Header("Prefabs de casas")]
    public GameObject[] houses;
    
    [Header("Mesetas (prefabs)")]
    public Meseta[] mesetas;
    public int mesetaRegion = 24;
    [Range(0f, 1f)] public float mesetaChance = 0.5f;

    [Header("Hongos (prefabs)")]
    public GameObject[] mushroomPrefabs;
    [Range(0f, 0.2f)] public float mushroomChance = 0.03f;
    public bool trailsInSnow = false;
    [Range(0f, 1f)] public float snowDecoDensity = 0.10f;
}
[System.Serializable]
public class Meseta
{
    public GameObject prefab;
    public Vector2Int size;
}
