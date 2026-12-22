using System;
using System.Collections.Generic;

[Serializable]
public class IngredienteReceta
{
    public ItemData item;
    public int cantidad = 1;
}

[Serializable]
public class RecetaPocion
{
    public string nombrePocion;
    public PocionData.TipoEfecto tipoPocion;
    public PocionData pocionResultante;
    public ItemData pocionResultanteItem;
    public List<IngredienteReceta> MaterialesRequeridos = new List<IngredienteReceta>();
}