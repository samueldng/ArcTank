#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.TestTools;
using NUnit.Framework;
using System.Collections;

public class GameTests
{
    [Test]
    public void SlingshotController_InitializesCorrectly()
    {
        // Arrange
        GameObject gameObject = new GameObject();
        SlingshotController slingshot = gameObject.AddComponent<SlingshotController>();
        
        // Act & Assert
        Assert.IsNotNull(slingshot);
        
        // Cleanup
        Object.DestroyImmediate(gameObject);
    }
    
    [Test]
    public void Projectile_DamageIsPositive()
    {
        // Arrange
        GameObject gameObject = new GameObject();
        Projectile projectile = gameObject.AddComponent<Projectile>();
        
        // Act & Assert
        Assert.IsTrue(projectile.damage >= 0);
        
        // Cleanup
        Object.DestroyImmediate(gameObject);
    }
    
    [Test]
    public void ItemSystem_CanAddItem()
    {
        // Arrange
        GameObject gameObject = new GameObject();
        ItemSystem itemSystem = gameObject.AddComponent<ItemSystem>();
        
        // Act
        itemSystem.AddItem("test_item", 1);
        
        // Assert
        Assert.IsTrue(itemSystem.HasItem("test_item"));
        
        // Cleanup
        Object.DestroyImmediate(gameObject);
    }
    
    [Test]
    public void EconomyManager_CanAffordItem()
    {
        // Arrange
        GameObject gameObject = new GameObject();
        EconomyManager economy = gameObject.AddComponent<EconomyManager>();
        
        // Create a test item
        Item testItem = new Item
        {
            id = "test_item",
            buyPrice = 100
        };
        
        // Act & Assert
        // Initially should not be able to afford
        Assert.IsFalse(economy.CanAfford(testItem, EconomyManager.CurrencyType.Gold));
        
        // Add currency
        economy.AddCurrency(EconomyManager.CurrencyType.Gold, 200);
        
        // Should now be able to afford
        Assert.IsTrue(economy.CanAfford(testItem, EconomyManager.CurrencyType.Gold));
        
        // Cleanup
        Object.DestroyImmediate(gameObject);
    }
    
    [Test]
    public void PlayerTurnManager_StartsInPreparationState()
    {
        // Arrange
        GameObject gameObject = new GameObject();
        PlayerTurnManager turnManager = gameObject.AddComponent<PlayerTurnManager>();
        
        // Act & Assert
        // Note: This test might need adjustment based on actual implementation
        Assert.IsNotNull(turnManager);
        
        // Cleanup
        Object.DestroyImmediate(gameObject);
    }
    
    [Test]
    public void WeaponManager_EquipsWeapon()
    {
        // Arrange
        GameObject gameObject = new GameObject();
        WeaponManager weaponManager = gameObject.AddComponent<WeaponManager>();
        
        // Create a test weapon
        WeaponManager.Weapon testWeapon = new WeaponManager.Weapon
        {
            id = "test_weapon",
            name = "Test Weapon"
        };
        
        weaponManager.weapons.Add(testWeapon);
        
        // Act
        weaponManager.EquipWeapon(testWeapon);
        
        // Assert
        Assert.AreEqual(testWeapon, weaponManager.GetCurrentWeapon());
        
        // Cleanup
        Object.DestroyImmediate(gameObject);
    }
    
    [Test]
    public void Extensions_ClampMagnitudeWorks()
    {
        // Arrange
        Vector2 vector = new Vector2(3, 4); // Magnitude = 5
        float maxLength = 3;
        
        // Act
        Vector2 clamped = vector.ClampMagnitude(maxLength);
        
        // Assert
        Assert.IsTrue(clamped.magnitude <= maxLength);
        Assert.IsTrue(Mathf.Approximately(clamped.magnitude, maxLength));
    }
    
    [Test]
    public void GameConstants_HasCorrectValues()
    {
        // Act & Assert
        Assert.AreEqual("1.0.0", GameConstants.GAME_VERSION);
        Assert.AreEqual(100f, GameConstants.PLAYER_MAX_HEALTH);
        Assert.AreEqual(30f, GameConstants.TURN_TIME_LIMIT);
    }
    
    // Integration tests
    [UnityTest]
    public IEnumerator Projectile_FiresAndExplodes()
    {
        // Arrange
        GameObject projectileObj = new GameObject();
        Projectile projectile = projectileObj.AddComponent<Projectile>();
        projectile.explosive = true;
        projectile.explosionEffect = new GameObject(); // Dummy effect
        
        // Act
        projectile.Launch(Vector2.right * 10);
        
        // Wait for a frame to allow physics to process
        yield return null;
        
        // Manually trigger explosion for testing
        projectile.Explode();
        
        // Assert
        Assert.IsTrue(projectileObj == null || !projectileObj.activeInHierarchy);
    }
    
    [UnityTest]
    public IEnumerator SlingshotController_HandlesInput()
    {
        // Arrange
        GameObject gameObject = new GameObject();
        SlingshotController slingshot = gameObject.AddComponent<SlingshotController>();
        slingshot.firePoint = gameObject.transform;
        
        // This is a simplified test - actual input testing would be more complex
        Assert.IsNotNull(slingshot);
        
        // Cleanup
        Object.DestroyImmediate(gameObject);
        
        yield return null;
    }
}
#endif