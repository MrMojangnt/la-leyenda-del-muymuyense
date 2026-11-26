using UnityEngine;
using System;

public class DataTypes
{
    //razas
    public enum race
    {
        humano,
        orco,
        elfo,
        hada,
        demonio,
        fantasma,
    };

    //estados
    public enum healthState
    {
        normal,
        poisoned,
        boosted,
        flow,
    }

    //tipos de daño
    public enum damageType
    {
        PlayertoEnemy,
        Enemy,
        Lava,

    }
}
