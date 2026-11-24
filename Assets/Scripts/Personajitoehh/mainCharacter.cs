using System;
using UnityEngine;

public class mainCharacter : Characters
{
    //jugador
    protected float _bucks; 
    protected int _loyalty; //opinion que tiene el pueblo de nosotros en base a nuestras acciones
    private int luck; //para ver que tan probable es que le ocurran ciertos eventos aleatorios
    private int _wisdom; //estadistica de que tan sabio es el jugador, ayuda a que tan facil aprende habilidades
    private int _perception; //detecta rastros ocultos, trampas, si un npc es realmente un monstruo


    void Start()
    {
        UpdateText();
    }

    void Update()
    {
        UpdateText();
    }

    public bool SpendMoney(float price) //Gastar Dinero
    {
        //codigo de cuando tradea
        if(price > _bucks) return false;
        else
        {
            _bucks -= price;
            return true;
        }
        
    }
}