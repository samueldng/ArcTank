using UnityEngine;

/// <summary>
/// Brief description of what this script does
/// </summary>
public class ScriptTemplate : MonoBehaviour
{
    [Header("Component References")]
    // Reference to other components/scripts
    
    [Header("Configuration")]
    // Public variables that can be configured in the inspector
    
    [Header("Runtime Variables")]
    // Private variables used during runtime
    
    #region Unity Events
    void Awake()
    {
        // Called when the script instance is being loaded
    }
    
    void Start()
    {
        // Called before the first frame update
    }
    
    void Update()
    {
        // Called once per frame
    }
    
    void FixedUpdate()
    {
        // Called at a fixed interval (use for physics)
    }
    
    void OnDestroy()
    {
        // Called when the MonoBehaviour will be destroyed
    }
    #endregion
    
    #region Public Methods
    /// <summary>
    /// Brief description of what this method does
    /// </summary>
    public void PublicMethod()
    {
        // Implementation
    }
    #endregion
    
    #region Private Methods
    /// <summary>
    /// Brief description of what this method does
    /// </summary>
    void PrivateMethod()
    {
        // Implementation
    }
    #endregion
    
    #region Event Handlers
    /// <summary>
    /// Handles specific game events
    /// </summary>
    void OnGameEvent()
    {
        // Implementation
    }
    #endregion
}