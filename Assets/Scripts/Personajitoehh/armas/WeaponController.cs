using UnityEngine;
using System;

public class WeaponController: MonoBehaviour
{
    [Header("Character")]
    [SerializeField] protected Characters _player;
    public string _nombre;
    public int _damage;
    public int _durabilidad;
    public int _alcance;
    protected _material _Material;
    protected _tipoAlcance _TipoAlcance; 
    [Range(0,100)]
    public int _peso;

    protected enum _material
    {
        piel,
        madera,
        hierro,
        piedra,
        oro,
        cobre    
    }


    protected enum _tipoAlcance
    {
        puno,
        armaADistancia,
        armaCuerpoACuerpo,
    }

    void Start()
    {
        AplicarPeso();
    }

    void AplicarPeso()
    {
        if (_TipoAlcance == _tipoAlcance.puno) _peso = 0;

        _player._speed =_player._speed - _peso;
    }

    void Setearpunio()
    {
        if (this._TipoAlcance == _tipoAlcance.puno)
        {
            _nombre = "super_punch";
            _damage = _player.Strenght;
            _durabilidad = int.MaxValue;
            _peso = 0;
            _alcance = 5;
            _Material = _material.piel;
        }
    }



}