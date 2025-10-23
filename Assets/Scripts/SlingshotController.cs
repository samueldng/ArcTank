using UnityEngine;

public class SlingshotController : MonoBehaviour
{
    [Header("Slingshot Settings")]
    public float maxDragDistance = 5f;
    public float powerMultiplier = 10f;
    public LayerMask groundLayer;
    
    [Header("Trajectory Prediction")]
    public GameObject trajectoryPointPrefab;
    public int trajectoryPointsCount = 30;
    public float trajectorySpacing = 0.1f;
    
    private Vector3 dragStartPoint;
    private Vector3 dragEndPoint;
    private bool isDragging = false;
    private LineRenderer aimLine;
    private GameObject[] trajectoryPoints;
    
    [Header("References")]
    public Transform firePoint;
    public Projectile projectilePrefab;
    public WeaponManager weaponManager; // Added reference to WeaponManager
    public PlayerController playerController; // Added reference to PlayerController
    
    void Start()
    {
        // Initialize aim line renderer
        aimLine = gameObject.AddComponent<LineRenderer>();
        aimLine.positionCount = 2;
        aimLine.startWidth = 0.1f;
        aimLine.endWidth = 0.1f;
        aimLine.enabled = false;
        
        // Initialize trajectory points
        InitializeTrajectoryPoints();
    }
    
    void Update()
    {
        HandleInput();
    }
    
    void HandleInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            StartDrag();
        }
        else if (Input.GetMouseButton(0) && isDragging)
        {
            ContinueDrag();
        }
        else if (Input.GetMouseButtonUp(0) && isDragging)
        {
            Release();
        }
    }
    
    void StartDrag()
    {
        // Convert mouse position to world position
        Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPosition.z = 0;
        
        // Check if we're clicking on the slingshot area
        if (Vector3.Distance(mouseWorldPosition, firePoint.position) < maxDragDistance)
        {
            dragStartPoint = mouseWorldPosition;
            isDragging = true;
            aimLine.enabled = true;
            
            // Show trajectory prediction
            ShowTrajectoryPrediction();
        }
    }
    
    void ContinueDrag()
    {
        // Get current mouse position
        Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPosition.z = 0;
        
        // Calculate drag vector
        Vector3 dragVector = dragStartPoint - mouseWorldPosition;
        
        // Limit drag distance
        if (dragVector.magnitude > maxDragDistance)
        {
            dragVector = dragVector.normalized * maxDragDistance;
        }
        
        dragEndPoint = dragStartPoint - dragVector;
        
        // Update aim line
        aimLine.SetPosition(0, firePoint.position);
        aimLine.SetPosition(1, dragEndPoint);
        
        // Update trajectory prediction
        UpdateTrajectoryPrediction(dragVector);
    }
    
    void Release()
    {
        // Calculate force vector
        Vector3 forceVector = dragStartPoint - dragEndPoint;
        
        // Apply power multiplier
        forceVector *= powerMultiplier;
        
        // Fire projectile using WeaponManager
        FireProjectile(forceVector);
        
        // Reset dragging state
        isDragging = false;
        aimLine.enabled = false;
        
        // Hide trajectory points
        HideTrajectoryPoints();
        
        // Notify player controller that projectile was fired
        if (playerController != null)
        {
            playerController.OnProjectileFired();
        }
    }
    
    void FireProjectile(Vector3 force)
    {
        // Use WeaponManager to fire weapon if available
        if (weaponManager != null && weaponManager.GetCurrentWeapon() != null)
        {
            weaponManager.FireWeapon(firePoint.position, force);
        }
        else
        {
            // Fallback to direct projectile instantiation
            Projectile newProjectile = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
            newProjectile.Launch(force);
        }
    }
    
    void InitializeTrajectoryPoints()
    {
        trajectoryPoints = new GameObject[trajectoryPointsCount];
        
        for (int i = 0; i < trajectoryPointsCount; i++)
        {
            trajectoryPoints[i] = Instantiate(trajectoryPointPrefab);
            trajectoryPoints[i].SetActive(false);
        }
    }
    
    void ShowTrajectoryPrediction()
    {
        for (int i = 0; i < trajectoryPointsCount; i++)
        {
            trajectoryPoints[i].SetActive(true);
        }
    }
    
    void UpdateTrajectoryPrediction(Vector3 initialVelocity)
    {
        Vector3 position = firePoint.position;
        Vector3 velocity = initialVelocity;
        float gravity = Physics2D.gravity.y;
        
        // Apply wind force if WindController exists
        Vector2 windForce = Vector2.zero;
        if (WindController.Instance != null)
        {
            windForce = WindController.Instance.GetWindForce();
        }
        
        for (int i = 0; i < trajectoryPointsCount; i++)
        {
            // Calculate time for this point
            float timeStep = i * trajectorySpacing;
            
            // Calculate position using physics equations
            Vector3 newPosition = position + velocity * timeStep;
            newPosition.y += 0.5f * gravity * timeStep * timeStep;
            
            // Apply wind effect (simplified)
            newPosition += new Vector3(windForce.x * timeStep * timeStep * 0.5f, 0, 0);
            
            // Update trajectory point position
            trajectoryPoints[i].transform.position = newPosition;
        }
    }
    
    void HideTrajectoryPoints()
    {
        for (int i = 0; i < trajectoryPointsCount; i++)
        {
            trajectoryPoints[i].SetActive(false);
        }
    }
}