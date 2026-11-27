using UnityEngine;

public class attack : MonoBehaviour
{
    private Characters _attacker;
    private bool isPlayer;
    [SerializeField] private GameObject playerObject;
    private Characters playerChar;
    private WeaponController weaponInUse;
    
    void Awake(){

        if(_attacker == null)
        {
            _attacker = GetComponent<Characters>();
        }
        if(_attacker != null)
        {
            isPlayer = _attacker.CompareTag("Player");
        }

        if(playerObject == null) playerObject = GameObject.FindGameObjectWithTag("Player");
        playerChar = playerObject.GetComponent<mainCharacter>();

        
        
        if(playerChar== null) return;

        if(playerChar.weaponC == null) return;

        weaponInUse = playerChar.weaponC;
    }
    
    //solo cuando el enemigo toca al jugador
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent(out Characters Focus) && isPlayer==false
        && Focus.CompareTag("Player"))
        {
            Focus.RecibirDano("Player", damageType.Enemy, attacker: _attacker);
        }
    }

    //para cuando ataca el jugador
    void OnMouseDown()
    {
        if(weaponInUse == null)
        {
            weaponInUse = GetComponentInChildren<WeaponController>();
        }
        var tipoAlcance = weaponInUse.tipoAlcance;
        if(weaponInUse == null)
        {
            tipoAlcance = _tipoAlcance.puno;
        }
        
        switch (tipoAlcance)
        {
            case _tipoAlcance.puno:
            case _tipoAlcance.CuerpoACuerpo:
                AtacarCuerpoACuerpo(playerChar);
                break;
            case _tipoAlcance.ADistancia:
                AtacarADistancia(playerChar);
                break;
        }
    }

    void AtacarCuerpoACuerpo(Characters playerChar)
    {
      if(isPlayer) return;

      Characters target = GetComponent<Characters>();
      if(target==null) return;


      if(playerObject!= null && playerObject.TryGetComponent(out mainCharacter player)
      && CanAttack(playerChar))
        {
            if (player.ConsultarCooldown())
            {
                target.RecibirDano("Enemy", damageType.PlayertoEnemy, attacker: player);
            }
    
        }
    }

    void AtacarADistancia(Characters playerChar)
    {
        if(isPlayer) return;

        
    }

    //valor booleano para ver si realmente puede a  tacar o no
    bool CanAttack(Characters playerChar)
    {
       if(playerObject==null) return false;

       if(playerChar==null)return false;

       Vector3 playerPos = playerObject.transform.position;
       Vector3 enemyPos = transform.position;

       float _distancia = Vector3.Distance(playerPos, enemyPos);

       if(weaponInUse == null)
        {
            float alcance = 2f;
            return _distancia <= alcance;
        }
        else
        {
            return _distancia <= weaponInUse.alcanceActual;
        }
               
    }
    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, 2);
    }

}