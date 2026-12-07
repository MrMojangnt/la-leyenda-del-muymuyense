using UnityEngine;
using System.Collections.Generic;

public class ConfiguracionGrafica : MonoBehaviour
{
    private const string CLAVE_ANCHO = "ResolucionAncho";
    private const string CLAVE_ALTO = "ResolucionAlto";
    private const string CLAVE_PANTALLA = "PantallaCompleta";
    private const string CLAVE_CALIDAD = "CalidadGrafica";
    private const string CLAVE_FPS = "LimiteFPS";
    private const string CLAVE_VSYNC  = "VSync";

    private readonly List<Vector2Int> resoluciones =
    new List<Vector2Int>();

    private void Awake()
    {
        ObtenerResoluciones();
        CargarConfiguracion();
    }

    private void ObtenerResoluciones()
    {
        resoluciones.Clear();

        foreach (Resolution resolucion in Screen.resolutions)
        {
            Vector2Int dimensiones = new Vector2Int(
                resolucion.width,
                resolucion.height
            );

            if(!resoluciones.Contains(dimensiones))
            {
                resoluciones.Add(dimensiones);
            }
        }
    }

    public string[] ObtenerOpcionesResolucion()
    {
        string[] opciones = new string [resoluciones.Count];

        for(int i = 0;  i < resoluciones.Count; i++)
        {
            opciones[i] = resoluciones[i].x + " x " + resoluciones[i].y;
        }

        return opciones;
    }

    public void CambiarResolucion(int indice)
    {
        if(indice < 0 || indice >= resoluciones.Count)
        return;

        Vector2Int resolucion = resoluciones[indice];

        Screen.SetResolution(
            resolucion.x,
            resolucion.y,
            Screen.fullScreen
        );

        PreferenciasJugador.GuardarEntero(
            CLAVE_ANCHO, resolucion.x
        );

        PreferenciasJugador.GuardarEntero(
            CLAVE_ALTO, resolucion.y
        );
    }  

    public void CambiarPantallaCompleta(bool activo)
    {
        Screen.fullScreen = activo;

        PreferenciasJugador.GuardarBooleano(
            CLAVE_PANTALLA, activo
        );
    }

    public void CambiarCalidad(int indice)
    {
        if(indice < 0 || indice >= QualitySettings.names.Length)
        return; 

        QualitySettings.SetQualityLevel(indice, true);

        PreferenciasJugador.GuardarEntero(
            CLAVE_CALIDAD, indice
        );
    }

    public void CambiarFPS(int fps)
    {
        if(fps != 30 && fps != 60 && fps != 120 && fps != -1)
        return;
        
        Application.targetFrameRate = fps;

        PreferenciasJugador.GuardarEntero(
            CLAVE_FPS, fps
        );
    }

    public void CambiarVSync(bool activo)
    {
        QualitySettings.vSyncCount = activo ? 1 : 0;

        PreferenciasJugador.GuardarBooleano(
            CLAVE_VSYNC, activo
        );
    }

    public void CargarConfiguracion()
    {
        int ancho = PreferenciasJugador.ObtenerEntero(
            CLAVE_ANCHO, Screen.width
            );
        
        int alto = PreferenciasJugador.ObtenerEntero(
            CLAVE_ALTO, Screen.height
        );

        bool pantallaCompleta = PreferenciasJugador.ObtenerBooleano (
            CLAVE_PANTALLA, true

        );

        int calidad = PreferenciasJugador.ObtenerEntero(
            CLAVE_CALIDAD, QualitySettings.GetQualityLevel()
        );

        int fps = PreferenciasJugador.ObtenerEntero(
            CLAVE_FPS, 60
        );

        bool vsync = PreferenciasJugador.ObtenerBooleano(
            CLAVE_VSYNC, false
        );

        Screen.SetResolution(ancho, alto, pantallaCompleta);

        CambiarCalidad(Mathf.Clamp(calidad,
        0, QualitySettings.names.Length - 1)
        );
        
        CambiarFPS(fps);
        CambiarVSync(vsync);  
    }

    public void RestaurarConfiguracion()
    {
        Resolution actual = Screen.currentResolution;

        Screen.SetResolution(
            actual.width,
            actual.height,
            true
        );

        PreferenciasJugador.GuardarEntero(
            CLAVE_ANCHO, actual.width
        );

        PreferenciasJugador.GuardarEntero(
            CLAVE_ALTO, actual.height
        );

        CambiarPantallaCompleta(true);
        CambiarCalidad(0);
        CambiarFPS(60);
        CambiarVSync(false);

        GuardarConfiguracion();
    }

    public void GuardarConfiguracion()
    {
        PreferenciasJugador.GuardarCambios();
    }
}
