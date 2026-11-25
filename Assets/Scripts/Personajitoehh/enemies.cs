using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class Enemies : Characters
{
    protected int xp_ortoged; //la xp que deja al jugador

    private Vector2 UbicacionOrco;

    public override void Morir(string Tag)
    {
        GameObject personajeMuerto;
        
        personajeMuerto = GameObject.FindGameObjectWithTag(Tag);

        if (personajeMuerto == null) return;

        Destroy(personajeMuerto);
    }

    

    
}