using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class attack : MonoBehaviour
{
    [Header("Character")]
    [SerializeField] protected Characters _player;
    private int _damage;
    
    void Awake(){
        if(_player == null)
        {
            _player = GetComponent<Characters>();
        }
    }

    void onCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent<Characters>(out Characters Focus))
        {
            if (Focus == _player) return; //evita que el pendejo del jugador se golpee solo

            Focus.RecibirDano(_player);
        }
    }

    


}