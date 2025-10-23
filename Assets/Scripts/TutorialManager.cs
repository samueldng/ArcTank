using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

[System.Serializable]
public class TutorialStep
{
    public string title;
    public string description;
    public TutorialTrigger trigger;
    public Vector3 highlightPosition;
    public float highlightRadius = 1f;
    public bool waitForCompletion = true;
    
    public enum TutorialTrigger
    {
        Immediate,
        TimeDelay,
        PlayerAction,
        UIEvent,
        CustomCondition
    }
}

public class TutorialManager : MonoBehaviour
{
    [Header("Tutorial Settings")]
    public bool enableTutorial = true;
    public bool showTutorialOnFirstPlay = true;
    public float timeBetweenSteps = 1f;
    
    [Header("UI References")]
    public GameObject tutorialPanel;
    public Text titleText;
    public Text descriptionText;
    public Button nextButton;
    public Button skipButton;
    public Image highlightImage;
    
    [Header("Tutorial Steps")]
    public List<TutorialStep> tutorialSteps;
    
    private int currentStepIndex = 0;
    private bool isTutorialActive = false;
    private bool isWaitingForTrigger = false;
    
    public static TutorialManager Instance;
    
    void Awake()
    {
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
        if (enableTutorial && (showTutorialOnFirstPlay || !PlayerPrefs.HasKey("TutorialCompleted")))
        {
            StartTutorial();
        }
        else
        {
            HideTutorial();
        }
    }
    
    public void StartTutorial()
    {
        if (!enableTutorial) return;
        
        isTutorialActive = true;
        currentStepIndex = 0;
        
        if (tutorialPanel != null)
        {
            tutorialPanel.SetActive(true);
        }
        
        if (nextButton != null)
        {
            nextButton.onClick.AddListener(NextStep);
        }
        
        if (skipButton != null)
        {
            skipButton.onClick.AddListener(SkipTutorial);
        }
        
        ShowCurrentStep();
    }
    
    void ShowCurrentStep()
    {
        if (currentStepIndex >= tutorialSteps.Count)
        {
            EndTutorial();
            return;
        }
        
        TutorialStep step = tutorialSteps[currentStepIndex];
        
        // Update UI
        if (titleText != null)
            titleText.text = step.title;
            
        if (descriptionText != null)
            descriptionText.text = step.description;
            
        // Handle step trigger
        switch (step.trigger)
        {
            case TutorialStep.TutorialTrigger.Immediate:
                if (!step.waitForCompletion)
                {
                    Invoke("NextStep", timeBetweenSteps);
                }
                break;
                
            case TutorialStep.TutorialTrigger.TimeDelay:
                Invoke("NextStep", 2f); // Default delay
                break;
                
            case TutorialStep.TutorialTrigger.PlayerAction:
                isWaitingForTrigger = true;
                // Wait for player action
                break;
                
            case TutorialStep.TutorialTrigger.UIEvent:
                isWaitingForTrigger = true;
                // Wait for UI event
                break;
                
            case TutorialStep.TutorialTrigger.CustomCondition:
                isWaitingForTrigger = true;
                // Wait for custom condition
                break;
        }
        
        // Show highlight if needed
        ShowHighlight(step.highlightPosition, step.highlightRadius);
    }
    
    public void NextStep()
    {
        if (!isTutorialActive) return;
        
        currentStepIndex++;
        ShowCurrentStep();
    }
    
    public void SkipTutorial()
    {
        EndTutorial();
    }
    
    void EndTutorial()
    {
        isTutorialActive = false;
        PlayerPrefs.SetInt("TutorialCompleted", 1);
        PlayerPrefs.Save();
        
        HideTutorial();
        
        // Notify other systems
        GameEvents.TriggerNotification("Tutorial Complete", "You've completed the tutorial!", Notification.NotificationType.Success);
    }
    
    void HideTutorial()
    {
        if (tutorialPanel != null)
        {
            tutorialPanel.SetActive(false);
        }
        
        HideHighlight();
    }
    
    void ShowHighlight(Vector3 position, float radius)
    {
        if (highlightImage != null)
        {
            // Convert world position to screen position
            Vector3 screenPosition = Camera.main.WorldToScreenPoint(position);
            highlightImage.rectTransform.position = screenPosition;
            
            // Set size based on radius
            float size = radius * 100f; // Adjust as needed
            highlightImage.rectTransform.sizeDelta = new Vector2(size, size);
            
            highlightImage.gameObject.SetActive(true);
        }
    }
    
    void HideHighlight()
    {
        if (highlightImage != null)
        {
            highlightImage.gameObject.SetActive(false);
        }
    }
    
    // Public methods for triggering tutorial events
    public void TriggerPlayerAction()
    {
        if (isTutorialActive && isWaitingForTrigger)
        {
            TutorialStep step = tutorialSteps[currentStepIndex];
            if (step.trigger == TutorialStep.TutorialTrigger.PlayerAction)
            {
                isWaitingForTrigger = false;
                if (!step.waitForCompletion)
                {
                    Invoke("NextStep", timeBetweenSteps);
                }
                else
                {
                    NextStep();
                }
            }
        }
    }
    
    public void TriggerUIEvent()
    {
        if (isTutorialActive && isWaitingForTrigger)
        {
            TutorialStep step = tutorialSteps[currentStepIndex];
            if (step.trigger == TutorialStep.TutorialTrigger.UIEvent)
            {
                isWaitingForTrigger = false;
                if (!step.waitForCompletion)
                {
                    Invoke("NextStep", timeBetweenSteps);
                }
                else
                {
                    NextStep();
                }
            }
        }
    }
    
    public void TriggerCustomCondition()
    {
        if (isTutorialActive && isWaitingForTrigger)
        {
            TutorialStep step = tutorialSteps[currentStepIndex];
            if (step.trigger == TutorialStep.TutorialTrigger.CustomCondition)
            {
                isWaitingForTrigger = false;
                if (!step.waitForCompletion)
                {
                    Invoke("NextStep", timeBetweenSteps);
                }
                else
                {
                    NextStep();
                }
            }
        }
    }
    
    // Convenience methods
    public bool IsTutorialActive()
    {
        return isTutorialActive;
    }
    
    public int GetCurrentStepIndex()
    {
        return currentStepIndex;
    }
    
    public int GetTotalSteps()
    {
        return tutorialSteps.Count;
    }
}