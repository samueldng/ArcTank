using UnityEngine;
using System.Collections.Generic;

public static class Extensions
{
    /// <summary>
    /// Returns a random element from the list
    /// </summary>
    public static T RandomElement<T>(this List<T> list)
    {
        if (list == null || list.Count == 0)
            return default(T);
            
        return list[Random.Range(0, list.Count)];
    }
    
    /// <summary>
    /// Returns a random element from the array
    /// </summary>
    public static T RandomElement<T>(this T[] array)
    {
        if (array == null || array.Length == 0)
            return default(T);
            
        return array[Random.Range(0, array.Length)];
    }
    
    /// <summary>
    /// Shuffles the list in place
    /// </summary>
    public static void Shuffle<T>(this List<T> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            T temp = list[i];
            int randomIndex = Random.Range(i, list.Count);
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }
    
    /// <summary>
    /// Returns a random color
    /// </summary>
    public static Color RandomColor()
    {
        return new Color(
            Random.Range(0f, 1f),
            Random.Range(0f, 1f),
            Random.Range(0f, 1f),
            1f
        );
    }
    
    /// <summary>
    /// Clamps the vector's magnitude to the specified maximum
    /// </summary>
    public static Vector2 ClampMagnitude(this Vector2 vector, float maxLength)
    {
        if (vector.sqrMagnitude > maxLength * maxLength)
            return vector.normalized * maxLength;
        return vector;
    }
    
    /// <summary>
    /// Clamps the vector's magnitude to the specified maximum
    /// </summary>
    public static Vector3 ClampMagnitude(this Vector3 vector, float maxLength)
    {
        if (vector.sqrMagnitude > maxLength * maxLength)
            return vector.normalized * maxLength;
        return vector;
    }
    
    /// <summary>
    /// Converts a Vector2 to Vector3 with specified Z value
    /// </summary>
    public static Vector3 WithZ(this Vector2 vector, float z)
    {
        return new Vector3(vector.x, vector.y, z);
    }
    
    /// <summary>
    /// Converts a Vector3 to Vector2 (drops Z component)
    /// </summary>
    public static Vector2 ToVector2(this Vector3 vector)
    {
        return new Vector2(vector.x, vector.y);
    }
    
    /// <summary>
    /// Checks if layer is in layer mask
    /// </summary>
    public static bool Contains(this LayerMask mask, int layer)
    {
        return mask == (mask | (1 << layer));
    }
    
    /// <summary>
    /// Gets a random point within the bounds
    /// </summary>
    public static Vector3 RandomPoint(this Bounds bounds)
    {
        return new Vector3(
            Random.Range(bounds.min.x, bounds.max.x),
            Random.Range(bounds.min.y, bounds.max.y),
            Random.Range(bounds.min.z, bounds.max.z)
        );
    }
    
    /// <summary>
    /// Gets a random point on the bounds surface
    /// </summary>
    public static Vector3 RandomPointOnSurface(this Bounds bounds)
    {
        Vector3 result = bounds.center;
        Vector3 extents = bounds.extents;
        
        int axis = Random.Range(0, 3);
        float direction = Random.Range(0, 2) == 0 ? -1 : 1;
        
        switch (axis)
        {
            case 0: // X axis
                result.x += extents.x * direction;
                result.y += Random.Range(-extents.y, extents.y);
                result.z += Random.Range(-extents.z, extents.z);
                break;
            case 1: // Y axis
                result.x += Random.Range(-extents.x, extents.x);
                result.y += extents.y * direction;
                result.z += Random.Range(-extents.z, extents.z);
                break;
            case 2: // Z axis
                result.x += Random.Range(-extents.x, extents.x);
                result.y += Random.Range(-extents.y, extents.y);
                result.z += extents.z * direction;
                break;
        }
        
        return result;
    }
}