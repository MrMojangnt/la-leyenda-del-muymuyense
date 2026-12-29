using UnityEngine;

public enum NivelViento
{
    Calma,
    Brisa,
    RafagaFuerte,
    Tormenta
}

public class Medioambiente : MonoBehaviour
{
    public Rigidbody2D jugadorRb;
    //Estado actual del viento

    //control de pausa
    public bool juegoPausado = false;


    //estado actual de viento
    public NivelViento NivelActual = NivelViento.Calma;
    public Vector2 direccionViento = new Vector2(-1f, 0f);
    public float fuerzaActual = 0f;
    private float fuerzaObjetivo = 0f;


    //fuerza por categoria (nivelviento)
    public float fuerzaMinBrisa = 20f;
    public float fuerzaMaxBrisa = 45f;

    public float fuerzaMinRafaga = 55f;
    public float fuerzaMaxrafaga= 95f;

    public float fuerzaMinTormenta = 110f;
    public float fuerzaMaxTormenta = 160f;

    //evaluador de que tan rapido sube o baja fuerza al cambiar estado
    public float suavizado = 3f;

    //controlador de nivel de terreno o regulador sobretodo para montan~as
    public float nivelAltura = 0f;

    public float factorRefugio = 1f;

    //el porcentaje d eviento extra cada q se aumenta nivel de altura
    public float multiplicadorPorAltura = 0.25f;

    //Tiempos de duracion, aleatorios y en segundos

    public float tiempoMinespera = 2f;
    public float tiempoMaxEspera = 6f;
    public float duracionMinRafaga = 2f;
    public float duracionMaxRafaga = 4.5f;

    //mini vibracion en camara para mayor efecto cuando el viento es fuerte
    public Transform camaraTransform;

    //fuerza min para q cam vibre
    public float umbralVibracion = 90f;

    //que tanto mueve la camara
    public float intensidadVibracion = 0.04f;

    private float temporizador;
    private Vector3 ultimoOffsetCamara = Vector3.zero;

    //seccion para una potencial brujula de direccion de viento en un futuro

    public Vector2 DireccionNormalizada => direccionViento.sqrMagnitude > 0.001f ? direccionViento.normalized : Vector2.left;
    public float FuerzaConAltura => fuerzaActual * (1f + Mathf.Max(0f, nivelAltura) * multiplicadorPorAltura) * factorRefugio;
    //---------------

    //Sincronizacion con DirectorClima
    public bool controlarPorDirectorClima = true;

    private void EvaluarClima(PerfilClima perfil)
    {
        if (!controlarPorDirectorClima) return;
        if (perfil == null)
        {
            NivelActual = NivelViento.Calma;
            fuerzaObjetivo = 0f;
            return;
        }

        string nombre = perfil.name.ToLowerInvariant();
        bool esViento = nombre.Contains("viento") || nombre.Contains("ventoso") || nombre.Contains("huracan") || nombre.Contains("tormenta");

        if (esViento)
        {
            if (NivelActual == NivelViento.Calma)
                ElegirNuevoNiveldeViento();
        }
        else
        {
            NivelActual = NivelViento.Calma;
            fuerzaObjetivo = 0f;
        }
}



    void Start()
    {
        NivelActual = NivelViento.Calma;
        fuerzaActual = 0f;
        fuerzaObjetivo = 0f;
        temporizador = Random.Range(tiempoMinespera, tiempoMaxEspera);

        if (DirectorClima.Instancia != null)
        {
            DirectorClima.Instancia.OnCambioClima += EvaluarClima;
            EvaluarClima(DirectorClima.Instancia.climaActual);
        }

    }

    // Update is called once per frame
    void Update()
    {

        bool pausado = juegoPausado || (DirectorClima.Instancia != null && DirectorClima.Instancia.climaPausado);
        if (pausado) return;
        if (DirectorClima.Instancia != null && DirectorClima.Instancia.fuerzaVientoactual > 0.1f)
        {
            if (DirectorClima.Instancia.direccionViento.sqrMagnitude > 0.001f)
            direccionViento = DirectorClima.Instancia.direccionViento.normalized;
        }


        //si el juego esta pausado no avanzamos los temporizadores del viento
        if (juegoPausado) return;

        temporizador -= Time.deltaTime;

        if (temporizador <= 0f)
        {
            if (NivelActual == NivelViento.Calma)
            {
            ElegirNuevoNiveldeViento();
            temporizador = Random.Range(duracionMinRafaga, duracionMaxRafaga);
            }
        
            else
            {
                NivelActual = NivelViento.Calma;
                fuerzaObjetivo = 0f;
                temporizador = Random.Range(tiempoMinespera, tiempoMaxEspera);
            }
        }

        //transi. suave entre los estados del vientp
        fuerzaActual = Mathf.Lerp(fuerzaActual, fuerzaObjetivo, Time.deltaTime * suavizado);

    }

    private void OnDestroy()
    {
        if (DirectorClima.Instancia != null)
            DirectorClima.Instancia.OnCambioClima -= EvaluarClima;
    }


    void FixedUpdate()
    {
        //si el juego esta en pausa el viento no aplica ninguna fuerza
        if (juegoPausado || jugadorRb == null || FuerzaConAltura <= 0.1f) return;

        jugadorRb.AddForce(DireccionNormalizada * FuerzaConAltura, ForceMode2D.Force);
   
    }

    void LateUpdate()
    {
        if (camaraTransform == null) return;

        //corrige la vibracion o quita del frame anterior para no desviar la camara
        camaraTransform.position -= ultimoOffsetCamara;
        ultimoOffsetCamara = Vector3.zero;

        if (juegoPausado) return;

        float fuerzaTotal = FuerzaConAltura;

        if (fuerzaTotal >= umbralVibracion)
        {
            //escala de la vibracion de la cam seg q tanto supere el umbral
            float factor = Mathf.Clamp01((fuerzaTotal - umbralVibracion) / 60f);
            Vector2 sacudida = Random.insideUnitCircle * (intensidadVibracion * Mathf.Max(0.35f, factor));
            ultimoOffsetCamara = new Vector3(sacudida.x, sacudida.y, 0f);
            camaraTransform.position += ultimoOffsetCamara;
        }
    }

    private void ElegirNuevoNiveldeViento()
    {
        //en zonas mas altas hay mas posibilidades de rafagas fuertes o tormentas
        float dado = Random.value + (nivelAltura * 0.12f);

        if (dado < 0.50f)
        {
            NivelActual = NivelViento.Brisa;
            fuerzaObjetivo = Random.Range(fuerzaMinBrisa, fuerzaMaxBrisa);
        }

        else if (dado < 0.85f)
        {
            NivelActual = NivelViento.RafagaFuerte;
            fuerzaObjetivo = Random.Range(fuerzaMinRafaga, fuerzaMaxrafaga);
        }

        else
        {
            NivelActual = NivelViento.Tormenta;
            fuerzaObjetivo = Random.Range(fuerzaMinTormenta, fuerzaMaxTormenta);
        }
    }
    
    //para llamar desde zonas de montanas o colinas
    public void EstablecerAltura(float nuevaAltura)
    {
        nivelAltura = Mathf.Max(0f, nuevaAltura);
    }

    public void EstablecerRefugio(float factor)
    {
        factorRefugio = Mathf.Clamp01(factor);
    }

    public void EstablecerPausa(bool pausado)
    {
        juegoPausado = pausado;
    }

}