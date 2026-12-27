using JetBrains.Annotations;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class Reproduccion : MonoBehaviour
{
    public bool isReproduccion = false;
    public float timerForReproduction;
    public int rnd;
    public float TiempoEnElQueSePodranReproducir;
    public Reproduccion OtroAnimal;
    public AnimalesIA OtroAnimalIA;
    public AnimalesIA AnimalPath;
    public GameObject prefabAnimalito;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        AnimalPath = GetComponentInParent<AnimalesIA>();
    }

    // Update is called once per frame
    void Update()
    {
        timerForReproduction += Time.deltaTime;
        if (timerForReproduction >= TiempoEnElQueSePodranReproducir)
        {
            rnd = UnityEngine.Random.Range(0,5);
            if (rnd >= 3)
            {
                isReproduccion = true;
            } else
            {
                isReproduccion = false;
            }
            timerForReproduction = 0;
        }
        if (isReproduccion == true &&OtroAnimal != null && OtroAnimal.isReproduccion == true && OtroAnimalIA.Raza == AnimalPath.Raza)
        {
            transform.parent.position = Vector2.MoveTowards(transform.parent.position, OtroAnimal.transform.parent.position, AnimalPath.velocidad * Time.deltaTime);
            if (transform.parent.position == OtroAnimal.transform.parent.position)
            {
                //Instanciar otro animalito
                GameObject ElAnimalito = Instantiate(prefabAnimalito,transform.parent.position,quaternion.identity, transform.parent.parent);
                Vida AnotherAnimal;
                ElAnimalito.name = AnimalPath.Raza;
                AnotherAnimal = ElAnimalito.GetComponent<Vida>();
                AnotherAnimal.TiempoDeVita = 0;
                AnotherAnimal.Timering = 0;
                isReproduccion = false;
                OtroAnimal.isReproduccion = false;
            }
        }
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Reproduccion rep))
        {
            OtroAnimal = rep;
            OtroAnimalIA = rep.AnimalPath;
        }
    }
    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Reproduccion rep))
        {
            OtroAnimal = null;
            OtroAnimalIA = null;
        }
        
    }
}
