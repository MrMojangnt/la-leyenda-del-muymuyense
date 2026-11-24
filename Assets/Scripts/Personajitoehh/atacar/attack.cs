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

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent<Characters>(out Characters Focus))
        {
            Focus.RecibirDano(_player);
        }
    }

    


}