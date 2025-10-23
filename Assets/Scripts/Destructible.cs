using UnityEngine;

public class Destructible : MonoBehaviour
{
    [Header("Destructible Properties")]
    public float maxHealth = 100f;
    public float currentHealth;
    
    [Header("Destruction Effects")]
    public GameObject destructionEffect;
    public AudioClip destructionSound;
    
    [Header("Fragmentation")]
    public GameObject fragmentPrefab;
    public int minFragments = 3;
    public int maxFragments = 8;
    
    void Start()
    {
        currentHealth = maxHealth;
    }
    
    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        
        // Visual feedback for damage
        StartCoroutine(DamageFlash());
        
        if (currentHealth <= 0)
        {
            DestroyObject();
        }
    }
    
    System.Collections.IEnumerator DamageFlash()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            Color originalColor = sr.color;
            sr.color = Color.red;
            yield return new WaitForSeconds(0.1f);
            sr.color = originalColor;
        }
    }
    
    void DestroyObject()
    {
        // Create destruction effect
        if (destructionEffect != null)
        {
            Instantiate(destructionEffect, transform.position, Quaternion.identity);
        }
        
        // Play destruction sound
        if (destructionSound != null)
        {
            AudioSource.PlayClipAtPoint(destructionSound, transform.position);
        }
        
        // Create fragments
        CreateFragments();
        
        // Destroy the object
        Destroy(gameObject);
    }
    
    void CreateFragments()
    {
        if (fragmentPrefab == null) return;
        
        int fragmentCount = Random.Range(minFragments, maxFragments + 1);
        
        for (int i = 0; i < fragmentCount; i++)
        {
            // Create fragment at object position
            GameObject fragment = Instantiate(fragmentPrefab, transform.position, Quaternion.identity);
            
            // Add random force to fragment
            Rigidbody2D rb = fragment.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                Vector2 randomForce = new Vector2(Random.Range(-1f, 1f), Random.Range(0f, 1f)).normalized;
                rb.AddForce(randomForce * Random.Range(100f, 300f), ForceMode2D.Force);
            }
            
            // Destroy fragment after some time
            Destroy(fragment, Random.Range(2f, 5f));
        }
    }
}