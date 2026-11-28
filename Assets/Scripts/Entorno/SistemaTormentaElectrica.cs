using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Toolbars;
using Unity.Collections.Tests.CoreCLR.TestJobs;

public class SistemaTormentaElectrica : MonoBehaviour
{
    //objetivo alrededor del cual caeran los rayos
    public Transform objectivoCentral;
    public LayerMask capaObjetivosDanables;
    public LayerMask capaAtractoresRayos; //como los arboles o metales
    public LayerMask capaTechosRefugio; // Zona cubierta donde no caen rayos

    //area y seleccion de objetivo
    [Min(2f)] public float radioAparicion = 14f;
    [Min(0.5f)] public float distanciaMinimaAlJugador = 3f;
    [Min(1f)] public float distanciaMinimaEntreRayos = 3f;
    [Range(0f, 1f)] public float probabilidadAtraccion = 0.45f;
    [Min(1f)] public float radioBusquedaAtractores = 4f;  

    //escalan con la categoria los tiempos
    public float intervaloMinBase = 4f;
    public float intervaloMaxBase = 9f;
    public float TiempoAvisoBase = 1.4f;

    //estado actual, solo para lectura
    public bool tormentaActiva = false;
    public float tiempoParaSiguienteRayo;
    public int rayosCaidosEnEstaTormenta = 0;

    // evento base
    public event Action<Vector2, float>OnAvisoRayo;

    protected List<Vector2> historialImpactos = new List<Vector2>();
    protected const int MAX_HISTORIAL_IMPACTOS = 10;

    private void Start()
    {
        if (DirectorClima.Instancia != null)
        {
            DirectorClima.Instancia.OnCambioClima += EvaluarClima;
            EvaluarClima(DirectorClima.Instancia.climaActual);
        }
        else
        {
            Debug.LogWarning("[SistemaTormentaElectrica] No se encontro DirectorClima en la escena.");
        }
    }

    private void OnDestroy()
    {
        if (DirectorClima.Instancia != null)
        {
            DirectorClima.Instancia.OnCambioClima -= EvaluarClima;
        }
    }

    private void Update()
    {
        if (!tormentaActiva || objectivoCentral == null) return;
        if (DirectorClima.Instancia != null && DirectorClima.Instancia.climaPausado) return;

        tiempoParaSiguienteRayo -= Time.deltaTime;

        if (tiempoParaSiguienteRayo <= 0f)
        {
            if (IntentarCalcularPuntoDeImpacto(out Vector2 puntoObjetivo))
            {
                IniciarSecuenciaRayo(puntoObjetivo);
            }
            ProgramarSiguienteRayo();
        }
    }

    private void EvaluarClima(PerfilClima perfil)
    {
        if (perfil == null)
        {
            tormentaActiva = false;
            return;
        }

        bool debeActivarse = perfil.puedegenerarRayos;

        if (debeActivarse && !tormentaActiva)
        {
            tormentaActiva = true;
            rayosCaidosEnEstaTormenta = 0;
            historialImpactos.Clear();
            ProgramarSiguienteRayo();
            Debug.Log($"[TormentaElectrica] Iniciada ({perfil.categoria})."); 
        }

        else if(!debeActivarse && tormentaActiva)
        {
            tormentaActiva = false;
            Debug.Log($"[TormentaElectrica] Finalizada. Rayos registrados: {rayosCaidosEnEstaTormenta}");
        }
    }

    protected float ObtenerMultiplicadorCategoria()
    {
        if (DirectorClima.Instancia == null || DirectorClima.Instancia.climaActual == null)
            return 1f;
        int nivel = (int)DirectorClima.Instancia.climaActual.categoria;
        return 1f + Mathf.Max(0, nivel -1) * 0.3f;
    }

    protected void ProgramarSiguienteRayo()
    {
        float mult = ObtenerMultiplicadorCategoria();
        float min = Mathf.Max(0.6f, intervaloMinBase / mult);
        float max = Math.Max(min + 0.5f, intervaloMaxBase / mult);
        tiempoParaSiguienteRayo = UnityEngine.Random.Range(min, max);
    }

    protected bool IntentarCalcularPuntoDeImpacto(out Vector2 puntoElegido)
    {
        Vector2 centro = objectivoCentral.position;
        puntoElegido = centro;

        for (int intento = 0; intento < 15; intento++)
        {
            Vector2 Offset = UnityEngine.Random.insideUnitCircle * radioAparicion;
            if (Offset.magnitude < distanciaMinimaAlJugador) continue;

            Vector2 candidato = centro + Offset;

            // evta caer en zonas con techo o refugio
            if (capaTechosRefugio.value != 0 &&  Physics2D.OverlapPoint(candidato, capaTechosRefugio) != null)
                continue;
            
            //evitar repetir impacto muy cerca de uno reciente
            if (EstaMuyCercaDeImpactoReciente(candidato))
                continue;

            // ev. si un elemento q atrae rayos cercano desvia el rayo
            if (capaAtractoresRayos.value != 0 && UnityEngine.Random.value <= probabilidadAtraccion)
            {
                Collider2D atractor = Physics2D.OverlapCircle(candidato, radioBusquedaAtractores, capaAtractoresRayos);
                if (atractor != null)
                {
                    candidato = atractor.transform.position;
                }
            }

            puntoElegido = candidato;
            return true;

        }
        return false;
    }
    private bool EstaMuyCercaDeImpactoReciente(Vector2 candidato)
    {
        foreach (Vector2 pos in historialImpactos)
        {
            if (Vector2.Distance(candidato, pos) < distanciaMinimaEntreRayos)
                return true; 
        }
        return false;
    }

    protected void RegistrarImpactoHistorial(Vector2 posicion)
    {
        historialImpactos.Add(posicion);
        if (historialImpactos.Count > MAX_HISTORIAL_IMPACTOS)
        {
            historialImpactos.RemoveAt(0);
        }
    }
    
    protected virtual void IniciarSecuenciaRayo(Vector2 posicion)
    {
        rayosCaidosEnEstaTormenta++;
        RegistrarImpactoHistorial(posicion);
        OnAvisoRayo?.Invoke(posicion, TiempoAvisoBase);
        Debug.Log($"[TormentaElectrica] Punto de impacto calculado en {posicion}");
    }

    private void OnDrawGizmosSelected()
    {
        if (objectivoCentral == null) return;

        Gizmos.color = new Color(1f, 0.9f, 0.2f, 0.35f);
        Gizmos.DrawWireSphere(objectivoCentral.position, radioAparicion);

        Gizmos.color = new Color(0.2f, 0.8f, 1f, 0.4f);
        Gizmos.DrawWireSphere(objectivoCentral.position, radioAparicion);

        Gizmos.color = Color.red;
        foreach (Vector2 pos in historialImpactos)
        {
            Gizmos.DrawWireSphere(pos, 1.5f);
        }
    }
}



