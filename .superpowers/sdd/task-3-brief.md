# Task 3: MainMenu UXML (panel structure)

## Context
Unity 6 project at C:/Users/FIIrm/Handon2D. Adding main menu UI using UI Toolkit. Task 2 created MainMenu.uss with all visual styles. This task creates the UXML that uses those styles.

## File to Create
`Assets/UI/MainMenu.uxml`

## Requirements
Create exactly this file:

```xml
<ui:UXML xmlns:ui="UnityEngine.UIElements" editor-extension-mode="False">
    <ui:Style src="MainMenu.uss" />

    <!-- Sky background -->
    <ui:VisualElement class="bg-gradient" />

    <!-- ══ MAIN PANEL ══ -->
    <ui:VisualElement name="main-panel" class="left-panel panel-visible">
        <ui:Label text="Hang ON&#10;the line" class="title-label" />
        <ui:Button name="btn-continue" text="Continue"  class="menu-btn" />
        <ui:Button name="btn-newgame"  text="New Game"  class="menu-btn" />
        <ui:Button name="btn-setting"  text="Setting"   class="menu-btn" />
        <ui:Button name="btn-exit"     text="Exit"      class="menu-btn" />
    </ui:VisualElement>

    <!-- ══ SETTINGS PANEL ══ -->
    <ui:VisualElement name="settings-panel" class="settings-panel">
        <ui:VisualElement class="settings-card">
            <ui:Label text="Setting" class="settings-title" />

            <!-- Music volume -->
            <ui:VisualElement class="volume-row">
                <ui:Label text="Music" class="volume-label" />
                <ui:Slider name="slider-music" low-value="0" high-value="1" value="1"
                           style="flex-grow:1; margin-left:12px; margin-right:8px;" />
                <ui:Label name="label-music-val" text="100%" class="volume-value" />
            </ui:VisualElement>

            <!-- SFX volume -->
            <ui:VisualElement class="volume-row">
                <ui:Label text="SFX" class="volume-label" />
                <ui:Slider name="slider-sfx" low-value="0" high-value="1" value="1"
                           style="flex-grow:1; margin-left:12px; margin-right:8px;" />
                <ui:Label name="label-sfx-val" text="100%" class="volume-value" />
            </ui:VisualElement>

            <ui:Button name="btn-back" text="Back" class="menu-btn"
                       style="align-self:center; margin-top:24px;" />
        </ui:VisualElement>
    </ui:VisualElement>

    <!-- ══ CONFIRM NEW GAME OVERLAY ══ -->
    <ui:VisualElement name="confirm-overlay" class="confirm-overlay">
        <ui:VisualElement class="confirm-card">
            <ui:Label text="Start a new game?&#10;Your current save will be erased."
                      class="confirm-text" />
            <ui:VisualElement class="confirm-row">
                <ui:Button name="btn-confirm-yes" text="Yes" class="confirm-btn" />
                <ui:Button name="btn-confirm-no"  text="No"  class="confirm-btn" />
            </ui:VisualElement>
        </ui:VisualElement>
    </ui:VisualElement>
</ui:UXML>
```

## Named Elements (consumed by MainMenuController.cs in Task 4)
- `#main-panel` — main buttons panel
- `#btn-continue`, `#btn-newgame`, `#btn-setting`, `#btn-exit` — main buttons
- `#settings-panel` — settings panel root
- `#slider-music`, `#label-music-val` — music volume slider + value label
- `#slider-sfx`, `#label-sfx-val` — SFX volume slider + value label
- `#btn-back` — back button in settings
- `#confirm-overlay` — confirm new game overlay
- `#btn-confirm-yes`, `#btn-confirm-no` — confirm buttons

## Steps
1. Write `Assets/UI/MainMenu.uxml` with the exact content above
2. Commit: `git -C "C:/Users/FIIrm/Handon2D" add Assets/UI/MainMenu.uxml && git -C "C:/Users/FIIrm/Handon2D" commit -m "feat: add MainMenu UXML — 3-panel layout"`

## Report File
Write your report to: `C:/Users/FIIrm/Handon2D/.superpowers/sdd/task-3-report.md`

## Report Contract
Include: status (DONE/BLOCKED/NEEDS_CONTEXT), commit SHA, one-line summary, any concerns.
