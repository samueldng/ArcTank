using UnityEngine;
using UnityEngine.UI;

public class WindController : MonoBehaviour
{
    [Header("Wind Settings")]
    public float minWindStrength = -5f;
    public float maxWindStrength = 5f;
    public float windChangeInterval = 5f;
    public float windChangeSpeed = 1f;
    
    [Header("UI")]
    public Slider windIndicator;
    public Text windValueText;
    
    private float currentWindStrength;
    private float targetWindStrength;
    private float windChangeTimer;
    
    public static WindController Instance;
    
    void Awake()
    {
        // Singleton pattern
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
        // Initialize wind
        currentWindStrength = Random.Range(minWindStrength, maxWindStrength);
        targetWindStrength = currentWindStrength;
        
        UpdateWindUI();
    }
    
    void Update()
    {
        // Update wind change timer
        windChangeTimer += Time.deltaTime;
        
        // Change wind direction periodically
        if (windChangeTimer >= windChangeInterval)
        {
            ChangeWind();
            windChangeTimer = 0;
        }
        
        // Smoothly transition to target wind strength
        currentWindStrength = Mathf.Lerp(currentWindStrength, targetWindStrength, windChangeSpeed * Time.deltaTime);
        
        UpdateWindUI();
    }
    
    void ChangeWind()
    {
        targetWindStrength = Random.Range(minWindStrength, maxWindStrength);
        Debug.Log("Wind changed to: " + targetWindStrength.ToString("F1"));
    }
    
    void UpdateWindUI()
    {
        // Update slider
        if (windIndicator != null)
        {
            // Normalize value from -5..5 to 0..1
            windIndicator.value = (currentWindStrength - minWindStrength) / (maxWindStrength - minWindStrength);
        }
        
        // Update text
        if (windValueText != null)
        {
            windValueText.text = currentWindStrength.ToString("F1");
        }
    }
    
    public float GetWindStrength()
    {
        return currentWindStrength;
    }
    
    public Vector2 GetWindForce()
    {
        return new Vector2(currentWindStrength, 0);
    }
    
    // Method to manually set wind for testing
    public void SetWindStrength(float strength)
    {
        targetWindStrength = Mathf.Clamp(strength, minWindStrength, maxWindStrength);
    }
}