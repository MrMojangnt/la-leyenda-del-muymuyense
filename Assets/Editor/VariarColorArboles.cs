using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEditor;
using UnityEditor.SceneManagement;

public class VariarColorArboles : EditorWindow
{
    [SerializeField] private string capasArboles = "Capa 2, Capa 1";
    [SerializeField] private Color colorOscuro = new Color(0.42f, 0.75f, 0.78f);
    [SerializeField] private Color colorNormal = new Color(0.88f, 1f, 0.76f);
    [SerializeField] private Color colorCalido = new Color(1f, 0.84f, 0.22f);

    [SerializeField, Range(0.02f, 0.6f)] private float tamanoManchas = 0.12f;
    [SerializeField, Range(0f, 0.5f)] private float rangoMin = 0.18f;
    [SerializeField, Range(0f, 0.5f)] private float rangoMax = 0.82f;
    [SerializeField, Range(0f, 0.3f)] private float variacionIndividual = 0.22f;
    [SerializeField, Range(0f, 1f)] private float intensidadColor = 0.85f;
    [SerializeField] private int semilla = 0;

    [SerializeField] private bool tintarSuelo = true;
    [SerializeField] private bool manchasEnSuelo = true;
    [SerializeField] private string capaSuelo = "Capa 0";
    [SerializeField] private Color colorSueloOscuro = new Color(0.72f, 0.92f, 0.56f);
    [SerializeField] private Color colorSueloClaro = new Color(1f, 0.98f, 0.58f);
    [SerializeField, Range(0.02f, 0.35f)] private float tamanoManchasSuelo = 0.09f;
    [SerializeField, Range(0.05f, 0.9f)] private float umbraManchaSuelo = 0.45f;
    [SerializeField, Range(0f, 1f)] private float intensidadSuelo = 0.8f;
    [SerializeField, Range(0.05f, 0.9f)] float umbralManchaSuelo = 0.45f;

