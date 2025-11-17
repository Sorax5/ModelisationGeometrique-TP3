using UnityEngine;

[CreateAssetMenu(fileName = "Sphere", menuName = "tree/Sphere")]
public class Sphere : ScriptableObject
{
    public float radius = 1.0f;
    public Vector3 WorldPosition = Vector3.zero;

    public bool IsPointInsideSphere(Vector3 point)
    {
        float distanceSquared = (point - WorldPosition).sqrMagnitude;
        return distanceSquared <= radius * radius;
    }

    public bool IntersectsCube(Vector3 cubeCenter, float cubeSize)
    {
        Vector3 toCenter = WorldPosition - cubeCenter;
        Vector3 halfSize = new Vector3(cubeSize / 2, cubeSize / 2, cubeSize / 2);
        Vector3 clamped = Vector3.Max(-halfSize, Vector3.Min(halfSize, toCenter));
        Vector3 closestPoint = toCenter - clamped;
        return closestPoint.sqrMagnitude <= radius * radius;
    }
}
