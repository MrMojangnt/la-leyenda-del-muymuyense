using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "LibroRecetas", menuName = "Crafteable/LibroRecetas")]

public class LibroRecetas : ScriptableObject
{
    public List<RecetaPocion> recetas = new List<RecetaPocion>();
}