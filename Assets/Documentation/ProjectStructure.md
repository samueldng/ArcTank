# ArcTank - Legends Project Structure

## Overview

This document provides an overview of the file structure and components of the ArcTank - Legends project.

## Directory Structure

```
ArcTank/
├── Assets/
│   ├── Art/
│   ├── Audio/
│   ├── Documentation/
│   ├── Prefabs/
│   ├── Scenes/
│   ├── Scripts/
│   └── UI/
├── Packages/
├── ProjectSettings/
├── .gitignore
├── LICENSE
└── README.md
```

## Scripts

### Core Game Systems

1. **[SlingshotController.cs](../Scripts/SlingshotController.cs)**
   - Handles the slingshot aiming and firing mechanics
   - Manages trajectory prediction
   - Interfaces with WeaponManager

2. **[Projectile.cs](../Scripts/Projectile.cs)**
   - Manages projectile physics and behavior
   - Handles explosions and damage
   - Supports special effects (piercing, explosive, etc.)

3. **[PlayerTurnManager.cs](../Scripts/PlayerTurnManager.cs)**
   - Controls turn-based gameplay
   - Manages turn timing and state transitions
   - Handles win/lose conditions

4. **[PlayerController.cs](../Scripts/PlayerController.cs)**
   - Manages individual player behavior
   - Handles health and damage
   - Interfaces with turn management

5. **[WeaponManager.cs](../Scripts/WeaponManager.cs)**
   - Manages different weapon types
   - Handles weapon equipping and firing
   - Supports special weapon effects

### Game Management

6. **[GameManager.cs](../Scripts/GameManager.cs)**
   - Central game state management
   - Coordinates between different systems
   - Handles game mode selection

7. **[ProjectInitializer.cs](../Scripts/ProjectInitializer.cs)**
   - Initializes core systems at game start
   - Sets up singleton instances
   - Loads player data

8. **[GameConstants.cs](../Scripts/GameConstants.cs)**
   - Centralized game constants
   - Layer tags, scene names, PlayerPrefs keys
   - Color definitions and rarity values

9. **[GameEvents.cs](../Scripts/GameEvents.cs)**
   - Event system for decoupled communication
   - Player, combat, turn, and UI events
   - Static event triggers and listeners

### Economy and Progression

10. **[ItemSystem.cs](../Scripts/ItemSystem.cs)**
    - Manages item database and player inventory
    - Handles item rarities and types
    - Supports item addition/removal

11. **[EconomyManager.cs](../Scripts/EconomyManager.cs)**
    - Manages virtual currencies (gold, gems)
    - Handles shop transactions
    - Manages reward distribution

12. **[LootBoxSystem.cs](../Scripts/LootBoxSystem.cs)**
    - Implements loot box mechanics
    - Weighted random item selection
    - Supports multiple loot tables

13. **[AchievementSystem.cs](../Scripts/AchievementSystem.cs)**
    - Tracks player achievements
    - Manages achievement progress
    - Handles reward distribution

14. **[StatisticsManager.cs](../Scripts/StatisticsManager.cs)**
    - Tracks player statistics
    - Records match history
    - Calculates performance metrics

### User Interface

15. **[UIManager.cs](../Scripts/UIManager.cs)**
    - Central UI panel management
    - Screen transitions and visibility
    - Player info display

16. **[MainMenuController.cs](../Scripts/MainMenuController.cs)**
    - Main menu functionality
    - Game mode selection
    - Settings management

17. **[BattleUIController.cs](../Scripts/BattleUIController.cs)**
    - Battle scene UI management
    - Turn timer and wind indicators
    - Player health displays

18. **[StoreManager.cs](../Scripts/StoreManager.cs)**
    - In-game store functionality
    - Item purchasing and display
    - Currency management

19. **[StoreItemUI.cs](../Scripts/StoreItemUI.cs)**
    - Individual store item UI
    - Item display and purchase
    - Rarity coloring

