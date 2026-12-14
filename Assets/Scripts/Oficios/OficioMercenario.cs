using UnityEngine;

[CreateAssetMenu(fileName = "OficioMercenario", menuName = "Scriptable Objects/OficioMercenario")]
public class OficioMercenario : Oficios
{
    public int CantidadDeEnemigosACazar;
    public bool AplicaDanoAInfligir;
    public float DanoAInflingir;
    public EnemieData EnemigoAMatar;
}
