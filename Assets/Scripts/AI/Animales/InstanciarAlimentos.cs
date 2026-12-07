using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class InstanciarAlimentos : MonoBehaviour
{
    public GameObject prefab;
    public float radio = 4f;
    public float intervalo =2f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating(nameof(Generar), 1f, intervalo);
    }
    public void Generar()
    {
        Vector2 offset = Random.insideUnitCircle * radio;
        Vector3 puntoLocal = new Vector3(offset.x,offset.y, 0f);

        Vector3 puntoMundo =transform.TransformPoint(puntoLocal);

        GameObject copias =Instantiate(prefab, puntoMundo, Quaternion.identity, transform);
        Vector3 escalaPadre = transform.lossyScale;
        Vector3 escalaPrefab = prefab.transform.localScale;

        copias.transform.localScale = new Vector3(
            escalaPrefab.x / escalaPadre.x,
            escalaPrefab.y / escalaPadre.y,
            escalaPrefab.z/escalaPadre.z
        );
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawWireSphere(Vector3.zero, radio);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
