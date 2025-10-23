# ArcTank - Legends Setup Guide

## Project Overview

ArcTank - Legends is a modern artillery game inspired by DDTank with slingshot mechanics. This document explains how to set up the development environment and understand the project structure.

## Project Structure

```
ArcTank/
├── Assets/
│   ├── Art/                 # All visual assets (sprites, textures, models)
│   ├── Audio/               # Sound effects and music
│   ├── Documentation/       # Project documentation and guides
│   ├── Prefabs/             # Reusable GameObject prefabs
│   ├── Scenes/              # Unity scenes (.unity files)
│   ├── Scripts/             # C# scripts
│   └── UI/                  # User interface elements
├── Packages/                # Unity package manifest
├── ProjectSettings/         # Unity project settings
└── README.md                # Project overview
```

## Required Software

1. **Unity 6 LTS** - Game engine
2. **Visual Studio** or **Visual Studio Code** - Code editor
3. **Git** - Version control (optional but recommended)

## Setup Instructions

### 1. Unity Installation

1. Download and install Unity Hub from [unity.com](https://unity.com/)
2. Through Unity Hub, install Unity 6 LTS version
3. Create a new 2D project in Unity

### 2. Project Import

1. Clone or download this repository
2. Open Unity Hub
3. Click "Add" and select the project folder
4. Open the project in Unity

### 3. Package Dependencies

The project uses several third-party packages:

- **Photon Fusion** or **Nakama** for networking
- **PlayFab SDK** for backend services
- **Firebase Unity SDK** for authentication

To install these packages:

1. Open the Unity Package Manager (Window → Package Manager)
2. Click the "+" button and select "Add package from git URL"
3. Enter the repository URLs for each package

### 4. Scene Setup

The project includes several key scenes:

- **MainMenu** - Main menu interface
- **BattleScene** - Core gameplay scene
- **InventoryScene** - Item management
- **StoreScene** - In-game store

To open a scene:
1. Navigate to Assets/Scenes
2. Double-click on the desired scene file

## Core Systems

### Slingshot Mechanics

The [SlingshotController.cs](../Scripts/SlingshotController.cs) handles the core slingshot mechanics:
- Drag and release input
- Trajectory prediction
- Force calculation

### Projectile System

The [Projectile.cs](../Scripts/Projectile.cs) script manages:
- Physics-based movement
- Explosion effects
- Damage application

### Turn Management

The [PlayerTurnManager.cs](../Scripts/PlayerTurnManager.cs) controls:
- Turn-based gameplay
- Time limits
- Player switching

### Item System

The [ItemSystem.cs](../Scripts/ItemSystem.cs) handles:
- Item database
- Player inventory
- Rarity system

### Economy System

The [EconomyManager.cs](../Scripts/EconomyManager.cs) manages:
- Virtual currencies (gold, gems)
- Shop transactions
- Reward distribution

## Development Guidelines

### Code Standards

1. Use meaningful variable and function names
2. Comment complex logic
3. Follow C# naming conventions
4. Keep functions focused on single responsibilities

### Git Workflow

1. Create feature branches for new functionality
2. Commit frequently with descriptive messages
3. Pull latest changes before pushing
4. Create pull requests for code review

### Testing

1. Test all new features locally before committing
2. Verify cross-platform compatibility
3. Check performance on target devices

## Building the Game

### Android Build

1. Go to File → Build Settings
2. Select Android platform
3. Configure player settings
4. Click "Build and Run"

### iOS Build

1. Go to File → Build Settings
2. Select iOS platform
3. Configure player settings
4. Click "Build" (Xcode project will be generated)

## Troubleshooting

### Common Issues

1. **Missing references**: Ensure all package dependencies are installed
2. **Compilation errors**: Check Unity console for specific error messages
3. **Performance issues**: Profile using Unity Profiler

### Support

For issues not covered in this guide, please:
1. Check the Unity documentation
2. Review the project's issue tracker
3. Contact the development team

## Next Steps

1. Familiarize yourself with the core scripts
2. Run the existing scenes to understand gameplay flow
3. Begin implementing new features using the established patterns