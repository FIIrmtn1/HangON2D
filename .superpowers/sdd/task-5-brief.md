# Task 5: MainMenu Scene Wiring + Build Settings

## Context
Unity 6 project at C:/Users/FIIrm/Handon2D. All scripts and UI assets are ready:
- `Assets/Scripts/SaveSystem.cs` — PlayerPrefs helper
- `Assets/Scripts/MainMenuController.cs` — MonoBehaviour controller
- `Assets/UI/MainMenu.uxml` — 3-panel layout
- `Assets/UI/MainMenu.uss` — visual styles
- `Assets/UI/HUD_PanelSettings.asset` — existing PanelSettings to reuse

This task creates the MainMenu scene and wires everything together using Unity MCP tools.

## Steps

### 1. Create MainMenu scene
Use `manage_scene` action=`create` with name=`MainMenu`, path=`Assets/Scenes/MainMenu.unity`.

### 2. Add UIDocument GameObject
Use `manage_gameobject` action=`create` with name=`MainMenu` in the scene.
Then use `manage_components` action=`add` to add `UnityEngine.UIElements.UIDocument` to it.
Then use `manage_components` action=`modify` to set:
- `sourceAsset` = `Assets/UI/MainMenu.uxml`
- `panelSettings` = `Assets/UI/HUD_PanelSettings.asset`

### 3. Add MainMenuController component
Use `manage_components` action=`add` to add `MainMenuController` to the `MainMenu` GameObject.

### 4. Add Camera
Use `manage_gameobject` action=`create` with name=`Main Camera`.
Use `manage_components` action=`add` to add `UnityEngine.Camera`.

### 5. Save the scene
Use `manage_scene` action=`save`.

### 6. Add to Build Settings
Use `manage_build` action=`scenes` to add `Assets/Scenes/MainMenu.unity` at index 0 and ensure `Assets/Scenes/Proto_Bedroom.unity` is at index 1.

### 7. Check console for errors
Use `read_console` to verify no errors after scene setup.

### 8. Save scene again and commit
Use `manage_scene` action=`save`.
Then commit:
```
git -C "C:/Users/FIIrm/Handon2D" add Assets/Scenes/MainMenu.unity Assets/Scenes/MainMenu.unity.meta
git -C "C:/Users/FIIrm/Handon2D" commit -m "feat: add MainMenu scene, wire UIDocument + MainMenuController"
```

## Global Constraints
- Scene saved at `Assets/Scenes/MainMenu.unity`
- Build index 0 = MainMenu, build index 1 = Proto_Bedroom
- UIDocument source = `Assets/UI/MainMenu.uxml`
- UIDocument panelSettings = `Assets/UI/HUD_PanelSettings.asset`
- MainMenuController component on the same GameObject as UIDocument
- Camera present in the scene

## Report File
Write your report to: `C:/Users/FIIrm/Handon2D/.superpowers/sdd/task-5-report.md`

## Report Contract
Include: status (DONE/BLOCKED/NEEDS_CONTEXT), commit SHA, one-line summary, any concerns.
