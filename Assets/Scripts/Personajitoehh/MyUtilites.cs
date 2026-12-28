using UnityEngine;

public static class MyUtilities
{
    public static Vector3 RandomVectorInRange(Vector3 minPosition, Vector3 maxPosition)
    {
        var minX = minPosition.x;
        var minY = minPosition.y;
        var minZ = 0f;

        var maxX = maxPosition.x;
        var maxY = maxPosition.y;
        var maxZ = 0f;

        var randomPosition = new Vector3(Random.Range(minX, maxX), Random.Range(minY, maxY), Random.Range(minZ, maxZ));

        return randomPosition;
    }

    public static Vector3 RandomRangeInCircle2D(Vector2 center, float radioMin, float radioMax)
    {
        float newRadio = 0;
        int intentos = 0;
        if (radioMin > radioMax) return center;

        if (radioMin <= 1 && radioMax <= 3)
        {
            radioMin = 3;
            radioMax = 6;
        }
        else if (radioMin <= 0 && radioMax > 3) radioMin = 3;
        else if (radioMax <= 2 && radioMin >= 2) radioMax = 6;

        newRadio = Mathf.Max(radioMin, radioMax);


        Vector3 randomPosition;
        Vector2 valor;

        bool EstaFueradelRango = false;
        do
        {
            valor = Random.insideUnitCircle * newRadio;
            randomPosition = new Vector3(center.x + valor.x, center.y + valor.y, 0f);
            EstaFueradelRango = VerificarCircleRange(center, randomPosition, radioMin);
            intentos++;
        } while (!EstaFueradelRango && intentos < 20);




        return randomPosition;
    }

    public static bool VerificarCircleRange(Vector2 posA, Vector3 posB, float radioMin)
    {

        if (posB.x == posA.x && posB.y == posA.y)
        {
            return false;
        }


        var Distancia = Vector2.Distance(posA, posB);
        bool distanciaValida;

        if (Distancia < radioMin)
        {
            distanciaValida = false;
        }
        else
        {
            distanciaValida = true;
        }

        //para verificar que el enemigo no spawnee en una piedra por ejemplo, sino solo en tierra o piso
        bool posicionValida;
        Collider2D colliderEnemy = Physics2D.OverlapCircle(posB, 0.6f);

        if (colliderEnemy == null)
        {
            posicionValida = true;
        }
        else
        {
            posicionValida = false;
        }


        if (distanciaValida == true && posicionValida == true)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public static bool VerificarDistancia(GameObject jugador, GameObject target, float distanciaValida)
    {
        Vector3 posJugador = jugador.transform.position;
        Vector3 posTarget = target.transform.position;

        float Distancia = Vector3.Distance(posJugador, posTarget);

        if (Distancia <= distanciaValida)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public static float CalcularDistancia(GameObject jugador, GameObject target)
    {
        Vector3 posJugador = jugador.transform.position;
        Vector3 posTarget = target.transform.position;

        return Vector3.Distance(posJugador, posTarget);
    }

    public static Transform BuscarHijoPorTag(Transform parent, string tag)
    {
        if (parent == null)
        {
            return null;
        }

        for (int i = 0; i < parent.childCount; i++)
        {
            Transform hijo = parent.GetChild(i);

            if (hijo.CompareTag(tag))
            {
                return hijo;
            }
        }

        return null;
    }
}