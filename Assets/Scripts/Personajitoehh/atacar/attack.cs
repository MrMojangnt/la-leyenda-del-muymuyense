using TMPro;
using UnityEngine;

public class attack : MonoBehaviour
{
    [Header("Character")]
    [SerializeField] protected Characters _player;
    
    void Awake(){
        if(_player == null)
        {
            _player = GetComponent<Characters>();
        }
    }

}