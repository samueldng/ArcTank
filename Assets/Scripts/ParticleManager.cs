using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class ParticleEffect
{
    public string name;
    public ParticleSystem prefab;
    public bool usePooling = true;
    public float lifetime = 5f;
}

public class ParticleManager : MonoBehaviour
{
    [Header("Particle Effects")]
    public List<ParticleEffect> particleEffects;
    
    [Header("Pooling Settings")]
    public int defaultPoolSize = 10;
    
    private Dictionary<string, Queue<ParticleSystem>> particlePools;
    private Dictionary<string, ParticleEffect> effectLookup;
    
    public static ParticleManager Instance;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        InitializeParticlePools();
    }
    
    void InitializeParticlePools()
    {
        particlePools = new Dictionary<string, Queue<ParticleSystem>>();
        effectLookup = new Dictionary<string, ParticleEffect>();
        
        foreach (ParticleEffect effect in particleEffects)
        {
            effectLookup[effect.name] = effect;
            
            if (effect.usePooling)
            {
                Queue<ParticleSystem> pool = new Queue<ParticleSystem>();
                
                for (int i = 0; i < defaultPoolSize; i++)
                {
                    ParticleSystem instance = Instantiate(effect.prefab);
                    instance.gameObject.SetActive(false);
                    pool.Enqueue(instance);
                    DontDestroyOnLoad(instance);
                }
                
                particlePools[effect.name] = pool;
            }
        }
    }
    
    public ParticleSystem PlayEffect(string effectName, Vector3 position, Quaternion rotation)
    {
        if (!effectLookup.ContainsKey(effectName))
        {
            Debug.LogWarning("Particle effect not found: " + effectName);
            return null;
        }
        
        ParticleEffect effect = effectLookup[effectName];
        
        if (effect.usePooling && particlePools.ContainsKey(effectName))
        {
            return PlayPooledEffect(effect, position, rotation);
        }
        else
        {
            return PlayInstantiatedEffect(effect, position, rotation);
        }
    }
    
    ParticleSystem PlayPooledEffect(ParticleEffect effect, Vector3 position, Quaternion rotation)
    {
        Queue<ParticleSystem> pool = particlePools[effect.name];
        ParticleSystem particleSystem = null;
        
        // Try to get from pool
        if (pool.Count > 0)
        {
            particleSystem = pool.Dequeue();
        }
        else
        {
            // Create new instance if pool is empty
            particleSystem = Instantiate(effect.prefab);
            DontDestroyOnLoad(particleSystem);
        }
        
        // Configure and play
        particleSystem.transform.position = position;
        particleSystem.transform.rotation = rotation;
        particleSystem.gameObject.SetActive(true);
        particleSystem.Play();
        
        // Return to pool after lifetime
        StartCoroutine(ReturnToPool(effect.name, particleSystem, effect.lifetime));
        
        return particleSystem;
    }
    
    ParticleSystem PlayInstantiatedEffect(ParticleEffect effect, Vector3 position, Quaternion rotation)
    {
        ParticleSystem particleSystem = Instantiate(effect.prefab, position, rotation);
        particleSystem.Play();
        
        // Destroy after lifetime
        Destroy(particleSystem.gameObject, effect.lifetime);
        
        return particleSystem;
    }
    
    IEnumerator ReturnToPool(string effectName, ParticleSystem particleSystem, float delay)
    {
        yield return new WaitForSeconds(delay);
        
        if (particleSystem != null && particleSystem.gameObject != null)
        {
            particleSystem.Stop();
            particleSystem.gameObject.SetActive(false);
            
            if (particlePools.ContainsKey(effectName))
            {
                particlePools[effectName].Enqueue(particleSystem);
            }
        }
    }
    
    public ParticleSystem PlayExplosion(Vector3 position)
    {
        return PlayEffect("Explosion", position, Quaternion.identity);
    }
    
    public ParticleSystem PlayMuzzleFlash(Vector3 position, Quaternion rotation)
    {
        return PlayEffect("MuzzleFlash", position, rotation);
    }
    
    public ParticleSystem PlayDust(Vector3 position)
    {
        return PlayEffect("Dust", position, Quaternion.identity);
    }
    
    public ParticleSystem PlaySmoke(Vector3 position)
    {
        return PlayEffect("Smoke", position, Quaternion.identity);
    }
    
    public void StopEffect(ParticleSystem particleSystem)
    {
        if (particleSystem != null)
        {
            particleSystem.Stop();
        }
    }
    
    public void StopAllEffects()
    {
        ParticleSystem[] allParticles = FindObjectsOfType<ParticleSystem>();
        foreach (ParticleSystem ps in allParticles)
        {
            ps.Stop();
        }
    }
}