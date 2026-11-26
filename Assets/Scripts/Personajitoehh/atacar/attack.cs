using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.TextCore.Text;

public class attack : MonoBehaviour
{
    private Characters _attacker;
    private bool isPlayer;
    
    void Awake(){
        if(_attacker == null)
        {
            _attacker = GetComponent<Characters>();
        }
        if(_attacker != null)
        {
            isPlayer = _attacker.CompareTag("Player");
        }
    }
    
    //solo cuando el enemigo toca al jugador
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent<Characters>(out Characters Focus) && isPlayer==false
        && Focus.CompareTag("Player"))
        {
            Focus.RecibirDano(_attacker, "Player");
        }
    }

    //para arma cuerpo a cuerpo
    void OnMouseDown()
    {
        Characters target = GetComponent<Characters>();
        if(target == null) return;

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if(playerObject != null && 
        playerObject.TryGetComponent<mainCharacter>(out mainCharacter player)
        && CanAttack(playerObject))
        {
            target.RecibirDano(player, "Enemy");
        }


        Debug.Log("chico has hecho daño, no lo hagas");
    }

    //valor booleano para ver si realmente puede atacar o no
    bool CanAttack(GameObject playerObject)
    {
        if(playerObject == null) return false;
        GameObject enemyObject = GameObject.FindGameObjectWithTag("Enemy");

        if(enemyObject == null) return false;

        Vector3 playerPos = playerObject.transform.position;
        Vector3 enemyPos = enemyObject.transform.position;

        Characters playerChar = GetComponent<Characters>();

        float _distancia = Vector3.Distance(playerPos, enemyPos);

        if(playerChar.weapon == null)
        {
            int alcance = 5;
            if(_distancia <= alcance) return true; else{return false;}

        }
        else
        {
            if(_distancia <= playerChar.weapon._alcance)
            {
                return true;
            }return false;
        }

        
    }

}