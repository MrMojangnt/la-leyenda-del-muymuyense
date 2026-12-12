using System.Collections.Generic;

[System.Serializable]
public class RecetaPocion
{
    public string nombrePocion;
    public PocionData.TipoEfecto tipoPocion;
    public PocionData pocionResultante;
    public List<MaterialItem> MaterialesRequeridos = new List<MaterialItem>();
}


