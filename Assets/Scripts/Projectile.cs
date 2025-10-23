using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Projectile Properties")]
    public float damage = 10f;
    public float explosionRadius = 2f;
    public float explosionForce = 500f;
    
    [Header("Physics")]
    public bool useGravity = true;
    public float mass = 1f;
    
    [Header("Special Effects")]
    public bool piercing = false;
    public int pierceCount = 0;
    public bool explosive = true;
    
    [Header("Visual Effects")]
    public GameObject explosionEffect;
    public GameObject trailEffect;
    public AudioClip explosionSound;
    public AudioClip launchSound;
    
    private Rigidbody2D rb;
    private bool hasExploded = false;
    private int currentPierceCount = 0;
    private TrailRenderer trailRenderer;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        
        // Set gravity scale
        if (rb != null && !useGravity)
        {
            rb.gravityScale = 0;
        }
        
        // Initialize trail
        trailRenderer = GetComponent<TrailRenderer>();
        if (trailRenderer != null && trailEffect != null)
        {
            trailRenderer = trailEffect.GetComponent<TrailRenderer>();
        }
        
        // Play launch sound
        if (launchSound != null)
        {
            AudioSource.PlayClipAtPoint(launchSound, transform.position);
        }
    }
    
    public void Launch(Vector2 force)
    {
        if (rb != null)
        {
            rb.AddForce(force, ForceMode2D.Impulse);
        }
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        // Don't explode when hitting the player who fired it
        if (other.CompareTag("Player") && !hasExploded)
        {
            return;
        }
        
        // Handle piercing
        if (piercing && currentPierceCount < pierceCount)
        {
            currentPierceCount++;
            // Apply damage but don't explode yet
            ApplyDamage(other);
            return;
        }
        
        // Explode on contact
        if (explosive)
        {
            Explode();
        }
        else
        {
            // Direct hit
            ApplyDamage(other);
            Destroy(gameObject);
        }
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        // Explode on collision with terrain or other objects
        if (!hasExploded && explosive)
        {
            Explode();
        }
        else if (!explosive)
        {
            // Direct hit
            ContactPoint2D contact = collision.contacts[0];
            ApplyDamage(contact.collider);
            Destroy(gameObject);
        }
    }
    
    void ApplyDamage(Collider2D target)
    {
        // Apply damage to destructible objects
        Destructible destructible = target.GetComponent<Destructible>();
        if (destructible != null)
        {
            destructible.TakeDamage(damage);
        }
        
        // Apply damage to player
        PlayerController player = target.GetComponent<PlayerController>();
        if (player != null)
        {
            player.TakeDamage(damage);
        }
    }
    
    void Explode()
    {
        if (hasExploded) return;
        
        hasExploded = true;
        
        // Create explosion effect
        if (explosionEffect != null)
        {
            Instantiate(explosionEffect, transform.position, Quaternion.identity);
        }
        
        // Play explosion sound
        if (explosionSound != null)
        {
            AudioSource.PlayClipAtPoint(explosionSound, transform.position);
        }
        
        // Apply damage to nearby objects
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, explosionRadius);
        
        foreach (Collider2D collider in colliders)
        {
            // Apply damage to destructible objects
            Destructible destructible = collider.GetComponent<Destructible>();
            if (destructible != null)
            {
                // Calculate damage falloff
                float distance = Vector2.Distance(transform.position, collider.transform.position);
                float falloff = 1 - (distance / explosionRadius);
                float finalDamage = damage * falloff;
                
                destructible.TakeDamage(finalDamage);
            }
            
            // Apply damage to players
            PlayerController player = collider.GetComponent<PlayerController>();
            if (player != null)
            {
                // Calculate damage falloff
                float distance = Vector2.Distance(transform.position, collider.transform.position);
                float falloff = 1 - (distance / explosionRadius);
                float finalDamage = damage * falloff;
                
                player.TakeDamage(finalDamage);
            }
            
            // Apply force to rigidbodies
            Rigidbody2D rb = collider.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                Vector2 forceDirection = collider.transform.position - transform.position;
                float distance = forceDirection.magnitude;
                
                if (distance <= explosionRadius && distance > 0)
                {
                    float forceMagnitude = (1 - (distance / explosionRadius)) * explosionForce;
                    rb.AddForce(forceDirection.normalized * forceMagnitude, ForceMode2D.Force);
                }
            }
        }
        
        // Destroy projectile
        Destroy(gameObject);
    }
    
    void OnDrawGizmosSelected()
    {
        // Draw explosion radius in editor
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}