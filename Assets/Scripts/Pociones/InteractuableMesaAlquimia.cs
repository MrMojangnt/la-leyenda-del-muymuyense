using TMPro;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public struct SlotGrimorioUI
{
    public GameObject slot;
    public Image IconoItem;
    public TMP_Text InfoItem;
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

    [Header("Tiempo de Fabricación")]
    public Image progressPotionBar;
    public float TemporizadorPocion;
    private float maxDuracion;
    public bool pocionEnCurso;

    [Header("Inventario")]
    public mainCharacter jugadorScript;
    private Inventario inventarioJugador;
    private RecetaPocion recetaActual;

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

    public Image IconoPocionObtenida;
    public Button botonCraftear;
    public TMP_Text textoBotonCraftear;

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
        if (jugadorObject == null)
        {
            jugadorObject = GameObject.FindGameObjectWithTag("Player");
        }

        if (jugadorObject != null && jugadorScript == null)
        {
            jugadorScript = jugadorObject.GetComponent<mainCharacter>();
        }

        inventarioJugador = InicializarInventario();

        if (inventarioJugador == null)
        {
            Debug.LogWarning("El jugador no tiene asignado un inventario");
        }

        if (GrimorioParent == null)
        {
            GrimorioParent = gameObject.GetComponentInParent<Canvas>();
        }

        if (progressPotionBar != null)
        {
            progressPotionBar.enabled = false;
        }

        indice = 1;
        (MaxPage, ExisteReceta) = ObtenerMaxPageyRecetaExiste();

        CambiarPagina();
        SetearTexto();


        if (textoBotonCraftear == null)
        {
            textoBotonCraftear = GetComponentInChildren<TMP_Text>();
        }

        //Asignar botones
        if (botonCraftear != null)
        {
            botonCraftear.onClick.RemoveAllListeners();
            botonCraftear.onClick.AddListener(EmpezarCrafteo);
        }

        if (botonAnterior != null && botonSiguiente != null && botonSalir != null)
        {
            botonAnterior.onClick.AddListener(BajarIndice);
            botonSiguiente.onClick.AddListener(SubirIndice);
            ConfigurarBotonSalir();
        }
    }

    private void FixedUpdate()
    {
        ActualizarPotionBar();

        if (ExisteReceta == true && indice > 1 && indice < MaxPage)
        {
            ActualizarBotonCraftear();
        }
    }
    private void BajarIndice() { indice--; CambiarPagina(); }
    private void SubirIndice() { indice++; CambiarPagina(); }
    private void ConfigurarBotonSalir()
    {
        if (botonSalir == null) return;

        botonSalir.onClick.RemoveAllListeners();

        if (pocionEnCurso == false)
        {
            botonSalir.onClick.AddListener(Salir);
        }
        else
        {
            botonSalir.onClick.AddListener(DesactivarLibro);
        }
    }

    private void Salir() { Destroy(gameObject); }
    private void DesactivarLibro() { gameObject.SetActive(false); }

    private Inventario InicializarInventario()
    {
        if (jugadorScript != null && jugadorScript.inventarioJugador != null)
        {
            return jugadorScript.inventarioJugador;
        }

        if (jugadorObject != null)
        {
            Inventario inventario = jugadorObject.GetComponent<Inventario>();
            if (inventario != null)
            {
                return inventario;
            }

            inventario = jugadorObject.GetComponentInChildren<Inventario>(true);
            if (inventario != null)
            {
                return inventario;
            }

            inventario = jugadorObject.GetComponentInParent<Inventario>(true);
            if (inventario != null)
            {
                return inventario;
            }
        }

        return FindFirstObjectByType<Inventario>();
    }

    private void ValidarIndice()
    {
        if (indice <= 0)
        {
            indice = 1;
        }
        else if (indice >= MaxPage)
        {
            indice = MaxPage;
        }
    }

    private void CambiarPagina()
    {
        RecetaPocion recetaSeleccionada;

        ValidarIndice();
        recetaActual = null;

        if (indice == 1)
        {
            PaginaPresentacion.SetActive(true);
            PaginaRecetaConocida.SetActive(false);
            PaginaRecetaDesconocida.SetActive(false);

            botonAnterior.enabled = false;
            botonSiguiente.enabled = true;
            PuedeCraftear = false;
            ActualizarBotonCraftear();
        }
        else if (indice >= 2 && indice < MaxPage && ExisteReceta == true)
        {
            PaginaPresentacion.SetActive(false);
            PaginaRecetaConocida.SetActive(true);
            PaginaRecetaDesconocida.SetActive(false);

            botonAnterior.enabled = true;
            botonSiguiente.enabled = true;
            if (libroRecetas != null && libroRecetas.recetas != null && libroRecetas.recetas.Count > 0)
            {
                int temp = indice - 2;
                if (temp >= 0 && temp < libroRecetas.recetas.Count)
                {
                    recetaSeleccionada = libroRecetas.recetas[temp];
                    recetaActual = recetaSeleccionada;
                    SetearRecetas();
                    SetearSlots(recetaSeleccionada);
                }
            }
        }
        else if (indice >= 2 && indice == MaxPage)
        {
            PaginaPresentacion.SetActive(false);
            PaginaRecetaConocida.SetActive(false);
            PaginaRecetaDesconocida.SetActive(true);

            botonAnterior.enabled = true;
            botonSiguiente.enabled = false;
            PuedeCraftear = false;
            ActualizarBotonCraftear();
        }
    }


    private (int, bool) ObtenerMaxPageyRecetaExiste()
    {
        if (libroRecetas == null || libroRecetas.recetas == null)
        {
            return (2, false);
        }

        var cantidadPaginas = libroRecetas.recetas.Count;

        if (cantidadPaginas == 0)
        {
            cantidadPaginas = 2;
            return (cantidadPaginas, false);
        }
        else
        {
            cantidadPaginas += 2;
            return (cantidadPaginas, true);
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
        if (libroRecetas == null || libroRecetas.recetas == null || libroRecetas.recetas.Count == 0) return;

        var temp = indice - 2;
        if (temp < 0 || temp >= libroRecetas.recetas.Count) return;

        RecetaPocion receta = libroRecetas.recetas[temp];
        if (receta == null || receta.pocionResultante == null) return;

        //paginas izquierdas
        IconoPocion.sprite = receta.pocionResultante.pocionImagen;
        NombrePocion.text = receta.pocionResultante.nombrePocion;
        DescripcionPocion.text = receta.pocionResultante.descripcionPocion;

        //paginas derechas
        TituloPaginaDerecha.text = "Ítems Necesarios";
        IconoPocionObtenida.sprite = receta.pocionResultante.pocionImagen;

        textoBotonCraftear.text = "Craftear";
    }

    private int ContarItemEnInventario(ItemData itemBuscado)
    {
        if (inventarioJugador == null || itemBuscado == null) return 0;

        if (inventarioJugador.slots == null) return 0;

        int total = 0;

        for (int i = 0; i < inventarioJugador.slots.Count; i++)
        {
            SlotInventario slotInv = inventarioJugador.slots[i];
            if (slotInv == null || slotInv.item == null) continue;

            if (slotInv.item == itemBuscado)
            {
                total += slotInv.cantidad;
            }
        }

        return total;
    }

    private void SetearSlots(RecetaPocion receta)
    {
        if (Slot == null) return;

        for (int i = 0; i < Slot.Length; i++)
        {
            bool tieneMaterial = false;

            if (receta != null && receta.MaterialesRequeridos != null)
            {
                if (i < receta.MaterialesRequeridos.Count)
                {
                    tieneMaterial = true;
                }

            }

            if (Slot[i].slot != null)
            {
                Slot[i].slot.SetActive(tieneMaterial);
            }

            Slot[i].ItemCompleto = false;

            if (tieneMaterial == false) continue;

            IngredienteReceta ingrediente = receta.MaterialesRequeridos[i];
            ItemData itemInfo = null;
            int cantidadRequerida = 1;
            int cantidadActual;

            if (ingrediente != null)
            {
                itemInfo = ingrediente.item;

                if (ingrediente.cantidad > 0)
                {
                    cantidadRequerida = ingrediente.cantidad;
                }
            }

            cantidadActual = ContarItemEnInventario(itemInfo);

            Sprite spriteIngrediente = null;
            string nombre = "Ítem faltante";
            
            if (itemInfo != null)
            {
                spriteIngrediente = itemInfo.iconoItem;
                nombre = itemInfo.nombreItem;
            }

            if (Slot[i].IconoItem != null)
            {
                Slot[i].IconoItem.sprite = spriteIngrediente;
            }

            if (Slot[i].InfoItem != null)
            {
                Slot[i].InfoItem.text = $"{nombre} ({cantidadActual} / {cantidadRequerida})";
            }

            if (itemInfo != null && cantidadActual >= cantidadRequerida)
            {
                Slot[i].ItemCompleto = true;
            }
        }

        PuedeCraftear = VerificarCrafteo();
        ActualizarBotonCraftear();
    }

    private void ActualizarBotonCraftear()
    {
        if (botonCraftear == null) return;

        if (textoBotonCraftear == null) return;

        if (PuedeCraftear == true && pocionEnCurso == false)
        {
            textoBotonCraftear.text = "Craftear";
            botonCraftear.interactable = true;
        }
        else if (pocionEnCurso == true)
        {
            textoBotonCraftear.text = "Crafteando...";
            botonCraftear.interactable = false;
        }
        else
        {
            textoBotonCraftear.text = ". . .";
            botonCraftear.interactable = false;
        }
    }

    private void ActualizarPotionBar()
    {
        if (progressPotionBar == null) return;
        if (pocionEnCurso == false) return;

        TemporizadorPocion += Time.deltaTime;
        progressPotionBar.fillAmount = TemporizadorPocion / maxDuracion;

        if (TemporizadorPocion >= maxDuracion) TerminarCrafteo();
    }

    private void CalcularMaximaDuracion()
    {
        if (jugadorScript == null) return;

        if (jugadorScript._wisdom > 100) jugadorScript._wisdom = 100;

        int multiplicador = jugadorScript._wisdom switch //multiplicador pero realmente resta xd
        {
            0 => -45,
            int when jugadorScript._wisdom > 0 && jugadorScript._wisdom <= 5 => -40,
            int when jugadorScript._wisdom > 5 && jugadorScript._wisdom <= 10 => -35,
            int when jugadorScript._wisdom > 10 && jugadorScript._wisdom <= 15 => -30,
            int when jugadorScript._wisdom > 15 && jugadorScript._wisdom <= 20 => -25,
            int when jugadorScript._wisdom > 20 && jugadorScript._wisdom <= 25 => -20,
            int when jugadorScript._wisdom > 25 && jugadorScript._wisdom <= 30 => -15,
            int when jugadorScript._wisdom > 30 && jugadorScript._wisdom <= 35 => -10,
            int when jugadorScript._wisdom > 35 && jugadorScript._wisdom <= 40 => -5,
            int when jugadorScript._wisdom > 40 && jugadorScript._wisdom <= 45 => 0,
            int when jugadorScript._wisdom > 45 && jugadorScript._wisdom <= 50 => 5,
            int when jugadorScript._wisdom > 50 && jugadorScript._wisdom <= 55 => 10,
            int when jugadorScript._wisdom > 55 && jugadorScript._wisdom <= 60 => 15,
            int when jugadorScript._wisdom > 60 && jugadorScript._wisdom <= 65 => 20,
            int when jugadorScript._wisdom > 65 && jugadorScript._wisdom < 70 => 25,
            int when jugadorScript._wisdom >= 70 => 30,
            _ => -45
        };

        maxDuracion -= multiplicador;

        if (maxDuracion <= 0)
        {
            maxDuracion = 10;
        }
    }

    private void EmpezarCrafteo()
    {
        if (pocionEnCurso == true) return;

        inventarioJugador = InicializarInventario();
        if (recetaActual != null)
        {
            SetearSlots(recetaActual);
        }

        if (VerificarCrafteo() == true)
        {
            maxDuracion = Random.Range(25f, 35f);
            CalcularMaximaDuracion();

            TemporizadorPocion = 0f;
            progressPotionBar.fillAmount = 0f;

            pocionEnCurso = true;
            progressPotionBar.enabled = true;

            ActualizarBotonCraftear();
            ConfigurarBotonSalir();
        }
    }

    private bool ConsumirIngredientes(RecetaPocion receta)
    {
        if (receta == null || receta.MaterialesRequeridos == null) return false;
        if (inventarioJugador == null || inventarioJugador.slots == null) return false;

        for (int i = 0; i < receta.MaterialesRequeridos.Count; i++)
        {
            IngredienteReceta req = receta.MaterialesRequeridos[i];
            if (req == null || req.item == null) return false;

            int cantidadReq = 1;
            if (req.cantidad > 0)
            {
                cantidadReq = req.cantidad;
            }

            if (ContarItemEnInventario(req.item) < cantidadReq)
            {
                return false;
            }

        }

        for (int i = 0; i < receta.MaterialesRequeridos.Count; i++)
        {
            IngredienteReceta req = receta.MaterialesRequeridos[i];
            int restante = 1;

            if (req.cantidad > 0)
            {
                restante = req.cantidad;
            }

            for (int j = inventarioJugador.slots.Count - 1; j >= 0; j--)
            {
                if (restante <= 0)
                {
                    break;
                }

                SlotInventario slotInv = inventarioJugador.slots[j];
                if (slotInv == null)
                {
                    continue;
                }

                if (slotInv.item != req.item)
                {
                    continue;
                }

                int cantidadARestar = slotInv.cantidad;
                if (restante < cantidadARestar)
                {
                    cantidadARestar = restante;
                }

                slotInv.cantidad -= cantidadARestar;
                restante -= cantidadARestar;

                if (slotInv.cantidad <= 0)
                {
                    inventarioJugador.slots.RemoveAt(j);
                }
            }

            if (inventarioJugador.indiceItemSelected >= inventarioJugador.slots.Count)
            {
                inventarioJugador.indiceItemSelected = inventarioJugador.slots.Count - 1;
            }

            if (inventarioJugador.indiceItemSelected < 0)
            {
                inventarioJugador.indiceItemSelected = 0;
            }

        }
        return true;
    }

    private void TerminarCrafteo()
    {
        pocionEnCurso = false;

        progressPotionBar.enabled = false;
        TemporizadorPocion = 0f;
        progressPotionBar.fillAmount = 0f;

        if (recetaActual != null)
        {
            bool ingredienteConsumido = ConsumirIngredientes(recetaActual);
            if (ingredienteConsumido == true)
            {
                if (recetaActual.pocionResultanteItem != null && inventarioJugador != null)
                {
                    inventarioJugador.AgregarItem(recetaActual.pocionResultanteItem, 1);
                }
            }

            SetearSlots(recetaActual);
        }

        ConfigurarBotonSalir();
        ActualizarBotonCraftear();
    }
    public bool VerificarCrafteo()
    {
        if (recetaActual == null) return false;
        if (recetaActual.MaterialesRequeridos == null || recetaActual.MaterialesRequeridos.Count == 0)
        {
            return false;
        }

        if (Slot == null) return false;
        if (Slot.Length == 0) return false;

        var limite = Slot.Length;

        if (recetaActual.MaterialesRequeridos.Count < limite)
        {
            limite = recetaActual.MaterialesRequeridos.Count;
        }
        for (int i = 0; i < limite; i++)
        {
            if (Slot[i].ItemCompleto == false) return false;
        }

        return true;
    }


}