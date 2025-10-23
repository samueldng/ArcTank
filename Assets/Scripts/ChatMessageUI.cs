using UnityEngine;
using UnityEngine.UI;
using System;

public class ChatMessageUI : MonoBehaviour
{
    [Header("UI Elements")]
    public Text playerNameText;
    public Text messageText;
    public Text timestampText;
    public Image background;
    public Image playerIcon;
    public Button playerButton;
    
    private ChatMessage messageData;
    
    void Start()
    {
        // Set up button listener
        if (playerButton != null)
        {
            playerButton.onClick.AddListener(OnPlayerButtonClicked);
        }
    }
    
    public void Initialize(ChatMessage message)
    {
        messageData = message;
        UpdateUI();
    }
    
    void UpdateUI()
    {
        if (messageData == null) return;
        
        // Update player name
        if (playerNameText != null)
        {
            playerNameText.text = messageData.playerName;
            
            // Color code based on message type
            switch (messageData.type)
            {
                case ChatMessage.MessageType.System:
                    playerNameText.color = Color.yellow;
                    break;
                case ChatMessage.MessageType.Private:
                    playerNameText.color = Color.magenta;
                    break;
                default:
                    playerNameText.color = Color.white;
                    break;
            }
        }
        
        // Update message text
        if (messageText != null)
        {
            messageText.text = messageData.message;
        }
        
        // Update timestamp
        if (timestampText != null)
        {
            timestampText.text = messageData.timestamp.ToString("HH:mm");
        }
        
        // Update background
        if (background != null)
        {
            switch (messageData.type)
            {
                case ChatMessage.MessageType.System:
                    background.color = new Color(0.3f, 0.3f, 0.1f, 0.7f); // Dark yellow
                    break;
                case ChatMessage.MessageType.Private:
                    background.color = new Color(0.3f, 0.1f, 0.3f, 0.7f); // Dark purple
                    break;
                default:
                    background.color = new Color(0.1f, 0.1f, 0.1f, 0.7f); // Dark gray
                    break;
            }
        }
        
        // Update player button
        if (playerButton != null)
        {
            // Only show player button for normal messages (not system messages)
            playerButton.gameObject.SetActive(messageData.type != ChatMessage.MessageType.System);
        }
    }
    
    void OnPlayerButtonClicked()
    {
        if (messageData == null) return;
        
        // In a real implementation, this would open a player profile or private chat
        Debug.Log("Player clicked: " + messageData.playerName);
        
        // Example: Create private chat with this player
        if (ChatManager.Instance != null)
        {
            ChatManager.Instance.CreatePrivateChannel(messageData.playerId, messageData.playerName);
        }
    }
    
    // Animation methods
    public void AnimateMessage()
    {
        // Add animation when message is displayed
        // Could add fade-in or slide-in effects
    }
    
    public void HighlightMessage()
    {
        // Add visual highlight for important messages
        // Could add animation or effect here
    }
}