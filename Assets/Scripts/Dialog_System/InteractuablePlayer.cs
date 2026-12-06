using TMPro;
using Unity.Hierarchy.Editor;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.UI;
using System.Collections;
using System;
using Unity.Mathematics.Geometry;
using JetBrains.Annotations;
using System.Data.Common;
public class InteractuablePlayer : MonoBehaviour
{
    //Menu de interaccion
    [Header("Menu de interaccion")]
    public GameObject MenuDeInteraccion;    public GameObject TextoDeDialogoInter;
    public GameObject TextoInteractuableInter;
    public bool CanInteract = true;
    public Interactuador ObjetoInteractuador;
    [Header("Ubicacion NPC")]
    public Transform UbicacionNPC;
    [Header("Menu de dialogo")]
    //Panel de dialogo
    public GameObject PanelDeDialogo;
    public TMP_Text TextoDeDialogo;
    public TMP_Text NombreNPCTXT;
    public GameObject ImagenNPC;
    public int indexDialogo = 0;
    //Panel de Ventas (rol vendedor)
    [Header("Panel de ventas")]
    public GameObject PanelDeVentas;
    public GameObject[] EscanosDeProductos;
    public GameObject[] ImagenesDeProductos;
    public TMP_Text[] NombresDeProductos;
    public TMP_Text[] PreciosDeProductos;
    [Header("Panel del cazador")]
    public GameObject PanelDeCaza;
    public GameObject[] EscanosDeCriminales;
    public GameObject[] ImagenesCriminales;
    public TMP_Text[] NombresCriminales;
    public TMP_Text[] DescripcionCriminales;
    [Header("Panel del criminal")]
    public GameObject PanelCriminal;
    public TMP_Text NombreCriminal;
    public TMP_Text DescripcionCriminal;
    public TMP_Text RecompensaCriminal;
    public GameObject ImagenCriminal;

    [Header("Sobre el jugador")]
    public Movimiento MovimientoDelJugador;
    [Header("Camara")]
    public MovimientoCamaraCD MovimientoCamara;

    

