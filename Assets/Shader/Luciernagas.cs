using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.Analytics;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;
using UnityEngine.UIElements;

public class Luciernagas : MonoBehaviour
{
    private class Luciernaga
    {
        public Transform t;
        public SpriteRenderer sr;
        public Vector2 centro;
        public float semilla;
        public float fase;
        public float velPapadeo;
        public bool activa;
    }
    [Header( "Referencias")]
    [SerializeField] private Camera camara;
    [SerializeField] private Light2D luzGlobal;
    [Tooltip("Opcional: tilemap de arboles. Si lo pones, solo hay lucierganas cerca de arboles")]
    [SerializeField] private Tilemap arboles;

    [Header("Cantidad y zona")]
    [SerializeField] private int cantidad = 40;
    [SerializeField] private float margenCamara = 2f;
    [SerializeField] private float radioArbolesCeldas = 3;

    [Header("Movimientos")]
    [SerializeField] private float velocidad = 0.4f;
    [SerializeField] private float radioVuelo = 0.6f;

    [Header("Brillo")]
    [SerializeField] private Vector2 parpadeo = new Vector2(0.8f, 2f);
    [SerializeField] private Color color = new Color (0.85f, 1f, 0.4f);
    [SerializeField] private int ordenVisual = 8;

    [Header("Noche")]
    [SerializeField] private float globalNoche = 0.35f;
    [SerializeField] private float globalDia = 0.8f;

    private Luciernaga[] lista;
    private Sprite sprite;

    private void Start()
    {
        if (camara == null)
        camara = Camara.main;

        if (luzGlobal == null)
        {
            GameObject go = GameObject.Find("Global Light 2D");
            if (go != null)
            luzGlobal = go.GetComponent<Light2D>();
        }
        if (camara == null)
        {
            Debug.LogWarning("Luciernagas: no hay camara", this);
            enabled = false;
            return;
        }
        sprite = CrearSprite();

        Shader unlit = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
        Material mat = unlit != null? new Material(unlit) : null;

        lista = new Luciernaga[cantidad];

        for (int i = 0; i < cantidad; i++)
        {
            GameObject go = new GameObject("Luciernaga");
            go.transform.SetParent(transform, false);

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = ordenVisual;
            if (mat != null)
            sr.sharedMaterial = mat;

            Luciernaga l = new Luciernaga();
            l.t = go.transform;
            l.sr = sr;
            l.semilla = Random.value * 100f;
            l.fase = Random.value * 6.28f;
            l.velParpadeo = Random.Range(parpadeo.x, parpadeo.y); 
            lista[i] = l;

            Reubicar[l];
        }
    }
    private void Udpate()
    {
        if (lista == null)
        return;

        float factor = FactorNoche();
        bool hayNoche = factor > 0.01f;

        float alto = camara.orthographicSize;
        float ancho = alto *  camara.aspect;
        Vector3 c = camara.transform.position;

        foreach (Luciernaga l in lista)
        {
            if (!hayNoche)
            {
                l.sr.enabled = false;
                continue;
            }
            if (!l.activa)
            {
                l.sr.enabled = false;
                continue;
            }
        }
        if (Mathf.Abs(l.centro.x - c.x) > ancho + margenCamara ||
        Mathf.Abs(l.centro.y - c.y) > alto + margenCamara)
        {
            Reubicar(l);
            if (!l.activa)
            {
                l.sr.enabled = false;
                continue;
            }
        }
        if (Mathf.Abs(l.centro.x - c.x) > ancho + margenCamara ||
            Mathf.Abs(l.centro))
    }
}

