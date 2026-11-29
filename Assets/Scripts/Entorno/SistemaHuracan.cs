using System;
using NUnit.Framework;
using UnityEngine;

public enum FaseHuracan
{
    Inactivo,
    Acercamiento,
    ParedDelOjo,
    OjoDelHuracan,
    Alejamiento
}
public class SistemaHuracan : MonoBehaviour
{

    //ref principales
    //centro de ref para el area de efecto ya sse ajugador o camera
    public Transform objetivoCentral;
    public LayerMask capaEntidadesAfectadas;
    public LayerMask capaTechosRefuio; //para las zonas cubiertas q bloquean el viento

    //aera y dinamica del viento
    [Min(5f)] public float radioEfectivo = 18f;
    [Range(0f, 90f)] public float anguloOscilacionViento = 25f;
    [Min(0.1f)] public float velocidadCambioDireccion = 0.4f;

    //proporciones de fases 
    [Range(0.1f, 0.4f)] public float finAcercamiento = 0.25f;
    [Range(0.3f, 0.6f)] public float inicioOjo = 0.45f;
    [Range(0.5f, 0.8f)] public float FinOjo = 0.60f;

    // estado actual solamente para lectura
    public bool huracanActivo = false;
    public FaseHuracan faseActual = FaseHuracan.Inactivo;
    [Range(0f,1f)] public float progresoHuracan = 0f;
    public float multiplicdorIntensidadFase = 0f;
    public Vector2 direccionVientoActual = Vector2.right;

    // eventos para el ui, audio y cam
    public event Action<FaseHuracan> OncCambioFaseHuracan;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
