using UnityEngine;

[CreateAssetMenu(fileName = "Oficios", menuName = "Scriptable Objects/Oficios")]
public class Oficios : ScriptableObject
{
    public string NombreOficio;
    public int Paga;
    public float tiempoParaCompletarlo;
}
