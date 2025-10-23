using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

[System.Serializable]
public class ChatMessage
{
    public string playerId;
    public string playerName;
    public string message;
    public System.DateTime timestamp;
    public MessageType type;
    public string channelId;
    
    public enum MessageType
    {
        Normal,
        System,
        Private,
        Team,
        Global
    }
}

[System.Serializable]
public class ChatChannel
{
    public string channelId;
    public string channelName;
    public ChannelType type;
    public List<string> participants;
    public int maxParticipants;
    public bool isPrivate;
    
    public enum ChannelType
    {
        Global,
        Team,
        Private,
        Custom
    }
}

public class ChatManager : MonoBehaviour
{
    [Header("Chat Settings")]
    public bool enableChat = true;
    public int maxMessages = 100;
    public float messageLifetime = 300f; // 5 minutes
    public bool showTimestamps = true;
    public bool enableProfanityFilter = true;
    
    [Header("UI References")]
    public GameObject chatPanel;
    public InputField messageInput;
    public Transform chatContent;
    public GameObject chatMessagePrefab;
    public ScrollRect chatScrollRect;
    public Button sendButton;
    public Dropdown channelDropdown;
    
    private List<ChatMessage> chatMessages = new List<ChatMessage>();
    private List<ChatChannel> chatChannels = new List<ChatChannel>();
    private ChatChannel currentChannel;
    private string localPlayerId;
    private string localPlayerName;
    
    public static ChatManager Instance;
    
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
        localPlayerId = SystemInfo.deviceUniqueIdentifier;
        localPlayerName = PlayerPrefs.GetString(GameConstants.PP_PLAYER_NAME, "Player");
        
