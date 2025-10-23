using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    [Header("Input Settings")]
    public bool useTouchControls = true;
    public bool useGamepad = false;
    public float touchSensitivity = 1.0f;
    
    [Header("Input References")]
    public PlayerInput playerInput;
    
    // Input actions
    private InputAction touchPositionAction;
    private InputAction touchPressAction;
    private InputAction mousePositionAction;
    private InputAction mousePressAction;
    private InputAction keyboardMoveAction;
    private InputAction keyboardFireAction;
    
    // Touch tracking
    private Vector2 touchStartPosition;
    private Vector2 touchCurrentPosition;
    private bool isTouching = false;
    
    public static InputManager Instance;
    
    // Delegates for input events
    public delegate void TouchStartDelegate(Vector2 position);
    public delegate void TouchMoveDelegate(Vector2 startPosition, Vector2 currentPosition);
    public delegate void TouchEndDelegate(Vector2 startPosition, Vector2 endPosition);
    public delegate void FireDelegate();
    public delegate void MoveDelegate(Vector2 direction);
    
    // Events
    public event TouchStartDelegate OnTouchStart;
    public event TouchMoveDelegate OnTouchMove;
    public event TouchEndDelegate OnTouchEnd;
    public event FireDelegate OnFire;
    public event MoveDelegate OnMove;
    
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
        if (playerInput == null)
        {
            playerInput = GetComponent<PlayerInput>();
        }
        
        if (playerInput != null)
        {
            // Get input actions
            touchPositionAction = playerInput.actions["TouchPosition"];
            touchPressAction = playerInput.actions["TouchPress"];
            mousePositionAction = playerInput.actions["MousePosition"];
            mousePressAction = playerInput.actions["MousePress"];
            keyboardMoveAction = playerInput.actions["Move"];
            keyboardFireAction = playerInput.actions["Fire"];
        }
    }
    
    void Update()
    {
        HandleTouchInput();
        HandleMouseInput();
        HandleKeyboardInput();
    }
    
    void HandleTouchInput()
    {
        if (!useTouchControls) return;
        
        // Touch position
        if (touchPositionAction != null)
        {
            touchCurrentPosition = touchPositionAction.ReadValue<Vector2>();
        }
        
        // Touch press
        if (touchPressAction != null)
        {
            bool isCurrentlyPressed = touchPressAction.IsPressed();
            
            if (isCurrentlyPressed && !isTouching)
            {
                // Touch started
                isTouching = true;
                touchStartPosition = touchCurrentPosition;
                OnTouchStart?.Invoke(touchStartPosition);
            }
            else if (isCurrentlyPressed && isTouching)
            {
                // Touch moved
                OnTouchMove?.Invoke(touchStartPosition, touchCurrentPosition);
            }
            else if (!isCurrentlyPressed && isTouching)
            {
                // Touch ended
                isTouching = false;
                OnTouchEnd?.Invoke(touchStartPosition, touchCurrentPosition);
            }
        }
    }
    
    void HandleMouseInput()
    {
        if (useTouchControls) return; // Prefer touch when available
        
        // Mouse position
        if (mousePositionAction != null)
        {
            touchCurrentPosition = mousePositionAction.ReadValue<Vector2>();
        }
        
        // Mouse press
        if (mousePressAction != null)
        {
            bool isCurrentlyPressed = mousePressAction.IsPressed();
            
            if (isCurrentlyPressed && !isTouching)
            {
                // Mouse press started
                isTouching = true;
                touchStartPosition = touchCurrentPosition;
                OnTouchStart?.Invoke(touchStartPosition);
            }
            else if (isCurrentlyPressed && isTouching)
            {
                // Mouse moved while pressed
                OnTouchMove?.Invoke(touchStartPosition, touchCurrentPosition);
            }
            else if (!isCurrentlyPressed && isTouching)
            {
                // Mouse press ended
                isTouching = false;
                OnTouchEnd?.Invoke(touchStartPosition, touchCurrentPosition);
            }
        }
    }
    
    void HandleKeyboardInput()
    {
        // Movement
        if (keyboardMoveAction != null)
        {
            Vector2 moveDirection = keyboardMoveAction.ReadValue<Vector2>();
            if (moveDirection != Vector2.zero)
            {
                OnMove?.Invoke(moveDirection);
            }
        }
        
        // Fire
        if (keyboardFireAction != null && keyboardFireAction.WasPressedThisFrame())
        {
            OnFire?.Invoke();
        }
    }
    
    // Utility methods
    public Vector2 GetTouchStartPosition()
    {
        return touchStartPosition;
    }
    
    public Vector2 GetTouchCurrentPosition()
    {
        return touchCurrentPosition;
    }
    
    public bool IsTouching()
    {
        return isTouching;
    }
    
    public Vector2 GetDragVector()
    {
        if (isTouching)
        {
            return touchStartPosition - touchCurrentPosition;
        }
        return Vector2.zero;
    }
    
    public float GetDragMagnitude()
    {
        return GetDragVector().magnitude * touchSensitivity;
    }
    
    public Vector2 GetDragDirection()
    {
        Vector2 dragVector = GetDragVector();
        if (dragVector.magnitude > 0)
        {
            return dragVector.normalized;
        }
        return Vector2.zero;
    }
    
    // Enable/disable input
    public void EnableInput(bool enable)
    {
        if (playerInput != null)
        {
            if (enable)
            {
                playerInput.ActivateInput();
            }
            else
            {
                playerInput.DeactivateInput();
            }
        }
    }
}