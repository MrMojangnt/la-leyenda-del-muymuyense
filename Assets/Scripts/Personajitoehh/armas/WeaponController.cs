using UnityEngine;
using System;

public class WeaponController: MonoBehaviour
{
    [Header("Character")]
    [SerializeField] protected Characters _player;
    

    public WeaponData weapon;
    private SpriteRenderer weaponRenderer;
    private string nombreActual;
    public int damageActual;
    public int durabilidadActual;
    public int alcanceActual;
    public _tipoAlcance tipoAlcance;
    [Range(0,10)]
    public int pesoActual;
    

    //propiedades
    public Vector2 pointerPosition  {get; set;}

   


    void Start()
    {
        SetearArma();
        AplicarPeso();
    }

    void Update()
    {
        Vector2 direction = (pointerPosition-(Vector2)transform.position).normalized;
        transform.right = direction;

        Vector2 scale = transform.localScale;
        if(direction.x < 0)
        {
            scale.y = -1;
        }
        else if(direction.x > 0)
        {
            scale.y = 1;
        }
        transform.localScale = scale;
        
    }

    void AplicarPeso()
    {
        if(_player == null) return;
        _player._speed -= pesoActual;

    }

    void SetearArma()
    {
        
        if (weapon != null)
        {
            nombreActual = weapon.nombre;
            damageActual = weapon.damage;
            durabilidadActual = weapon.durabilidad;
            alcanceActual = weapon.alcance;
            tipoAlcance = weapon.tipoAlcance;
            pesoActual = weapon.peso;
            
            weaponRenderer = GetComponentInChildren<SpriteRenderer>();
            weaponRenderer.sprite = weapon.weaponImage;

        }
        else
        {
            nombreActual = "super_punch";
            damageActual = _player.Strenght;
            durabilidadActual = int.MaxValue;
            pesoActual = 0;
            alcanceActual = 5;
            tipoAlcance = _tipoAlcance.puno;
        }
    }



}