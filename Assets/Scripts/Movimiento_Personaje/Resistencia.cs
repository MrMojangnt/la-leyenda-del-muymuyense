using UnityEngine;
using System.Collections.Generic;
using System;

public enum EstadoMovimiento
{
    Quieto,
    Caminando,
    Agachado,
    Corriendo,
    Saltando
}

public class Resistencia : MonoBehaviour
{
    class Modificador
    {
        public string id;
        public float gasto = 1f;
        public float regen = 1f;
        public float restante;
        public float permanente;
    }
    [Header("Capacidad")]
    [SerializeField, Min(1f)] float maxima = 100f;
    [SerializeField] bool empezarLleno = true;

    [Header("Gasto")]
    [SerializeField] float gastoCorrerPorSegundo = 18f;
    [SerializeField] float costoSalto = 12f;
    [SerializeField] float minimoParaEmpezarACorrer = 6f;

    [Header("Recuperacion")]
    [SerializeField] float regeneracionPorSegundo = 20f;
    [SerializeField] float retrasoRegeneracion = 1f;

    [SerializeField] float factorRegenQuieto = 1.4f;
    [SerializeField] float factorRegenCaminando = 1f;
    [SerializeField] float factorRegenAgachado = 1.8f;

    [Header("Agotamiento")]
    [SerializeField, Range(0.05f, 1f)] float umbralRecuperacion = 0.3f;
    [SerializeField, Range(0.2f, 1f)] float velocidadAgotado = 0.75f;
    [SerializeField, Range(0.2f, 1f)] float factorRegenAgotado = 0.8f;
    [SerializeField] float retrasoExtraAgotado = 1f;
    [SerializeField] bool bloquearSaltoAgotado = true;

    [Header("Sonido (opcional)")]
    [SerializeField] AudioClip sonidoAgotado;
    [SerializeField] AudioClip sonidoRecuperado;
    [SerializeField, Range (0f ,1f)] float volumenSonido = 0.6f;

    [Header("Estado (solo para mirar)")]
    [SerializeField] float actual;
    [SerializeField] bool agotado;
    [SerializeField] EstadoMovimiento estadoActual;
    [SerializeField] float multiplicadorGasto = 1f;
    [SerializeField] float multiplicadorRegen = 1f;
}