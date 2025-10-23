using UnityEngine;

public static class GameConstants
{
    // Game Version
    public const string GAME_VERSION = "1.0.0";
    
    // Player Constants
    public const float PLAYER_MAX_HEALTH = 100f;
    public const float PLAYER_DEFAULT_SPEED = 5f;
    public const int PLAYER_MAX_INVENTORY_SLOTS = 50;
    
    // Combat Constants
    public const float GRAVITY_SCALE = 1f;
    public const float DEFAULT_WIND_STRENGTH = 2f;
    public const float MAX_WIND_STRENGTH = 5f;
    
    // Turn Constants
    public const float TURN_TIME_LIMIT = 30f;
    public const float PREPARATION_TIME = 5f;
    
    // Economy Constants
    public const int STARTING_GOLD = 1000;
    public const int STARTING_GEMS = 50;
    public const int WIN_REWARD_GOLD = 200;
    public const int WIN_REWARD_GEMS = 10;
    public const int PARTICIPATION_REWARD_GOLD = 50;
    
    // UI Constants
    public const float UI_ANIMATION_SPEED = 0.3f;
    public const float TOOLTIP_DELAY = 0.5f;
    
    // Physics Layers
    public const int LAYER_DEFAULT = 0;
    public const int LAYER_TRANSPARENT_FX = 1;
    public const int LAYER_IGNORE_RAYCAST = 2;
    public const int LAYER_WATER = 4;
    public const int LAYER_UI = 5;
    public const int LAYER_PLAYER = 8;
    public const int LAYER_PROJECTILE = 9;
    public const int LAYER_GROUND = 10;
    
    // Tags
    public const string TAG_PLAYER = "Player";
    public const string TAG_PROJECTILE = "Projectile";
    public const string TAG_GROUND = "Ground";
    public const string TAG_DESTRUCTIBLE = "Destructible";
    
    // Animation Parameters
    public const string ANIM_SPEED = "Speed";
    public const string ANIM_IS_GROUNDED = "IsGrounded";
    public const string ANIM_JUMP = "Jump";
    public const string ANIM_ATTACK = "Attack";
    
    // PlayerPrefs Keys
    public const string PP_PLAYER_NAME = "PlayerName";
    public const string PP_PLAYER_LEVEL = "PlayerLevel";
    public const string PP_PLAYER_XP = "PlayerXP";
    public const string PP_GOLD = "PlayerGold";
    public const string PP_GEMS = "PlayerGems";
    public const string PP_MUSIC_VOLUME = "MusicVolume";
    public const string PP_SFX_VOLUME = "SFXVolume";
    public const string PP_FULLSCREEN = "Fullscreen";
    
    // Scene Names
    public const string SCENE_MAIN_MENU = "MainMenu";
    public const string SCENE_BATTLE = "BattleScene";
    public const string SCENE_INVENTORY = "InventoryScene";
    public const string SCENE_STORE = "StoreScene";
    
    // Input Axes
    public const string INPUT_HORIZONTAL = "Horizontal";
    public const string INPUT_VERTICAL = "Vertical";
    public const string INPUT_FIRE1 = "Fire1";
    public const string INPUT_JUMP = "Jump";
    
    // Colors
    public static readonly Color COMMON_COLOR = Color.white;
    public static readonly Color RARE_COLOR = Color.blue;
    public static readonly Color EPIC_COLOR = new Color(0.6f, 0.2f, 1f); // Purple
    public static readonly Color LEGENDARY_COLOR = new Color(1f, 0.2f, 0f); // Orange
    public static readonly Color ARTIFACT_COLOR = Color.yellow;
    
    // Rarity Names
    public const string RARITY_COMMON = "Common";
    public const string RARITY_RARE = "Rare";
    public const string RARITY_EPIC = "Epic";
    public const string RARITY_LEGENDARY = "Legendary";
    public const string RARITY_ARTIFACT = "Artifact";
}