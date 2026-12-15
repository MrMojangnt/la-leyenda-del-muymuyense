using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public struct SlotGrimorioUI
{
    public GameObject slot;
    public Image IconoItem;
    public Text InfoItem;
    public bool ItemCompleto;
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
    public bool PuedeCraftear;
    public bool LibroAbierto;

    public ItemPociones[] ItemsDisponibles;

    [Header("PaginaPresentacion")]
    public GameObject PaginaPresentacion;
    public TMP_Text TituloPaginaPresentacion;

    [Header("Vista Recetas Conocidas")]
    public GameObject PaginaRecetaConocida;
    //pagina izquierda
    public Image IconoPocion;
    public TMP_Text NombrePocion;
    public TMP_Text DescripcionPocion;

    //pagina derecha
    public TMP_Text TituloPaginaDerecha;
    public SlotGrimorioUI[] Slot;
    public Button botonCraftear;

    [Header("Vista Receta Desconocida")]
    public GameObject PaginaRecetaDesconocida;
    //Pagina izquierda
    public TMP_Text TituloPaginaIzquierdaRecetaDesconocida;
    //Pagina derecha
    public TMP_Text TituloPaginaDerechaRecetaDesconocida;

    [Header("Botones Navegación")]
    public Button botonAnterior;
    public Button botonSiguiente;
    public Button botonSalir;
    


    void Start()
    {
        LibroAbierto = true;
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

        MarcarActivo();
        CambiarPagina();
        //Asignar botones
        botonAnterior.onClick.AddListener(BajarIndice);
        botonSiguiente.onClick.AddListener(SubirIndice);
        botonSalir.onClick.AddListener(Salir);
    }

    private void BajarIndice(){indice--; CambiarPagina();}
    private void SubirIndice(){indice++; CambiarPagina();}
    private void Salir() {LibroAbierto = false; Destroy(gameObject);}

    private void ValidarIndice()
    {
        if(indice <= 0)
        {
            indice =1;
        }
        else if(indice >= MaxPage)
        {
            indice = MaxPage;
        }
    }
    private void CambiarPagina()
    {
        ValidarIndice();

        if(indice == 1)
        {
            PaginaPresentacion.SetActive(true);
            PaginaRecetaConocida.SetActive(false);
            PaginaRecetaDesconocida.SetActive(false);
        }
        else if(indice == 2)
        {
            PaginaPresentacion.SetActive(false);
            if(ExisteReceta == true)
            {
                PaginaRecetaConocida.SetActive(true);
                PaginaRecetaDesconocida.SetActive(false);
            }
            else
            {
                PaginaRecetaConocida.SetActive(false);
                PaginaRecetaDesconocida.SetActive(true);
            }
        }
        else if(indice == MaxPage)
        {
            PaginaPresentacion.SetActive(false);
            PaginaRecetaConocida.SetActive(false);
            PaginaRecetaDesconocida.SetActive(true);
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
        if(libroRecetas == null) return;

        if(libroRecetas.recetas == null) return;

        if(libroRecetas.recetas.Count == 0) return;
        var temp = indice -2;

        //paginas izquierdas
        IconoPocion.sprite = libroRecetas.recetas[temp].pocionResultante.pocionImagen;
        NombrePocion.text = libroRecetas.recetas[temp].pocionResultante.nombrePocion;
        DescripcionPocion.text = libroRecetas.recetas[temp].pocionResultante.descripcionPocion;

        //paginas derechas
        TituloPaginaDerecha.text = "Ítems Necesarios";
    }

    private ItemPociones ObtenerItemPorMaterial(MaterialItem material)
    {
        if(ItemsDisponibles == null) return null;

        for(int i =0; i<ItemsDisponibles.Length; i++)
        {
            if(ItemsDisponibles[i] != null && ItemsDisponibles[i].Material == material)
            {
                return ItemsDisponibles[i];
            }
        }

        return null;
    }

    private void SetearSlots(RecetaPocion receta)
    {
        if(Slot == null) return;
        bool tieneMaterial;

        for(int i = 0; i<Slot.Length; i++)
        {
            tieneMaterial = receta!= null && receta.MaterialesRequeridos != null
            && i<receta.MaterialesRequeridos.Count;

            if(Slot[i].slot != null)
            {
                Slot[i].slot.SetActive(tieneMaterial);
            }

            if(tieneMaterial == false) continue;

            MaterialItem materialReceta = receta.MaterialesRequeridos[i];
            ItemPociones itemInfo = ObtenerItemPorMaterial(materialReceta);

            if(Slot[i].IconoItem != null)
            {
                Slot[i].IconoItem.sprite = itemInfo != null ? itemInfo.ItemImagen : null;
            }
            
            if(Slot[i].InfoItem != null)
            {
                Slot[i].InfoItem.text = itemInfo != null ? itemInfo.nombreItem : materialReceta.ToString();
            }

        }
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

    public bool EmpezarCrafteo()
    {
        for(int i = 0; i < Slot.Length; i++)
        {
            if(Slot[i].ItemCompleto == false) return false;
        }

        return true;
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