using UnityEngine;
using System.Collections.Generic;

public class WeaponManager : MonoBehaviour
{
    [Header("Weapons")]
    public List<Weapon> weapons;
    public Weapon currentWeapon;
    
    [System.Serializable]
    public class Weapon
    {
        public string id;
        public string name;
        public Projectile projectilePrefab;
        public float baseDamage = 10f;
        public float explosionRadius = 2f;
        public float fireRate = 1f; // Shots per second
        public Sprite icon;
        public Item.ItemRarity rarity;
        
        // Special effects
        public bool hasExplosion = true;
        public bool hasSplashDamage = true;
        public bool hasPiercing = false;
        
        // Visual effects
        public GameObject muzzleFlash;
        public AudioClip fireSound;
    }
    
    void Start()
    {
        // Set initial weapon
        if (weapons.Count > 0)
        {
            EquipWeapon(weapons[0]);
        }
    }
    
    public void EquipWeapon(Weapon weapon)
    {
        currentWeapon = weapon;
        Debug.Log("Equipped weapon: " + weapon.name);
    }
    
    public void EquipWeaponById(string weaponId)
    {
        Weapon weapon = weapons.Find(w => w.id == weaponId);
        if (weapon != null)
        {
            EquipWeapon(weapon);
        }
        else
        {
            Debug.LogWarning("Weapon not found: " + weaponId);
        }
    }
    
    public Weapon GetWeaponById(string weaponId)
    {
        return weapons.Find(w => w.id == weaponId);
    }
    
    public Projectile FireWeapon(Vector3 position, Vector3 force)
    {
        if (currentWeapon == null) return null;
        
        // Instantiate projectile
        Projectile projectile = Instantiate(currentWeapon.projectilePrefab, position, Quaternion.identity);
        
        // Configure projectile based on weapon
        projectile.damage = currentWeapon.baseDamage;
        projectile.explosionRadius = currentWeapon.explosionRadius;
        
        // Apply force
        projectile.Launch(force);
        
        // Play fire effects
        PlayFireEffects(position);
        
        return projectile;
    }
    
    void PlayFireEffects(Vector3 position)
    {
        if (currentWeapon == null) return;
        
        // Muzzle flash
        if (currentWeapon.muzzleFlash != null)
        {
            GameObject flash = Instantiate(currentWeapon.muzzleFlash, position, Quaternion.identity);
            Destroy(flash, 0.1f);
        }
        
        // Fire sound
        if (currentWeapon.fireSound != null)
        {
            AudioSource.PlayClipAtPoint(currentWeapon.fireSound, position);
        }
    }
    
    public List<Weapon> GetAvailableWeapons()
    {
        return weapons;
    }
    
    public Weapon GetCurrentWeapon()
    {
        return currentWeapon;
    }
}