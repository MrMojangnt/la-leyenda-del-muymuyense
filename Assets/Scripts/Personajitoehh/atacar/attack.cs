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
        if (collision.gameObject.TryGetComponent(out Characters Focus) && isPlayer==false
        && Focus.CompareTag("Player"))
        {
            Focus.RecibirDano("Player", DataTypes.damageType.Enemy, attacker: _attacker);
        }
    }

    //para arma cuerpo a cuerpo
    void OnMouseDown()
    {
      if(isPlayer) return;

      Characters target = GetComponent<Characters>();
      if(target==null) return;

      GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

      if(playerObject!= null && playerObject.TryGetComponent(out mainCharacter player)
      && CanAttack(playerObject))
        {
            if (player.ConsultarCooldown())
            {
                target.RecibirDano("Enemy",DataTypes.damageType.PlayertoEnemy, attacker: player);
            }
    
        }
    }

    //valor booleano para ver si realmente puede a  tacar o no
    bool CanAttack(GameObject playerObject)
    {
       if(playerObject==null) return false;

       Characters playerChar = playerObject.GetComponent<Characters>();
       if(playerChar==null)return false;

       Vector3 playerPos = playerObject.transform.position;
       Vector3 enemyPos = transform.position;

       float _distancia = Vector3.Distance(playerPos, enemyPos);

       if(playerChar.weapon == null)
        {
            float alcance = 2f;
            return _distancia <= alcance;
        }
        else
        {
            return _distancia <= playerChar.weapon._alcance;
        }
               
    }
    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, 2);
    }

}