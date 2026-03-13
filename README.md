# Unity Project: Target Pursuer

A simple Unity game prototype demonstrating a basic pursuit mechanic, event-driven architecture, and UI management.

## Project Overview

In this project, a **Player** entity is automatically moved toward a **Target (Enemy)** over a fixed duration. Once the player reaches the target:
1. The **Score** is incremented.
2. Both the Player and the Target are **respawned** at random, valid positions within a defined radius.
3. The cycle repeats.

The project emphasizes a clean, decoupled architecture using a static `EventHandler` to communicate between the core game logic, player movement, and UI.

## Key Features

- **Automated Movement**: Smooth linear interpolation (Lerp) from the player's start position to the target.
- **Event-Driven Architecture**: Uses a static `EventHandler` class with `Action` delegates to reduce direct dependencies between scripts.
- **Dynamic Spawning**: Randomized spawning of entities with a minimum distance check to ensure they don't spawn too close to each other.
- **UI Management**: Real-time updates for movement timer and cumulative score using TextMeshPro.

## Project Structure

The core logic is located in `Assets/Scripts/`:

- **`GameManager.cs`**: 
  - Manages the lifecycle of game entities (Player and Enemy).
  - Handles random spawning and respawning logic.
  - Updates and notifies the score via events.
- **`PlayerHandler.cs`**: 
  - Listens for movement commands.
  - Controls the player's movement over time using a Coroutine.
  - Triggers the respawn event upon reaching the destination.
- **`UIManager.cs`**: 
  - Listens for timer and score updates.
  - Displays game stats using `TextMeshPro`.
- **`EventHandler.cs`**: 
  - Contains static actions (`UpdateTimer`, `StartMove`, `RespawnEntities`, `UpdateScore`) that serve as the communication backbone of the game.

## Requirements

- **Unity**: 6000.3.10f1 or higher
- **Scripting Backend**: .NET 4.7.1
- **C# Version**: 9.0

## Setup Instructions

1. **Clone the repository** or copy the project files into your Unity project directory.
2. **Open the project** in Unity 6000.3.10f1.
3. **Configure the Scene**:
   - Create a `GameManager` GameObject and attach the `GameManager` script.
   - Assign a `Player` prefab (with `PlayerHandler`) and an `Enemy` prefab to the `GameManager` inspector fields.
   - Create a Canvas with two `TextMeshPro - Text` elements for Timer and Score.
   - Attach the `UIManager` script to a GameObject and link the text references.
4. **Play**: Press the Play button in the Unity Editor to start the simulation.

## License

This project is provided for educational and demonstration purposes.
