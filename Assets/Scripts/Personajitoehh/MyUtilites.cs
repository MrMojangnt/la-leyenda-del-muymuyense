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

        var randomPosition = new Vector3(Random.Range(minX, maxX), Random.Range(minY, maxY), Random.Range(minZ,maxZ));

        return randomPosition;
    } 
}