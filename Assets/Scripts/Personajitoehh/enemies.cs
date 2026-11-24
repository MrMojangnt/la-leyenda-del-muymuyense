using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class Enemies : Characters
{
    [Header("LifeBar")]
    public TextMeshProUGUI  textoHealth;

    protected int xp_ortoged; //la xp que deja al jugador

    private Vector2 UbicacionOrco;

    

    void Start()
    {
        UpdateText();
    }
    
    void UpdateText()
    {
        textoHealth.text = $"{_currentHP} / {_maxHP}";
    }
    void RecibirDano(Characters mainCharacter)
    {
        float dano_float = mainCharacter.Strenght - (_defense * 0.5f);
        int damage = Convert.ToInt32(dano_float);

        if (damage < 0) damage = 5;
        
        if(damage <= _currentHP)
        {
            _currentHP =- damage;
            UpdateText();
        } 
        else
        {
            _currentHP = 0;   
            
        }
    }
}