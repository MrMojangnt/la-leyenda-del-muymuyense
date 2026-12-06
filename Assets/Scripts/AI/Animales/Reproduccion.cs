using UnityEngine;

public class Reproduccion : MonoBehaviour
{
    public bool isReproduccion = false;
    public float timerForReproduction;
    public int rnd;
    public float TiempoEnElQueSePodranReproducir;
    public Reproduccion OtroAnimal;
    public AnimalesIA AnimalPath;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timerForReproduction += Time.deltaTime;
        if (timerForReproduction >= TiempoEnElQueSePodranReproducir)
        {
            rnd = Random.Range(0,5);
            if (rnd >= 3)
            {
                isReproduccion = true;
            } else
            {
                isReproduccion = false;
            }
            timerForReproduction = 0;
        }
        if (OtroAnimal != null && OtroAnimal.isReproduccion == true)
        {
            transform.parent.position = Vector2.MoveTowards(transform.parent.position, OtroAnimal.transform.parent.position, AnimalPath.velocidad * Time.deltaTime);
            if (transform.parent.position == OtroAnimal.transform.parent.position)
            {
                //Instanciar otro animalito
                isReproduccion = false;
            }
        }
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Reproduccion rep))
        {
            OtroAnimal = rep;
        }
    }
    void OnTriggerExit2D(Collider2D collision)
    {
        OtroAnimal = null;
    }
}
