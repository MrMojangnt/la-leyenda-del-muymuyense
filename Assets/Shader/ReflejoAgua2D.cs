using UnityEngine;
using UnityEngine.Tilemaps;

public class ReflejoAgua2D : MonoBehaviour
{
    [Header("Referencia")]
    [SerializeField] private SpriteRenderer origen;
    [SerializeField] private Tilemap agua;
    [SerializeField] private string nombreTilemapAgua = "Agua";

    [Header("Posicion de los pies")]
    [Tooltip("Distancia desde el borde inferior del frame hasta los pies del muneco")]
    [SerializeField] private float alturaPies = 2f;
    [SerializeField] private float separacion = 0.02f;

    [Header("Aspecto del reflejo")]
    [SerializeField] private Color tinte = new Color(0.55f, 0.7f, 0.9f);
    [SerializeField, Range(0f, 1f)] private float opacidad = 0.5f;


    [Header("Ondulacion")]
    [SerializeField] private float amplitud = 0.04f;
    [SerializeField] private float velocidad = 3f;

    [Header("Transicion")]
    [SerializeField] private float velocidadFundido = 6f;

    private SpriteRenderer reflejo;
    private float opacidadActual;

    private void Awake()
    {
        if (origen == null)
            origen = GetComponentInChildren<SpriteRenderer>();
        
        if (agua == null)
        {
            GameObject go = GameObject.Find(nombreTilemapAgua);
            if (go != null)
               agua = go.GetComponent<Tilemap>();
        }

        GameObject objeto = new GameObject("Reflejo");
        reflejo = objeto.AddComponent<SpriteRenderer>();
        reflejo.enabled = false;

        if (origen != null)
        reflejo.sharedMaterial = origen.sharedMaterial;
    }
    private void LateUdpate()
    {
        if (origen == null || agua == null || origen.sprite == null)
        {
            reflejo.enabled = false;
            return;
        }
        float escalaY = Mathf.Abs(origen.transform. lossyScale.y);
        float lineaPies = origen.bounds.min.y + alturaPies * escalaY;

        Vector3 pies = new Vector3(origen.transform.position.x, lineaPies, 0f);
        bool sobreAgua = agua.HasTile(agua.WorldToCell(pies));

        float objetivo = sobreAgua ? opacidad : 0f;
        opacidadActual = Mathf.MoveTowards(
            opacidadActual, objetivo, velocidadFundido * Time.deltaTime);
        
        if (opacidadActual <= 0.001f)
        {
            reflejo.enabled = false;
            return;
        }
        reflejo.enabled = true;
        reflejo.sprite = origen.sprite;
        reflejo.flipX = origen.flipX;
        reflejo.flipX = origen.flipY;
        reflejo.sortingLayerID = origen.sortingLayerID;
        reflejo.sortingOrder = origen.sortingOrder - 1;

        Color c = tinte;
        c.a = opacidadActual;
        reflejo.color = c;

        Vector3 pos = origen.transform.position;
        pos.x += Mathf.Sin(Time.time * velocidad) * amplitud;
        reflejo.transform.position = pos;
        reflejo.transform.localScale = origen.transform.lossyScale;

        float ajuste = (lineaPies - separacion) - (reflejo.bounds.max.y - alturaPies * escalaY);
        pos.y += ajuste;
        reflejo.transform.position = pos;
    }
}