20. **[HealthBar.cs](../Scripts/HealthBar.cs)**
    - Visual health bar component
    - Smooth interpolation
    - Color gradient support

21. **[NotificationManager.cs](../Scripts/NotificationManager.cs)**
    - In-game notification system
    - Multiple notification types
    - Queue management

22. **[NotificationUI.cs](../Scripts/NotificationUI.cs)**
    - Individual notification display
    - Fade animations
    - Type-based coloring

### Technical Systems

23. **[NetworkManager.cs](../Scripts/NetworkManager.cs)**
    - Network connectivity management
    - Supports Photon Fusion and Nakama
    - Room creation and joining

24. **[WindController.cs](../Scripts/WindController.cs)**
    - Dynamic wind system
    - Wind direction and strength
    - UI indicators

25. **[AudioManager.cs](../Scripts/AudioManager.cs)**
    - Audio management system
    - Music and SFX handling
    - Volume control

26. **[ObjectPooler.cs](../Scripts/ObjectPooler.cs)**
    - Object pooling for performance
    - Prefab instantiation optimization
    - Memory management

27. **[ConfigManager.cs](../Scripts/ConfigManager.cs)**
    - Game configuration management
    - Settings persistence
    - Configuration application

28. **[SaveSystem.cs](../Scripts/SaveSystem.cs)**
    - Game save/load functionality
    - Data serialization
    - File management

29. **[SceneController.cs](../Scripts/SceneController.cs)**
    - Scene transition management
    - Async loading support
    - Loading screen handling

30. **[PlayerInputHandler.cs](../Scripts/PlayerInputHandler.cs)**
    - Player input processing
    - Keyboard and touch support
    - Pause functionality

### Utility Scripts

31. **[Extensions.cs](../Scripts/Extensions.cs)**
    - Useful extension methods
    - Random selection and shuffling
    - Vector and layer utilities

## Documentation

1. **[GDD.md](GDD.md)** - Game Design Document
2. **[SetupGuide.md](SetupGuide.md)** - Development setup guide
3. **[GameDesign.md](GameDesign.md)** - Detailed game design
4. **[ProjectStructure.md](ProjectStructure.md)** - This document

## Configuration Files

1. **[manifest.json](../../Packages/manifest.json)** - Package dependencies
2. **[README.md](../../README.md)** - Project overview
3. **[LICENSE](../../LICENSE)** - MIT License
4. **[.gitignore](../../.gitignore)** - Git ignore rules

## Prefabs (To be created)

1. **PlayerTank** - Player character prefab
2. **Projectile** - Base projectile prefab
3. **UI_AimLine** - Aiming line visualization
4. **TerrainDestructible** - Destructible terrain pieces
5. **ExplosionEffect** - Visual explosion effects
6. **WeaponPrefabs** - Different weapon prefabs
7. **UIElements** - Reusable UI components

## Scenes (To be created)

1. **MainMenu** - Main menu interface
2. **BattleScene** - Core gameplay scene
3. **InventoryScene** - Item management
4. **StoreScene** - In-game store

## Assets (To be created)

1. **Art** - Sprites, textures, and visual assets
2. **Audio** - Sound effects and music tracks
3. **UI** - User interface elements

## Implementation Status

### Completed Systems
- Core game mechanics (slingshot, projectiles, turns)
- Item and economy systems
- UI framework and managers
- Configuration and save systems
- Event system
- Utility scripts

### Pending Implementation
- Art assets
- Audio implementation
- Network integration
- Scene creation
- Prefab creation
- Polish and balancing
- Testing and optimization

## Next Steps

1. Create basic art assets for prototype
2. Implement audio system with sample sounds
3. Set up network integration (Photon/Nakama)
4. Create game scenes and prefabs
5. Implement backend services (PlayFab/Firebase)
6. Polish gameplay mechanics
7. Add visual effects and animations
8. Conduct playtesting and balancing