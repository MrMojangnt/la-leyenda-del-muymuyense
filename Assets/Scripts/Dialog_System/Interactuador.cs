using UnityEngine;
using TMPro;
using Microsoft.Unity.VisualStudio.Editor;
using System;
public enum rol
{
    Vendedor,
    CazaRecompensas,
    Criminal,
    noPlayableCharacter,
    DatosContratista,
}
[System.Serializable]
public class DatosVendedor
{
    [Header("Datos del vendedor")]
    [Tooltip("Cantidad de productos a vender")]
    public int CantidadProductos;
    [Tooltip("Productos a vender")]
    public ItemsToSell[] Productos;

}
[System.Serializable]
public class DatosContratista
{
    [Header("Oficio que provee")]
    public Oficios oficio;

}
[System.Serializable]
public class DatosCazaRecompensas
{
    [Header("Datos del caza recompensas")]
    [Tooltip("Personas a cazar")]
    public Cazado[] cazados;
    

}
[System.Serializable]
public class NoPlayableCharacter
{
    [Header("Solo existes")]
    public IAGustos Gustos;
}
[System.Serializable]
public class Criminal
{
    [Header("Datos del criminal")]
    public Cazado cazado;
    public bool visto=false;
}
public class Interactuador : MonoBehaviour
{
    [Header("Sistema de dialogo")]
    public bool IsDialog;
    public bool IsInteractuable;
    public bool AleatoriosDialogos;
    public string[] Dialogos;
    public Sprite ImagenDelNpc;
    public string NombreDelNpc;
    public rol rol;
    //Rol vendedor
    [MostrarSi("rol", rol.Vendedor)]
    public DatosVendedor DatosVendedor ;
    [MostrarSi("rol", rol.CazaRecompensas)]
    public DatosCazaRecompensas DatosCazaRecompensas;
    [MostrarSi("rol", rol.Criminal)]
    public Criminal DatosCriminal;
    [MostrarSi("rol", rol.noPlayableCharacter)]
    public NoPlayableCharacter DatosNoPlayableCharacter;
    [MostrarSi("rol", rol.DatosContratista)]
    public DatosContratista DatosDelContratista;

    /* Revisar luego
    [Header("Decisiones")]
    public bool HaveDecisions;
    [Tooltip("En que posiciones del dialogo existen decisiones, si no hay decisiones dejar en 0")]
    public int[] DecisionIndex; //En base
    [Tooltip("Cuantas decisiones existen en cada posicion del dialogo, si no hay decisiones dejar en 0")]
    public int[] CantidadDesiciones; //En base
    [Tooltip("Que decisiones existen en cada posicion del dialogo, si no hay decisiones dejar en 0")]*/
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Transform NPC = transform.parent;
        if (Dialogos.Length == 0)
        {
            Debug.LogWarning("No se han asignado diálogos en el objeto " + NPC.name);
            IsDialog = false;
        }
        NombreDelNpc = NPC.name;
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    

}
