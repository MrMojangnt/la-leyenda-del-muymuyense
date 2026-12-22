using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class PlayerSaveable : SaveableBehaviour
{
    [System.Serializable]
    class Data
    {
        public int health, maxHealth, coins, equippedWeapon;
        public List<string> weapons = new List<string>();
        public List<string> items = new List<string>();
    }
    [Header("Datos del jugador (conectalos con tus scripts)")]
    public int health = 100;
    public int maxHealth = 100;
    public int coins;
    [Tooltip("Guarda IDs o nombres de las armas, no los objetos en si")]
    public List<string> weapons = new List<string>();
    public int equippedWeapon;
    public List<string> items = new List<string>();

    public override string Capture()
    {
        var d = new Data
        {
            health = health,
            maxHealth = maxHealth,
            coins = coins,
            equippedWeapon = equippedWeapon,
            weapons = new List<string>(weapons),
            items = new List<string>(items)
        };
        return JsonUtility.ToJson(d);
    }
    public override void Restore(string json)
    {
        var d = JsonUtility.FromJson<Data>(json);
        if  (d == null) return;

        health = d.health;
        maxHealth = d.maxHealth;
        coins = d.coins;
        equippedWeapon = d.equippedWeapon;
        weapons = d.weapons ?? new List<string>();
        items = d.items ?? new List<string>();
        
    }
}