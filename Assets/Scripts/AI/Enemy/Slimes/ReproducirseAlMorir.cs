using UnityEngine;

public class ReproducirseAlMorir : MonoBehaviour
{
    public DatosGeneralesEnemigos Data;
    public Enemies enemigoScript;
    public GameObject PrefabDelSlime;
    public int[] CantidadDeSlimesPorEtapa;
    public int Etapa;
    public float Dispersion = 0.5f;
    private int mitadvida;
    private bool Yamurio;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Data = GetComponent<DatosGeneralesEnemigos>();
        enemigoScript = GetComponent<Enemies>();
        mitadvida = Data.Enemigos.maxHP / 2;
    }

    // Update is called once per frame
    void Update()
    {
        
        if (Yamurio) return;

        if (Data.vida <= 0)
        {
            Yamurio = true;
            if (Etapa < CantidadDeSlimesPorEtapa.Length){
                for (int i =0; i < CantidadDeSlimesPorEtapa[Etapa]; i++)
                {
                    Vector2 offset = Random.insideUnitCircle * Dispersion;
                    Vector3 pos = transform.position + (Vector3)offset;
                    GameObject Objeto = Instantiate(PrefabDelSlime, pos, Quaternion.identity, transform.parent);

                    ReproducirseAlMorir Hijo = Objeto.GetComponent<ReproducirseAlMorir>();
                    Hijo.Etapa = Etapa + 1;
                    DatosGeneralesEnemigos datoshijo = Objeto.GetComponent<DatosGeneralesEnemigos>();
                    DatosGeneralesEnemigos datosPadre = GetComponent<DatosGeneralesEnemigos>();
                    datoshijo.enemigoScript._maxHP = mitadvida;
                    datoshijo.enemigoScript._currentHP = mitadvida;
                    
                }
                
            }
            Destroy(gameObject);
        }
    }
}