    //Corutina para escribir de apoco con animacion
    public IEnumerator Escribir(string mensaje)
    {
        TextoDeDialogo.text = mensaje;
        TextoDeDialogo.maxVisibleCharacters = 0;
        TextoDeDialogo.ForceMeshUpdate(); // para que textInfo tenga el conteo correcto

        int total = TextoDeDialogo.textInfo.characterCount;
        for (int i = 0; i <= total; i++)
        {
            TextoDeDialogo.maxVisibleCharacters = i;
            yield return new WaitForSeconds(0.04f);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    
    // Update is called once per frame
    void OnTriggerEnter2D(Collider2D collision)
    {
        UbicacionNPC = collision.transform.parent;
        if (collision.gameObject.CompareTag("Interactuable"))
        {
            MenuDeInteraccion.SetActive(true);
        }
        //Obtener Si es true o no el dialogo y interactuable
        if (collision.TryGetComponent(out Interactuador interactuador))
        {
            ObjetoInteractuador = interactuador;

            if (ObjetoInteractuador.IsDialog == true)
            {
                TextoDeDialogoInter.SetActive(true);
            }
            if (ObjetoInteractuador.IsInteractuable == true)
            {
                TextoInteractuableInter.SetActive(true);
            }
            if (ObjetoInteractuador.IsDialog != true || ObjetoInteractuador.IsInteractuable !=true)
            {
                MenuDeInteraccion.SetActive(false);
            }
            
        }
        if (collision.gameObject.CompareTag("Cazado") && collision.TryGetComponent(out Interactuador CazadoScript))
        {
            ObjetoInteractuador = CazadoScript;
            
        }
        
        
    }
    void OnTriggerExit2D(Collider2D collision)
    {
        UbicacionNPC = null;
        if (collision.gameObject.CompareTag("Interactuable"))
        {
            MenuDeInteraccion.SetActive(false);
        }
        if (collision.TryGetComponent(out Interactuador interactuador))
        {
            ObjetoInteractuador = null;
        }
    }
    //Boton de dialogo para avanzar void
    public void AumentarIndexDialogo()
    {
        if (ObjetoInteractuador.AleatoriosDialogos == false){
            indexDialogo++;
        
            if (indexDialogo >= ObjetoInteractuador.Dialogos.Length)
            {
                StartCoroutine(MovimientoCamara.MoverA(MovimientoCamara.Jugador.position, 0.05f));
                indexDialogo = 0;
                PanelDeDialogo.SetActive(false);
                CanInteract = true;
                MovimientoDelJugador._speed = 6;
            }
            else
            {
                StartCoroutine(Escribir(ObjetoInteractuador.Dialogos[indexDialogo]));
            }
        }
        if (ObjetoInteractuador.AleatoriosDialogos == true)
        {
            indexDialogo = 0;
            PanelDeDialogo.SetActive(false);
            CanInteract = true;
            MovimientoDelJugador._speed = 6;
            StartCoroutine(MovimientoCamara.MoverA(MovimientoCamara.Jugador.position, 0.05f));
        }
    }
    //Boton de cerrar venta
    public void CerrarVentana(string Quecerrar)
    {
        if (Quecerrar == "PanelCriminal")
        {
            StartCoroutine(MovimientoCamara.MoverA(MovimientoCamara.Jugador.position, 0.05f));
            PanelCriminal.SetActive(false);
            CanInteract = true;
            MovimientoDelJugador._speed = 6;
        }
        if (Quecerrar == "PanelDeVentas")
        {
            StartCoroutine(MovimientoCamara.MoverA(MovimientoCamara.Jugador.position, 0.05f));
            PanelDeVentas.SetActive(false);
            CanInteract = true;
            MovimientoDelJugador._speed = 6;
            for (int i = 0; i < ObjetoInteractuador.DatosVendedor.CantidadProductos; i++)
            {
                EscanosDeProductos[i].SetActive(false);
            }
        }
        if (Quecerrar == "PanelDeCaza")
        {
            StartCoroutine(MovimientoCamara.MoverA(MovimientoCamara.Jugador.position, 0.05f));
            PanelDeCaza.SetActive(false);
            CanInteract = true;
            MovimientoDelJugador._speed = 6;
            for (int i = 0; i < ObjetoInteractuador.DatosVendedor.CantidadProductos; i++)
            {
                EscanosDeCriminales[i].SetActive(false);
            }
        }

    }
    public void comprarProducto(int index)
    {
        if (ObjetoInteractuador.DatosVendedor.Productos[index].precio <= MovimientoDelJugador._bucks)
        {
            MovimientoDelJugador._bucks -= ObjetoInteractuador.DatosVendedor.Productos[index].precio;
        }
    }
    public void FuncionalidadAplicada()
    {
        StartCoroutine(MovimientoCamara.MoverA(UbicacionNPC.position, 1f));
        MovimientoDelJugador._speed = 0;
        CanInteract = false;
            }
    int RandomizadorNumero(int min, int max)
    {
        int numeroRandom = UnityEngine.Random.Range(min, max);
        return numeroRandom;
    }
    void Update()
    {
        if (ObjetoInteractuador != null)
        {
            if (Input.GetKeyDown(KeyCode.E) && ObjetoInteractuador.IsDialog == true && CanInteract == true && ObjetoInteractuador.AleatoriosDialogos == false)
            {
                FuncionalidadAplicada();
                PanelDeDialogo.SetActive(true);
                StartCoroutine(Escribir(ObjetoInteractuador.Dialogos[indexDialogo]));
                NombreNPCTXT.text = ObjetoInteractuador.NombreDelNpc;
                ImagenNPC.GetComponent<RawImage>().texture = ObjetoInteractuador.ImagenDelNpc.texture;
            }
            if (Input.GetKeyDown(KeyCode.E) && ObjetoInteractuador.IsDialog == true && CanInteract == true && ObjetoInteractuador.AleatoriosDialogos == true)
            {
                
                FuncionalidadAplicada();
                PanelDeDialogo.SetActive(true);
                StartCoroutine(Escribir(ObjetoInteractuador.Dialogos[RandomizadorNumero(0, ObjetoInteractuador.Dialogos.Length)]));
                NombreNPCTXT.text = ObjetoInteractuador.NombreDelNpc;
                ImagenNPC.GetComponent<RawImage>().texture = ObjetoInteractuador.ImagenDelNpc.texture;
            }
            if (Input.GetKeyDown(KeyCode.Q) && ObjetoInteractuador.IsInteractuable == true && ObjetoInteractuador.rol == rol.Vendedor&& CanInteract == true)
            {
                FuncionalidadAplicada();
                PanelDeVentas.SetActive(true);
                for (int i = 0; i < ObjetoInteractuador.DatosVendedor.CantidadProductos; i++)
                {
                    EscanosDeProductos[i].SetActive(true);
                    ImagenesDeProductos[i].GetComponent<Image>().sprite = ObjetoInteractuador.DatosVendedor.Productos[i].Imagen;
                    NombresDeProductos[i].text = ObjetoInteractuador.DatosVendedor.Productos[i].Nombre;
                    PreciosDeProductos[i].text = ObjetoInteractuador.DatosVendedor.Productos[i].precio.ToString();
                }
            }
            if (Input.GetKeyDown(KeyCode.Q) && ObjetoInteractuador.IsInteractuable == true && ObjetoInteractuador.rol == rol.CazaRecompensas && CanInteract == true)
            {
                FuncionalidadAplicada();
                PanelDeCaza.SetActive(true);
                for (int i =0; i < ObjetoInteractuador.DatosCazaRecompensas.cazados.Length; i++)
                {
                    EscanosDeCriminales[i].SetActive(true);
                    ImagenesCriminales[i].GetComponent<Image>().sprite = ObjetoInteractuador.DatosCazaRecompensas.cazados[i].Imagencita;
                    NombresCriminales[i].text = ObjetoInteractuador.DatosCazaRecompensas.cazados[i].Nombre;
                    DescripcionCriminales[i].text = ObjetoInteractuador.DatosCazaRecompensas.cazados[i].Descripcion;
                    
                }
            }
            else if(ObjetoInteractuador.rol == rol.Criminal && CanInteract == true && ObjetoInteractuador.DatosCriminal.visto == false)
            {
                FuncionalidadAplicada();
                ObjetoInteractuador.DatosCriminal.visto = true;
                PanelCriminal.SetActive(true);
                NombreCriminal.text = ObjetoInteractuador.DatosCriminal.cazado.Nombre;
                DescripcionCriminal.text = ObjetoInteractuador.DatosCriminal.cazado.Descripcion;
                RecompensaCriminal.text = ObjetoInteractuador.DatosCriminal.cazado.Recompensa.ToString() + "$";
                ImagenCriminal.GetComponent<Image>().sprite = ObjetoInteractuador.DatosCriminal.cazado.Imagencita;
            }
            
        } else
        {
            TextoInteractuableInter.SetActive(false);
            TextoDeDialogoInter.SetActive(false);
        }

        
        
    }
}
