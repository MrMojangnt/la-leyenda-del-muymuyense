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

    public GameObject personajeVisual;

    public override void Morir(string Tag)
    {
        GameObject personajeMuerto;
        if (_currentHP == 0)
        {
            _speed = 0;
            _strenght = 0;
            _bucks = 0;
            
            personajeMuerto = GameObject.FindGameObjectWithTag(Tag);

            if(personajeMuerto == null) return;

            personajeVisual.SetActive(false);

        }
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