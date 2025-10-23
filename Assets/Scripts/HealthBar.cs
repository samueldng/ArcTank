using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [Header("Health Bar References")]
    public Slider healthSlider;
    public Gradient healthGradient;
    public Image fillImage;
    public Text healthText;
    
    [Header("Animation Settings")]
    public float lerpSpeed = 2f;
    
    private float targetHealth;
    private float currentHealth;
    private float maxHealth;
    
    void Start()
    {
        // Initialize with full health
        currentHealth = 1f;
        targetHealth = 1f;
        maxHealth = 1f;
        
        UpdateHealthBar();
    }
    
    void Update()
    {
        // Smoothly interpolate to target health
        if (currentHealth != targetHealth)
        {
            currentHealth = Mathf.Lerp(currentHealth, targetHealth, lerpSpeed * Time.deltaTime);
            UpdateHealthBar();
        }
    }
    
    public void SetMaxHealth(float maxHealth)
    {
        this.maxHealth = maxHealth;
    }
    
    public void SetHealth(float health)
    {
        targetHealth = health / maxHealth;
        targetHealth = Mathf.Clamp01(targetHealth);
    }
    
    public void SetHealthImmediate(float health)
    {
        targetHealth = health / maxHealth;
        targetHealth = Mathf.Clamp01(targetHealth);
        currentHealth = targetHealth;
        UpdateHealthBar();
    }
    
    void UpdateHealthBar()
    {
        // Update slider value
        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
        }
        
        // Update fill color based on gradient
        if (fillImage != null)
        {
            fillImage.color = healthGradient.Evaluate(currentHealth);
        }
        
        // Update health text
        if (healthText != null)
        {
            int displayHealth = Mathf.RoundToInt(currentHealth * maxHealth);
            int displayMaxHealth = Mathf.RoundToInt(maxHealth);
            healthText.text = displayHealth + "/" + displayMaxHealth;
        }
    }
    
    public void TakeDamage(float damage)
    {
        targetHealth -= damage / maxHealth;
        targetHealth = Mathf.Clamp01(targetHealth);
        
        // Visual feedback
        StartCoroutine(DamageEffect());
    }
    
    System.Collections.IEnumerator DamageEffect()
    {
        // Flash red when taking damage
        if (fillImage != null)
        {
            Color originalColor = fillImage.color;
            fillImage.color = Color.red;
            yield return new WaitForSeconds(0.1f);
            fillImage.color = originalColor;
        }
    }
}