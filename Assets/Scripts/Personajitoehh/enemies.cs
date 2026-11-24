using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class Enemies : Characters
{
    protected int xp_ortoged; //la xp que deja al jugador

    private Vector2 UbicacionOrco;

    void Start()
    {
        UpdateText();
    }

    void Update()
    {
        UpdateText();
    }
    
}