using UnityEngine;
using System.Collections;

public class CameraShake : MonoBehaviour
{
    [Header("Shake Settings")]
    public float shakeDuration = 0.3f;
    public float shakeMagnitude = 0.7f;
    public float dampingSpeed = 1.0f;
    
    [Header("References")]
    public Transform cameraTransform;
    
    private Vector3 initialPosition;
    private float currentShakeDuration;
    private float currentShakeMagnitude;
    
    public static CameraShake Instance;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        if (cameraTransform == null)
        {
            cameraTransform = GetComponent<Transform>();
        }
        
        initialPosition = cameraTransform.localPosition;
    }
    
    void Update()
    {
        if (currentShakeDuration > 0)
        {
            // Calculate random shake offset
            Vector3 shakeOffset = Random.insideUnitSphere * currentShakeMagnitude;
            
            // Apply to camera position
            cameraTransform.localPosition = initialPosition + shakeOffset;
            
            // Reduce shake over time
            currentShakeDuration -= Time.deltaTime * dampingSpeed;
            currentShakeMagnitude = Mathf.Lerp(currentShakeMagnitude, 0, Time.deltaTime * dampingSpeed);
        }
        else
        {
            // Reset camera position when shake is done
            currentShakeDuration = 0f;
            cameraTransform.localPosition = initialPosition;
        }
    }
    
    public void ShakeCamera(float duration = -1, float magnitude = -1)
    {
        // Use default values if not specified
        if (duration <= 0) duration = shakeDuration;
        if (magnitude <= 0) magnitude = shakeMagnitude;
        
        // Set shake parameters
        currentShakeDuration = duration;
        currentShakeMagnitude = magnitude;
    }
    
    public void ShakeCameraFromPosition(Vector3 explosionPosition, float explosionRadius, float maxMagnitude = -1)
    {
        if (maxMagnitude <= 0) maxMagnitude = shakeMagnitude;
        
        // Calculate distance from camera to explosion
        float distance = Vector3.Distance(cameraTransform.position, explosionPosition);
        
        // Calculate shake magnitude based on distance
        float distanceFactor = Mathf.Clamp01(1 - (distance / explosionRadius));
        float magnitude = maxMagnitude * distanceFactor;
        
        // Calculate duration based on magnitude
        float duration = shakeDuration * distanceFactor;
        
        // Apply shake if within range
        if (distanceFactor > 0)
        {
            ShakeCamera(duration, magnitude);
        }
    }
    
    // Coroutine version for more control
    public IEnumerator ShakeCoroutine(float duration, float magnitude)
    {
        Vector3 originalPosition = cameraTransform.localPosition;
        
        float elapsed = 0.0f;
        
        while (elapsed < duration)
        {
            Vector3 shakeOffset = Random.insideUnitSphere * magnitude;
            cameraTransform.localPosition = originalPosition + shakeOffset;
            
            elapsed += Time.deltaTime;
            
            // Gradually reduce magnitude
            float strength = 1 - (elapsed / duration);
            magnitude = shakeMagnitude * strength;
            
            yield return null;
        }
        
        cameraTransform.localPosition = originalPosition;
    }
    
    // Convenience methods for different shake intensities
    public void ShakeLight()
    {
        ShakeCamera(0.1f, 0.2f);
    }
    
    public void ShakeMedium()
    {
        ShakeCamera(0.3f, 0.5f);
    }
    
    public void ShakeHeavy()
    {
        ShakeCamera(0.5f, 1.0f);
    }
    
    public void ShakeExplosion(Vector3 position, float radius)
    {
        ShakeCameraFromPosition(position, radius, 1.0f);
    }
}