    [MenuItem("Herramientas/Variar color de arboles")]
    private static void Abrir()
    {
        GetWindow<VariarColorArboles>("Color de arboles");
    }
    private void OnGUI()
    {
        EditorGUILayout.LabelField("Arboles", EditorStyles.boldLabel);
        capasArboles = EditorGUILayout.TextField("Capas (separadas por coma)", capasArboles);
        colorOscuro = EditorGUILayout.ColorField("Tono frio / sombra", colorOscuro);
        colorNormal = EditorGUILayout.ColorField("Tono intermedio", colorNormal);
        colorCalido = EditorGUILayout.ColorField("Tono calido / dorado", colorCalido);

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Distribucion y contraste (Arboles)", EditorStyles.boldLabel);
        tamanoManchas = EditorGUILayout.Slider("Tamano de manchas", tamanoManchas, 0.02f, 0.6f);
        rangoMin = EditorGUILayout.Slider("Contraste: minimo", rangoMin, 0f, 0.5f);
        rangoMax = EditorGUILayout.Slider("Contraste: maximo", rangoMax, 0.5f, 1f);
        variacionIndividual = EditorGUILayout.Slider("Variacion por tile", variacionIndividual, 0f, 0.3f);
        intensidadColor = EditorGUILayout.Slider("Intensidad de tinte", intensidadColor, 0f, 1f);
        semilla = EditorGUILayout.IntField("Semilla", semilla);

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Cesped / Suelo", EditorStyles.boldLabel);
        tintarSuelo = EditorGUILayout.Toggle("Tintar suelo", tintarSuelo);
        if (tintarSuelo)
        {
            capaSuelo = EditorGUILayout.TextField("Capa del suelo", capaSuelo);
            manchasEnSuelo = EditorGUILayout.Toggle("Manchas en el cesped", manchasEnSuelo);
            if (manchasEnSuelo)
            {
                colorSueloOscuro = EditorGUILayout.ColorField("Base / mancha verde", colorSueloOscuro);
                colorSueloClaro = EditorGUILayout.ColorField("Mancha clara / amarillenta", colorSueloClaro);
                tamanoManchasSuelo = EditorGUILayout.Slider("Tamano manchas cesped", tamanoManchasSuelo, 0.02f, 0.35f);
                umbralManchaSuelo = EditorGUILayout.Slider("Concentracion de mancha", umbralManchaSuelo, 0.05f, 0.9f);
                intensidadSuelo = EditorGUILayout.Slider("Intensidad cesped", intensidadSuelo, 0f, 1f);
            }
            else
            {
                colorSueloClaro = EditorGUILayout.ColorField("Color del suelo", colorSueloClaro);
                intensidadSuelo = EditorGUILayout.Slider("Intensidad suelo", intensidadSuelo, 0f, 1f);
            }
        }
        EditorGUILayout.Space();
        if (GUILayout.Button("Aplicar", GUILayout.Height(30)))
            Aplicar();
        if (GUILayout.Button("Restablecer a blanco"))
            Restablecer();
    }
    private void Aplicar()
    {
        int total = 0;

        foreach (string nombre in capasArboles.Split(','))
        {
            string nombreLimpio = nombre.Trim();
            if (string.IsNullOrEmpty(nombreLimpio))
            continue;

            Tilemap mapa = BuscarTilemap(nombre.Trim());
            if (mapa == null)
            continue;

            Undo.RegisterCompleteObjectUndo(mapa, "Variar colo de arboles");

            foreach (Vector3Int pos in mapa.cellBounds.allPositionsWithin)
            {
                if (!mapa.HasTile(pos))
                continue;

                mapa.SetTileFlags(pos, TileFlags.None);
                mapa.SetColor(pos, CalcularColorArbol(pos));
                total++;
            }
            Marcar(mapa);
        }
        if (tintarSuelo)
        {
            Tilemap suelo = BuscarTilemap(capaSuelo.Trim());
            if (suelo != null)
            {
                Undo.RegisterCompleteObjectUndo(suelo, "Tintar suelo");
                if (manchasEnSuelo)
                {
                    suelo.color = Color.white;
                    foreach (Vector3Int pos in suelo.cellBounds.allPositionsWithin)
                    {
                        if (!suelo.HasTile(pos))
                        continue;

                        suelo.SetTileFlags(pos, TileFlags.None);
                        suelo.SetColor(pos, CalcularColorCesped(pos));
                        total++;
                    }
                }
                else
                {
                    suelo.color = Color.Lerp(Color.white, colorSueloClaro, intensidadSuelo);
                }
                Marcar(suelo);
            }
        }
        Debug.Log("Color aplicado a " + total + " tiles.");
    }
    private void Restablecer()
    {
        foreach (string nombre in capasArboles.Split(','))
        {
            string nombreLimpio = nombre.Trim();
            if (string.IsNullOrEmpty(nombreLimpio))
            continue;

            Tilemap mapa = BuscarTilemap(nombre.Trim());
            if (mapa == null)
            continue;

            Undo.RegisterCompleteObjectUndo(mapa, "Restablecer color");

            foreach (Vector3Int pos in mapa.cellBounds.allPositionsWithin)
            {
                if (!mapa.HasTile(pos))
                continue;

                mapa.SetTileFlags(pos, TileFlags.None);
                mapa.SetColor(pos, Color.white);
            }
            Marcar(mapa);
        }

        if (tintarSuelo)
        {
            Tilemap suelo = BuscarTilemap(capaSuelo.Trim());
            if (suelo != null)
            {
                Undo.RegisterCompleteObjectUndo(suelo, "Restablecer suelo");
                suelo.color = Color.white;

                foreach (Vector3Int pos in suelo.cellBounds.allPositionsWithin)
                {
                    if (!suelo.HasTile(pos))
                    continue;

                    suelo.SetTileFlags(pos, TileFlags.None);
                    suelo.SetColor(pos, Color.white);
                }
                Marcar(suelo);
            }
        }
    }
    private Color CalcularColorArbol(Vector3Int pos)
    {
        float desplazamiento = 50f + semilla * 17.3f;

        float grande = Mathf.PerlinNoise(
            pos.x * tamanoManchas + desplazamiento,
            pos.y * tamanoManchas + desplazamiento
        );
        float fino = Mathf.PerlinNoise(
            pos.x * tamanoManchas * 2.8f + desplazamiento + 31f,
            pos.y * tamanoManchas * 2.8f + desplazamiento + 31f
        );
        float individual = Mathf.PerlinNoise(
            pos.x * 9.37f + desplazamiento * 1.7f,
            pos.y * 9.37f + desplazamiento * 1.7f
        ) - 0.5f;
        float ruido = grande * 0.65f + fino * 0.35f;
        ruido += individual * variacionIndividual;

        float divisorRango = Mathf.Max(0.001f, rangoMax - rangoMin);
        ruido = Mathf.Clamp01(Mathf.InverseLerp(rangoMin, rangoMax, ruido));

        Color objetivo = ruido < 0.5f
        ? Color.Lerp(colorOscuro, colorNormal, ruido / 0.5f)
        : Color.Lerp(colorNormal, colorCalido, (ruido - 0.5f) / 0.5f);

        return Color.Lerp(Color.white, objetivo, intensidadColor);
    }
    private Color CalcularColorCesped(Vector3Int pos)
    {
        float desplazamiento = 120f + semilla * 29.7f;
        float ruido = Mathf.PerlinNoise(
            pos.x * tamanoManchasSuelo + desplazamiento,
            pos.y * tamanoManchasSuelo + desplazamiento
        );
        float bordeSuave = Mathf.SmoothStep(
            Mathf.Clamp01(umbralManchaSuelo - 0.14f),
            Mathf.Clamp01(umbralManchaSuelo + 0.14f),
            ruido
        );
        Color objetivo = Color.Lerp(colorSueloOscuro, colorSueloClaro, bordeSuave);
        return Color.Lerp(Color.white, objetivo, intensidadSuelo);
    }

    private Tilemap BuscarTilemap(string nombre)
    {
        GameObject go = GameObject.Find(nombre);
        if (go == null)
        {
            Debug.LogWarning("No encuentro el objeto '" + nombre + "'.");
            return null;
        }
        Tilemap mapa = go.GetComponent<Tilemap>();
        if (mapa == null)
        Debug.LogWarning("'" + nombre + "' no tiene Tilemap.");

        return mapa;
    }
    private void Marcar(Tilemap map)
    {
        if (map == null)
        return;

        EditorUtility.SetDirty(map);
        EditorSceneManager.MarkSceneDirty(map.gameObject.scene);
    }
}