        CreateDefaultChannels();
        SetupUI();
    }
    
    void CreateDefaultChannels()
    {
        // Global channel
        ChatChannel globalChannel = new ChatChannel
        {
            channelId = "global",
            channelName = "Global",
            type = ChatChannel.ChannelType.Global,
            participants = new List<string>(),
            maxParticipants = 1000,
            isPrivate = false
        };
        chatChannels.Add(globalChannel);
        currentChannel = globalChannel;
        
        // Team channel (if in team)
        ChatChannel teamChannel = new ChatChannel
        {
            channelId = "team",
            channelName = "Team",
            type = ChatChannel.ChannelType.Team,
            participants = new List<string> { localPlayerId },
            maxParticipants = 8,
            isPrivate = false
        };
        chatChannels.Add(teamChannel);
    }
    
    void SetupUI()
    {
        // Setup input field
        if (messageInput != null)
        {
            messageInput.onEndEdit.AddListener(OnMessageInputEndEdit);
        }
        
        // Setup send button
        if (sendButton != null)
        {
            sendButton.onClick.AddListener(SendMessage);
        }
        
        // Setup channel dropdown
        if (channelDropdown != null)
        {
            List<string> channelNames = new List<string>();
            foreach (ChatChannel channel in chatChannels)
            {
                channelNames.Add(channel.channelName);
            }
            channelDropdown.ClearOptions();
            channelDropdown.AddOptions(channelNames);
            channelDropdown.onValueChanged.AddListener(OnChannelChanged);
        }
    }
    
    public void SendMessage()
    {
        if (!enableChat || messageInput == null || string.IsNullOrEmpty(messageInput.text)) return;
        
        string messageText = messageInput.text.Trim();
        if (string.IsNullOrEmpty(messageText)) return;
        
        // Filter profanity if enabled
        if (enableProfanityFilter)
        {
            messageText = FilterProfanity(messageText);
        }
        
        // Create chat message
        ChatMessage message = new ChatMessage
        {
            playerId = localPlayerId,
            playerName = localPlayerName,
            message = messageText,
            timestamp = System.DateTime.Now,
            type = GetMessageTypeForChannel(currentChannel),
            channelId = currentChannel.channelId
        };
        
        // Add to chat history
        AddMessage(message);
        
        // Clear input
        messageInput.text = "";
        
        // In a real implementation, this would send the message to the server
        Debug.Log("Message sent: " + messageText);
    }
    
    void OnMessageInputEndEdit(string text)
    {
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            SendMessage();
        }
    }
    
    void OnChannelChanged(int index)
    {
        if (index >= 0 && index < chatChannels.Count)
        {
            currentChannel = chatChannels[index];
            RefreshChatDisplay();
        }
    }
    
    ChatMessage.MessageType GetMessageTypeForChannel(ChatChannel channel)
    {
        switch (channel.type)
        {
            case ChatChannel.ChannelType.Global:
                return ChatMessage.MessageType.Global;
            case ChatChannel.ChannelType.Team:
                return ChatMessage.MessageType.Team;
            case ChatChannel.ChannelType.Private:
                return ChatMessage.MessageType.Private;
            default:
                return ChatMessage.MessageType.Normal;
        }
    }
    
    public void AddMessage(ChatMessage message)
    {
        // Add to message list
        chatMessages.Add(message);
        
        // Limit message history
        if (chatMessages.Count > maxMessages)
        {
            chatMessages.RemoveAt(0);
        }
        
        // Display message if it's for the current channel
        if (message.channelId == currentChannel.channelId || message.type == ChatMessage.MessageType.Global)
        {
            DisplayMessage(message);
        }
        
        // Send analytics for chat messages
        if (AnalyticsManager.Instance != null && message.playerId == localPlayerId)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                {"channel", message.channelId},
                {"message_length", message.message.Length}
            };
            AnalyticsManager.Instance.SendEvent("chat_message_sent", parameters);
        }
    }
    
    void DisplayMessage(ChatMessage message)
    {
        if (chatContent == null || chatMessagePrefab == null) return;
        
        // Create message UI
        GameObject messageObject = Instantiate(chatMessagePrefab, chatContent);
        ChatMessageUI messageUI = messageObject.GetComponent<ChatMessageUI>();
        
        if (messageUI != null)
        {
            messageUI.Initialize(message);
        }
        
        // Scroll to bottom
        Canvas.ForceUpdateCanvases();
        if (chatScrollRect != null)
        {
            chatScrollRect.verticalNormalizedPosition = 0f;
        }
    }
    
    void RefreshChatDisplay()
    {
        // Clear existing messages
        foreach (Transform child in chatContent)
        {
            Destroy(child.gameObject);
        }
        
        // Display messages for current channel
        foreach (ChatMessage message in chatMessages)
        {
            if (message.channelId == currentChannel.channelId || message.type == ChatMessage.MessageType.Global)
            {
                DisplayMessage(message);
            }
        }
    }
    
    string FilterProfanity(string message)
    {
        // Simple profanity filter - in a real implementation, you'd use a more comprehensive system
        string[] profanityWords = { "badword1", "badword2", "badword3" };
        
        string filteredMessage = message;
        foreach (string word in profanityWords)
        {
            filteredMessage = filteredMessage.Replace(word, "***");
        }
        
        return filteredMessage;
    }
    
    public void ShowChatPanel()
    {
        if (chatPanel != null)
        {
            chatPanel.SetActive(true);
            RefreshChatDisplay();
        }
    }
    
    public void HideChatPanel()
    {
        if (chatPanel != null)
        {
            chatPanel.SetActive(false);
        }
    }
    
    public void ToggleChatPanel()
    {
        if (chatPanel != null)
        {
            chatPanel.SetActive(!chatPanel.activeSelf);
            if (chatPanel.activeSelf)
            {
                RefreshChatDisplay();
            }
        }
    }
    
    // Channel management
    public void CreatePrivateChannel(string targetPlayerId, string targetPlayerName)
    {
        string channelId = "private_" + localPlayerId + "_" + targetPlayerId;
        
        // Check if channel already exists
        ChatChannel existingChannel = chatChannels.Find(c => c.channelId == channelId);
        if (existingChannel != null)
        {
            currentChannel = existingChannel;
            if (channelDropdown != null)
            {
                int index = chatChannels.IndexOf(existingChannel);
                channelDropdown.value = index;
            }
            return;
        }
        
        // Create new private channel
        ChatChannel privateChannel = new ChatChannel
        {
            channelId = channelId,
            channelName = "Private: " + targetPlayerName,
            type = ChatChannel.ChannelType.Private,
            participants = new List<string> { localPlayerId, targetPlayerId },
            maxParticipants = 2,
            isPrivate = true
        };
        
        chatChannels.Add(privateChannel);
        currentChannel = privateChannel;
        
        // Update dropdown
        if (channelDropdown != null)
        {
            channelDropdown.options.Add(new Dropdown.OptionData(privateChannel.channelName));
            channelDropdown.value = chatChannels.Count - 1;
        }
        
        if (NotificationManager.Instance != null)
        {
            NotificationManager.Instance.ShowInfo("Chat", 
                "Private channel created with " + targetPlayerName);
        }
    }
    
    // System messages
    public void AddSystemMessage(string message)
    {
        ChatMessage systemMessage = new ChatMessage
        {
            playerId = "system",
            playerName = "System",
            message = message,
            timestamp = System.DateTime.Now,
            type = ChatMessage.MessageType.System,
            channelId = "system"
        };
        
        AddMessage(systemMessage);
    }
    
    // Getter methods
    public List<ChatMessage> GetChatMessages()
    {
        return new List<ChatMessage>(chatMessages);
    }
    
    public List<ChatChannel> GetChatChannels()
    {
        return new List<ChatChannel>(chatChannels);
    }
    
    public ChatChannel GetCurrentChannel()
    {
        return currentChannel;
    }
    
    public bool IsChatEnabled()
    {
        return enableChat;
    }
    
    public void SetChatEnabled(bool enabled)
    {
        enableChat = enabled;
    }
}