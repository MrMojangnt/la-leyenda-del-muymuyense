using UnityEngine;

public static class PreferenciasJugador 
{
    public static void GuardarEntero(string clave, int valor)
    {
        PlayerPrefs.SetInt(clave, valor);
    }

    public static int ObtenerEntero(string clave, int defecto)
    {
         return PlayerPrefs.GetInt(clave, defecto);
    }

    public static void GuardarDecimal(string clave, float valor)
    {
        PlayerPrefs.SetFloat(clave, valor);
    }

    public static float ObtenerDecimal(string clave, float defecto)
    {
        return PlayerPrefs.GetFloat(clave, defecto);
    }

    public static void GuardarBooleano(string clave, bool valor)
    {
         PlayerPrefs.SetInt(clave, valor ? 1 : 0) ;
    }

    public static bool ObtenerBooleano(string clave, bool defecto)
    {
        return PlayerPrefs.GetInt(clave, defecto ? 1 : 0) == 1;
    }

    public static void GuardarTexto(string clave, string valor)
    {
        PlayerPrefs.SetString(clave, valor);
    }

    public static string ObtenerTexto(string clave, string defecto)
    {
        return PlayerPrefs.GetString(clave, defecto);
    }

    public static bool ExistePreferencia(string clave)
    {
        return PlayerPrefs.HasKey(clave);
    }

    public static void EliminarPreferencia(string clave)
    {
        PlayerPrefs.DeleteKey(clave);
    }

    public static void GuardarCambios()
    {
        PlayerPrefs.Save();
    }
}

