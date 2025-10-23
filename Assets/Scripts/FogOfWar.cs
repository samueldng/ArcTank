using UnityEngine;
using System.Collections.Generic;

public class FogOfWar : MonoBehaviour
{
    [Header("Fog Settings")]
    public bool enableFogOfWar = true;
    public float revealRadius = 5f;
    public LayerMask revealLayers;
    public float updateInterval = 0.1f;
    
    [Header("Visual Settings")]
    public Material fogMaterial;
    public Color fogColor = new Color(0, 0, 0, 0.8f);
    public bool smoothEdges = true;
    
    [Header("References")]
    public Camera mainCamera;
    public Transform playerTransform;
    
    private Mesh fogMesh;
    private MeshFilter meshFilter;
    private MeshRenderer meshRenderer;
    private List<Vector3> vertices;
    private List<int> triangles;
    private List<Color> colors;
    private float lastUpdateTime;
    
    void Start()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }
        
        InitializeFogMesh();
    }
    
    void Update()
    {
        if (!enableFogOfWar) return;
        
        if (Time.time - lastUpdateTime > updateInterval)
        {
            UpdateFog();
            lastUpdateTime = Time.time;
        }
    }
    
    void InitializeFogMesh()
    {
        // Create fog mesh
        GameObject fogObject = new GameObject("FogOfWar");
        fogObject.transform.SetParent(transform);
        fogObject.layer = gameObject.layer;
        
        meshFilter = fogObject.AddComponent<MeshFilter>();
        meshRenderer = fogObject.AddComponent<MeshRenderer>();
        
        if (fogMaterial == null)
        {
            // Create default material
            Shader shader = Shader.Find("Unlit/Color");
            fogMaterial = new Material(shader);
            fogMaterial.color = fogColor;
        }
        
        meshRenderer.material = fogMaterial;
        
        // Create initial mesh
        CreateFogMesh();
    }
    
    void CreateFogMesh()
    {
        if (meshFilter == null) return;
        
        // Create a simple quad that covers the camera view
        fogMesh = new Mesh();
        meshFilter.mesh = fogMesh;
        
        Vector3[] corners = GetCameraCorners();
        
        vertices = new List<Vector3>(corners);
        triangles = new List<int> { 0, 1, 2, 2, 3, 0 };
        colors = new List<Color>(new Color[4] { fogColor, fogColor, fogColor, fogColor });
        
        fogMesh.vertices = vertices.ToArray();
        fogMesh.triangles = triangles.ToArray();
        fogMesh.colors = colors.ToArray();
        fogMesh.RecalculateBounds();
    }
    
    Vector3[] GetCameraCorners()
    {
        if (mainCamera == null) return new Vector3[4];
        
        Vector3[] corners = new Vector3[4];
        float distance = 10f; // Distance from camera
        
        corners[0] = mainCamera.ViewportToWorldPoint(new Vector3(0, 0, distance)); // Bottom left
        corners[1] = mainCamera.ViewportToWorldPoint(new Vector3(1, 0, distance)); // Bottom right
        corners[2] = mainCamera.ViewportToWorldPoint(new Vector3(1, 1, distance)); // Top right
        corners[3] = mainCamera.ViewportToWorldPoint(new Vector3(0, 1, distance)); // Top left
        
        // Set z to same plane as fog
        for (int i = 0; i < corners.Length; i++)
        {
            corners[i].z = transform.position.z;
        }
        
        return corners;
    }
    
    void UpdateFog()
    {
        if (playerTransform == null) return;
        
        // Reveal area around player
        RevealArea(playerTransform.position, revealRadius);
    }
    
    void RevealArea(Vector3 center, float radius)
    {
        if (vertices == null || colors == null) return;
        
        // Update colors to reveal area
        for (int i = 0; i < vertices.Count; i++)
        {
            float distance = Vector3.Distance(vertices[i], center);
            if (distance <= radius)
            {
                // Fully reveal
                colors[i] = new Color(0, 0, 0, 0);
            }
            else if (smoothEdges && distance <= radius * 1.5f)
            {
                // Partially reveal with falloff
                float alpha = Mathf.Clamp01((distance - radius) / (radius * 0.5f));
                colors[i] = new Color(0, 0, 0, fogColor.a * alpha);
            }
            else
            {
                // Keep foggy
                colors[i] = fogColor;
            }
        }
        
        // Update mesh
        if (fogMesh != null)
        {
            fogMesh.colors = colors.ToArray();
        }
    }
    
    public void RevealPosition(Vector3 position, float radius)
    {
        RevealArea(position, radius);
    }
    
    public void SetFogEnabled(bool enabled)
    {
        enableFogOfWar = enabled;
        if (meshRenderer != null)
        {
            meshRenderer.enabled = enabled;
        }
    }
    
    public bool IsPositionVisible(Vector3 position)
    {
        if (!enableFogOfWar || playerTransform == null) return true;
        
        float distance = Vector3.Distance(position, playerTransform.position);
        return distance <= revealRadius;
    }
    
    void OnDrawGizmosSelected()
    {
        if (playerTransform != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(playerTransform.position, revealRadius);
        }
    }
}