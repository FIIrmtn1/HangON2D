# Hang ON the Line

A 2D top-down stealth puzzle game built in Unity 6 — NSC competition entry.

## About

You play as **Bendy**, a small character navigating a dangerous bedroom while avoiding an enemy patrol. Use grapple hooks, snap dashes, and quiet hangs to slip past enemies undetected.

- **Genre:** 2D top-down stealth puzzle
- **Engine:** Unity 6 (6000.0.47f1 / 6000.4.8f1)
- **Render Pipeline:** Universal Render Pipeline (URP) 2D
- **Platform:** PC (Windows)

## Screenshots

![Bedroom Scene](Assets/Screenshots/bedroom_rebuild_check.png)

## Getting Started

### Requirements

- Unity 6 LTS (`6000.0.47f1` or `6000.4.8f1`) — [Download Unity Hub](https://unity.com/download)
- Universal Render Pipeline (URP) — included via Package Manager

### Setup

1. Clone the repository:
   ```
   git clone https://github.com/FIIrmtn1/HangON2D.git
   ```
2. Open **Unity Hub** → **Add project from disk** → select the cloned folder.
3. Open the project in Unity 6.
4. In the **Project** window, open `Assets/Scenes/MainMenu.unity` to start from the main menu, or `Assets/Scenes/Proto_Bedroom.unity` for the prototype level.
5. Press **Play**.

### Controls

| Action | Key |
|--------|-----|
| Move | WASD / Arrow keys |
| Grapple | (assigned in InputActions) |
| Snap Dash | (assigned in InputActions) |

> Refer to `Assets/InputSystem_Actions.inputactions` for the full control scheme.

## Project Structure

```
Assets/
  Scenes/         — MainMenu + Proto_Bedroom prototype scenes
  Scripts/        — GameManager, PlayerController, EnemyFSM, SaveSystem, etc.
  Sprites/        — All 2D art assets
  UI/             — UI Toolkit UXML/USS files (Main Menu, HUD)
  Settings/       — URP renderer & pipeline settings
```

## Save System

Progress is stored via `PlayerPrefs` (no external files). The `SaveSystem` static class manages chapter progress and audio volume.

## License

All rights reserved — NSC competition submission.
