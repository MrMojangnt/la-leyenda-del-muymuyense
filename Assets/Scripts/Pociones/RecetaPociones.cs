using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class RecetaPocion
{
    public string nombrePocion;
    public PocionData pocionResultante;
    public List<MaterialItem> MaterialesRequeridos = new List<MaterialItem>();
}


