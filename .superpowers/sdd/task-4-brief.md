# Task 4: MainMenuController.cs

## Context
Unity 6 project at C:/Users/FIIrm/Handon2D. UI Toolkit main menu.
- Task 1 created `SaveSystem.cs` (static PlayerPrefs helper)
- Task 2 created `Assets/UI/MainMenu.uss`
- Task 3 created `Assets/UI/MainMenu.uxml` with named elements

This task creates the MonoBehaviour that wires everything together.

## File to Create
`Assets/Scripts/MainMenuController.cs`

## SaveSystem Interface (from Task 1)
```csharp
SaveSystem.HasSave()              // bool
SaveSystem.GetChapter()           // int — scene index to load
SaveSystem.ClearSave()            // void
SaveSystem.GetMusicVol()          // float
SaveSystem.SetMusicVol(float v)   // void
SaveSystem.GetSFXVol()            // float
SaveSystem.SetSFXVol(float v)     // void
```

## UXML Named Elements (from Task 3)
- `#main-panel` — VisualElement
- `#btn-continue`, `#btn-newgame`, `#btn-setting`, `#btn-exit` — Button
- `#settings-panel` — VisualElement
- `#slider-music`, `#slider-sfx` — Slider
- `#label-music-val`, `#label-sfx-val` — Label
- `#btn-back` — Button
- `#confirm-overlay` — VisualElement
- `#btn-confirm-yes`, `#btn-confirm-no` — Button

## Required Implementation

```csharp
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    VisualElement _mainPanel;
    VisualElement _settingsPanel;
    VisualElement _confirmOverlay;

    Button _btnContinue;

    Slider _sliderMusic;
    Label  _labelMusicVal;
    Slider _sliderSFX;
    Label  _labelSFXVal;

    void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        _mainPanel      = root.Q("main-panel");
        _settingsPanel  = root.Q("settings-panel");
        _confirmOverlay = root.Q("confirm-overlay");

        _btnContinue = root.Q<Button>("btn-continue");
        root.Q<Button>("btn-newgame").clicked  += OnNewGame;
        root.Q<Button>("btn-setting").clicked  += OnSetting;
        root.Q<Button>("btn-exit").clicked     += OnExit;
        _btnContinue.clicked                   += OnContinue;

        _btnContinue.SetEnabled(SaveSystem.HasSave());

        _sliderMusic    = root.Q<Slider>("slider-music");
        _labelMusicVal  = root.Q<Label>("label-music-val");
        _sliderSFX      = root.Q<Slider>("slider-sfx");
        _labelSFXVal    = root.Q<Label>("label-sfx-val");
        root.Q<Button>("btn-back").clicked     += ShowMain;

        _sliderMusic.value = SaveSystem.GetMusicVol();
        _sliderSFX.value   = SaveSystem.GetSFXVol();
        UpdateVolumeLabels();

        _sliderMusic.RegisterValueChangedCallback(e => {
            SaveSystem.SetMusicVol(e.newValue);
            AudioListener.volume = e.newValue;
            _labelMusicVal.text  = Mathf.RoundToInt(e.newValue * 100) + "%";
        });
        _sliderSFX.RegisterValueChangedCallback(e => {
            SaveSystem.SetSFXVol(e.newValue);
            _labelSFXVal.text = Mathf.RoundToInt(e.newValue * 100) + "%";
        });

        root.Q<Button>("btn-confirm-yes").clicked += OnConfirmYes;
        root.Q<Button>("btn-confirm-no").clicked  += ShowMain;

        AudioListener.volume = SaveSystem.GetMusicVol();
    }

    void ShowMain()
    {
        _mainPanel.AddToClassList("panel-visible");
        _settingsPanel.RemoveFromClassList("panel-visible");
        _confirmOverlay.RemoveFromClassList("panel-visible");
    }

    void ShowSettings()
    {
        _mainPanel.RemoveFromClassList("panel-visible");
        _settingsPanel.AddToClassList("panel-visible");
        _confirmOverlay.RemoveFromClassList("panel-visible");
    }

    void ShowConfirm()
    {
        _confirmOverlay.AddToClassList("panel-visible");
    }

    void OnContinue() => SceneManager.LoadScene(SaveSystem.GetChapter());
    void OnNewGame()  => ShowConfirm();
    void OnSetting()  => ShowSettings();
    void OnExit()     => Application.Quit();

    void OnConfirmYes()
    {
        SaveSystem.ClearSave();
        SceneManager.LoadScene(1);
    }

    void UpdateVolumeLabels()
    {
        _labelMusicVal.text = Mathf.RoundToInt(_sliderMusic.value * 100) + "%";
        _labelSFXVal.text   = Mathf.RoundToInt(_sliderSFX.value  * 100) + "%";
    }
}
```

## Global Constraints
- UI Toolkit only (no uGUI Canvas)
- Uses `SaveSystem` from Task 1 — exact method names as listed above
- Queries UXML elements by exact names from Task 3
- `Continue` button disabled when `SaveSystem.HasSave()` is false
- Panel switching via `AddToClassList("panel-visible")` / `RemoveFromClassList("panel-visible")`
- `AudioListener.volume` set to music vol on load and on slider change

## Steps
1. Write `Assets/Scripts/MainMenuController.cs` with the exact code above
2. Check Unity console for compile errors via Unity MCP `read_console`
3. Commit: `git -C "C:/Users/FIIrm/Handon2D" add Assets/Scripts/MainMenuController.cs && git -C "C:/Users/FIIrm/Handon2D" commit -m "feat: add MainMenuController — panel switching + save integration"`

## Report File
Write your report to: `C:/Users/FIIrm/Handon2D/.superpowers/sdd/task-4-report.md`

## Report Contract
Include: status (DONE/BLOCKED/NEEDS_CONTEXT), commit SHA, one-line summary, any concerns.
