using TMPro;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public struct SlotGrimorioUI
{
    public GameObject slot;
    public Image IconoItem;
    public TextMeshPro InfoItem;
}


public class InteractuableMesaAlquimia : MonoBehaviour
{
    public bool IsActive;
    public GameObject jugadorObject;
    public Canvas GrimorioParent;
    public LibroRecetas libroRecetas;

    public int indice;//para los numeros de pagina ya me duele la espalda chucha
    public int MaxPage;//para saber cuando mostrar la pagina de la receta desconocida
    public bool ExisteReceta;

    [Header("PaginaPresentacion")]
    public GameObject PaginaPresentacion;
    public TextMeshPro TituloPaginaPresentacion;

    [Header("Vista Recetas Conocidas")]
    public GameObject PaginaRecetaConocida;
    //pagina izquierda
    public Image IconoPocion;
    public TextMeshPro NombrePocion;
    public TextMeshPro DescripcionPocion;

    //pagina derecha
    public Text TituloPaginaDerecha;
    public SlotGrimorioUI[] Slot;

    [Header("Vista Receta Desconocida")]
    public GameObject PaginaRecetaDesconocida;
    //Pagina izquierda
    public TextMeshPro TituloPaginaIzquierdaRecetaDesconocida;
    //Pagina derecha
    public TextMeshPro TituloPaginaDerechaRecetaDesconocida;

    [Header("Botones Navegación")]
    public Button botonAnterior;
    public Button botonSiguiente;
    


    void Start()
    {
        if(jugadorObject == null)
        {
            jugadorObject = GameObject.FindGameObjectWithTag("Player");
        }

        if (GrimorioParent == null)
        {
            GrimorioParent = gameObject.GetComponentInParent<Canvas>();
        }
        indice = 1;
        (MaxPage, ExisteReceta) = ObtenerMaxPageyRecetaExiste();
        //Asignar botones
        botonAnterior.onClick.AddListener(BajarIndice);
        botonSiguiente.onClick.AddListener(SubirIndice);
    }

    private void BajarIndice(){indice--; CambiarPagina();}
    private void SubirIndice(){indice++; CambiarPagina();}

    private void CambiarPagina()
    {
        switch (indice)
        {
            case 1:
                PaginaPresentacion.SetActive(true);
                PaginaRecetaConocida.SetActive(false);
                PaginaRecetaDesconocida.SetActive(false);
                break;
            case 2:
                PaginaPresentacion.SetActive(false);
                PaginaRecetaConocida.SetActive(true);
                PaginaRecetaDesconocida.SetActive(false);
                break;
            case MaxPage:
                PaginaPresentacion.SetActive(false);
                PaginaRecetaConocida.SetActive(false);
                PaginaRecetaDesconocida.SetActive(true);
                break;
            default:
                PaginaPresentacion.SetActive(true);
                PaginaRecetaConocida.SetActive(false);
                PaginaRecetaDesconocida.SetActive(false);
                break;
        }
    }

    private (int, bool) ObtenerMaxPageyRecetaExiste()
    {
        var cantidadPaginas = libroRecetas.recetas.Count;

        if(cantidadPaginas == 0)
        {
            cantidadPaginas = 2;
            return (cantidadPaginas, false);
        }
        else
        {
            cantidadPaginas += 2;
            return(cantidadPaginas, true);
        }
    }
    
    public void SetearTexto()
    {
        //Página Presentación
        TituloPaginaPresentacion.text = "EL GRAN LIBRO DE POCIONES";
        
        //Página Recetas Conocidas
        SetearRecetas();

        //Pagina Receta Desconocida
        TituloPaginaIzquierdaRecetaDesconocida.text = "No conoces mas recetas xd";
        TituloPaginaDerechaRecetaDesconocida.text = "No conocés más recetas, LOL";
        
    }

    private void SetearRecetas()
    {
        if(libroRecetas.recetas.Count == 0) return;

        //paginas izquierdas
        for(int i = 0; i < libroRecetas.recetas.Count; i++)
        {
            IconoPocion.sprite = libroRecetas.recetas[i].pocionResultante.pocionImagen;
            NombrePocion.text = libroRecetas.recetas[i].pocionResultante.nombrePocion;
            DescripcionPocion.text = libroRecetas.recetas[i].pocionResultante.descripcionPocion;
        }

        //paginas derechas
        TituloPaginaDerecha.text = "Ítems Necesarios";
    }
    public void MarcarActivo()
    {
        //isactive = tatatata
        if(IsActive == true)
        {
            var barrita = BuscarLifeHealthBar();

            barrita.enabled = false; //para que la barra de vida no se vea mientras el está haciendo la pocion

            GrimorioParent.enabled = true;
        }
    }

    public Canvas BuscarLifeHealthBar()
    {
        Canvas HealthBarPlayer = null;
        var CanvasEnJugadorObject = jugadorObject.transform.GetComponentsInChildren<Canvas>(true);

        foreach(var i in CanvasEnJugadorObject)
        {
            if(i.CompareTag("HealthBar") == true)
            {
                HealthBarPlayer = i;
                break;
            }
        }



        return HealthBarPlayer;
    }
}
