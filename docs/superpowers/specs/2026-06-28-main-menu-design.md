# Main Menu UI — Design Spec
**Date:** 2026-06-28  
**Project:** Hang ON the Line (Handon2D)  
**Tech:** Unity 6 · UI Toolkit (UXML/USS)

---

## 1. Scope

Create a `MainMenu` scene with three panels (Main, Settings, Confirm New Game) matching the reference image visual style. No chapter-select screen — chapters unlock linearly and are driven by save data.

---

## 2. Scene & File Structure

### New scene
`Assets/Scenes/MainMenu.unity` — added to Build Settings at index 0.  
`Assets/Scenes/Proto_Bedroom.unity` — remains at index 1 (Chapter 1).

### New UI files
```
Assets/UI/MainMenu.uxml
Assets/UI/MainMenu.uss
```

### New scripts
```
Assets/Scripts/MainMenuController.cs
Assets/Scripts/SaveSystem.cs
```

---

## 3. Panel Architecture

One `UIDocument` in the scene. Three child panels; only one is `display: flex` at a time.

| Panel name | Shown when |
|---|---|
| `main-panel` | On scene load / Back from Settings |
| `settings-panel` | User clicks Setting |
| `confirm-panel` | User clicks New Game |

`MainMenuController.cs` holds references to all three panels and exposes methods: `ShowMain()`, `ShowSettings()`, `ShowConfirm()`.

---

## 4. Visual Style

Matches the reference image (rooftop / sky theme):

| Element | Style |
|---|---|
| Background | Linear gradient top→bottom: `#87CEEB` → `#B0D4E8` (sky blue) |
| Title "Hang ON\nthe line" | White, bold, 72px, top-left, `font-style: italic` |
| Menu buttons | `border-radius: 24px`, `background: rgba(59,100,163,0.85)`, white text 28px, width 280px |
| Button hover | `background: rgba(80,130,200,0.95)` |
| Button disabled (Continue) | `opacity: 0.4`, `cursor: arrow` |
| Settings container | Same blue style, width 400px, centered |
| Confirm popup | Dark overlay `rgba(0,0,0,0.6)` + centered white card |

---

## 5. Main Panel Layout

Left column (top-left quadrant):
- Title label: `"Hang ON\nthe line"`
- Button: **Continue** (disabled if no save)
- Button: **New Game**
- Button: **Setting**
- Button: **Exit**

Right side: empty (placeholder for future character art sprite).

---

## 6. Settings Panel

Header: `"Setting"` (same title style)  
Contents:
- Music Volume — `Slider` 0–1, label shows `%` value
- SFX Volume — `Slider` 0–1, label shows `%` value
- Back button → `ShowMain()`

Volumes applied immediately on change via `AudioListener.volume` (music) and a static `SFXVolume` float read by sound-playing code.

---

## 7. Confirm New Game Panel

Overlay on top of main panel.  
Text: `"Start a new game?\nYour current save will be erased."`  
- **Yes** → `SaveSystem.ClearSave()` → `SceneManager.LoadScene(1)`
- **No** → `ShowMain()`

---

## 8. Save System (`SaveSystem.cs`)

Uses `PlayerPrefs`. Static class, no MonoBehaviour.

| Key | Type | Default | Meaning |
|---|---|---|---|
| `chapter_reached` | int | 0 | Highest scene index reached (0 = no save) |
| `music_vol` | float | 1.0 | Music volume |
| `sfx_vol` | float | 1.0 | SFX volume |

Key methods:
- `SaveSystem.HasSave()` → `chapter_reached > 0`
- `SaveSystem.GetChapter()` → int
- `SaveSystem.SaveChapter(int index)`
- `SaveSystem.ClearSave()`
- `SaveSystem.GetMusicVol()` / `SetMusicVol(float)`
- `SaveSystem.GetSFXVol()` / `SetSFXVol(float)`

---

## 9. Button Logic Summary

| Button | Action |
|---|---|
| Continue | If `HasSave()` → `LoadScene(GetChapter())`. Else disabled. |
| New Game | `ShowConfirm()` |
| Setting | `ShowSettings()` |
| Exit | `Application.Quit()` |

---

## 10. Out of Scope

- Custom font import (uses Unity default bold italic)
- Background illustration / character sprite (placeholder gradient only)
- Audio system wiring beyond volume float storage
- Localization (Thai/English deferred)
