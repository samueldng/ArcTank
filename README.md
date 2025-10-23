# ArcTank - Legends

A modern artillery game inspired by DDTank with slingshot mechanics.

## Overview

ArcTank - Legends is a turn-based artillery game that combines strategic gameplay with intuitive slingshot controls. Players aim and fire projectiles at opponents across destructible terrain, using wind and gravity to their advantage.

## Features

- **Slingshot Controls**: Intuitive drag-and-release aiming system
- **Destructible Terrain**: Environment changes with each explosion
- **Turn-Based Combat**: Strategic gameplay with time limits
- **Weapon Variety**: Multiple weapons with unique properties
- **Progression System**: Earn items and customize your tank
- **Multiplayer**: Compete against players online
- **Cosmetic Customization**: Personalize your tank with skins

## Technical Stack

- **Game Engine**: Unity 6 LTS (C#)
- **Networking**: Photon Fusion or Nakama
- **Backend**: PlayFab (economy) + Firebase (authentication)
- **Database**: PlayFab CloudScript + Firestore
- **Build Tools**: Gradle (Android), Xcode (iOS)

## Project Structure

For a detailed overview of the project structure, see [Project Structure](Assets/Documentation/ProjectStructure.md).

```
Assets/
├── Art/                 # Visual assets
├── Audio/               # Sound files
├── Documentation/       # Design documents
├── Prefabs/             # Reusable objects
├── Scenes/              # Game scenes
├── Scripts/             # C# source code
└── UI/                  # User interface
```

## Core Scripts

- [SlingshotController.cs](Assets/Scripts/SlingshotController.cs) - Aiming and firing mechanics
- [Projectile.cs](Assets/Scripts/Projectile.cs) - Physics and explosion effects
- [PlayerTurnManager.cs](Assets/Scripts/PlayerTurnManager.cs) - Turn-based gameplay
- [ItemSystem.cs](Assets/Scripts/ItemSystem.cs) - Inventory and items
- [EconomyManager.cs](Assets/Scripts/EconomyManager.cs) - Virtual currencies
- [NetworkManager.cs](Assets/Scripts/NetworkManager.cs) - Online multiplayer

## Complete System Implementation

We have implemented a comprehensive set of over 70 systems covering all aspects of game development. For a complete overview, see [Complete System Overview](Assets/Documentation/CompleteSystemOverview.md).

### Major System Categories:

1. **Core Gameplay Systems** - Slingshot mechanics, projectiles, turn management
2. **Progression Systems** - Items, economy, achievements, statistics
3. **User Interface Systems** - UI management, health bars, notifications
4. **Game Management Systems** - Game state, scene transitions, events
5. **Technical Infrastructure** - Networking, audio, object pooling, configuration
6. **Social Systems** - Friends, leaderboards, chat, sharing
7. **Monetization Systems** - Daily rewards, season passes, store
8. **Content Management** - DLC, mods, tournaments, matchmaking
9. **Quality of Life Systems** - Camera effects, particle systems, performance
10. **Utility Systems** - Analytics, anti-cheat, cloud saves, localization

## Getting Started

1. Clone this repository
2. Open with Unity 6 LTS
3. Import required packages (Photon/Nakama, PlayFab, Firebase)
4. Open Scenes/MainMenu.unity
5. Press Play

## Documentation

- [Game Design Document](Assets/Documentation/GameDesign.md)
- [Setup Guide](Assets/Documentation/SetupGuide.md)
- [Technical Specification](Assets/Documentation/GDD.md)
- [Project Structure](Assets/Documentation/ProjectStructure.md)
- [Complete System Overview](Assets/Documentation/CompleteSystemOverview.md)

## Development Status

This is a work-in-progress project. The following systems are implemented:

- [x] Basic slingshot mechanics
- [x] Projectile physics
- [x] Turn management
- [x] Item system
- [x] Economy system
- [x] UI framework
- [x] Configuration system
- [x] Save system
- [x] Achievement system
- [x] Statistics tracking
- [x] Network integration framework
- [x] Backend services framework
- [x] Audio implementation framework
- [x] Comprehensive game systems (70+ systems)
- [ ] Art assets
- [ ] Scene creation
- [ ] Prefab creation
- [ ] Polish and balance
- [ ] Testing and optimization

## Contributing

1. Fork the repository
2. Create a feature branch
3. Commit your changes
4. Push to the branch
5. Create a pull request

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.