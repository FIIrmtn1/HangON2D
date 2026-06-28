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
