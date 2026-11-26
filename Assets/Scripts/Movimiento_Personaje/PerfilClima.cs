using Unity.Mathematics;
using UnityEngine;

public enum TipoClima
{
    Despejado,
    LluviaLigera, 
    TormentaElectrica,
    Huracan,
    Terremoto
}

public enum CategoriaDesastre
{
    Ninguna = 0,
    Categoria1= 1,
    Categoria2 = 2,
    Categoria3 = 3,
    Categoria4 = 4,
    Categoria5 = 5
}

[CreateAssetMenu(fileName = "NuevoPerfilCLima", menuName = "Medioambiente/Perfil de Clima")]
public class PerfilClima : ScriptableObject
{
    //identidad
    public string nombreClima = "Despejado";
    public TipoClima tipo = TipoClima.Despejado;
    public CategoriaDesastre categoria = CategoriaDesastre.Ninguna;


    // duracion en segundos
    [Min(5f)] public float duracionMinima = 30f;
    [Min(5f)] public float duracionMaxima = 60f;

    // fisicas y los riesgos

    [Range(0f, 100f)] public float fuerzaViento = 0f;
    [Range(0f, 1f)] public float intensidadLluvia = 0f;
    public bool puedegenerarRayos = false;
    public bool puedeDerribarArboles = false;
    public bool generaTemblor = false;

    //probabilidad de la aparicion
    [Range(0f, 100f)] public float pesoProbabilidad = 50f;

    // Validacion automatica en el inspector para evitar errores en la configuracion
    private void OnValidate()
    {
        if (duracionMaxima < duracionMinima)
        {
            duracionMaxima = duracionMinima;
        }

        if (tipo == TipoClima.Despejado)
        {
            categoria = CategoriaDesastre.Ninguna;
            puedegenerarRayos = false;
            puedeDerribarArboles = false;
            generaTemblor = false;
        }
    }



    
}
