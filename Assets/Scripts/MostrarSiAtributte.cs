using UnityEngine;

public class MostrarSiAttribute : PropertyAttribute
{
    public string campo;
    public object[] valores;

    // campo = nombre de la variable a revisar, valores = valores que la hacen visible
    public MostrarSiAttribute(string campo, params object[] valores)
    {
        this.campo = campo;
        this.valores = valores;
    }
}