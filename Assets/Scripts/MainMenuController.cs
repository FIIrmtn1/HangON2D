using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    VisualElement _mainPanel;
    VisualElement _settingsPanel;
    VisualElement _confirmOverlay;

    Button _btnContinue;
    Button _btnNewGame;
    Button _btnSetting;
    Button _btnExit;
    Button _btnBack;
    Button _btnConfirmYes;
    Button _btnConfirmNo;

    Slider _sliderMusic;
    Label  _labelMusicVal;
    Slider _sliderSFX;
    Label  _labelSFXVal;

    EventCallback<ChangeEvent<float>> _onMusicChanged;
    EventCallback<ChangeEvent<float>> _onSFXChanged;

    void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        _mainPanel      = root.Q("main-panel");
        _settingsPanel  = root.Q("settings-panel");
        _confirmOverlay = root.Q("confirm-overlay");

        _btnContinue   = root.Q<Button>("btn-continue");
        _btnNewGame    = root.Q<Button>("btn-newgame");
        _btnSetting    = root.Q<Button>("btn-setting");
        _btnExit       = root.Q<Button>("btn-exit");
        _btnBack       = root.Q<Button>("btn-back");
        _btnConfirmYes = root.Q<Button>("btn-confirm-yes");
        _btnConfirmNo  = root.Q<Button>("btn-confirm-no");

        _btnContinue.clicked   += OnContinue;
        _btnNewGame.clicked    += OnNewGame;
        _btnSetting.clicked    += OnSetting;
        _btnExit.clicked       += OnExit;
        _btnBack.clicked       += ShowMain;
        _btnConfirmYes.clicked += OnConfirmYes;
        _btnConfirmNo.clicked  += ShowMain;

        _btnContinue.SetEnabled(SaveSystem.HasSave());

        _sliderMusic   = root.Q<Slider>("slider-music");
        _labelMusicVal = root.Q<Label>("label-music-val");
        _sliderSFX     = root.Q<Slider>("slider-sfx");
        _labelSFXVal   = root.Q<Label>("label-sfx-val");

        _sliderMusic.value = SaveSystem.GetMusicVol();
        _sliderSFX.value   = SaveSystem.GetSFXVol();
        UpdateVolumeLabels();

        _onMusicChanged = e => {
            SaveSystem.SetMusicVol(e.newValue);
            AudioListener.volume = e.newValue;
            _labelMusicVal.text  = Mathf.RoundToInt(e.newValue * 100) + "%";
        };
        _onSFXChanged = e => {
            SaveSystem.SetSFXVol(e.newValue);
            _labelSFXVal.text = Mathf.RoundToInt(e.newValue * 100) + "%";
        };

        _sliderMusic.RegisterValueChangedCallback(_onMusicChanged);
        _sliderSFX.RegisterValueChangedCallback(_onSFXChanged);

        AudioListener.volume = SaveSystem.GetMusicVol();
    }

    void OnDisable()
    {
        if (_btnContinue   != null) _btnContinue.clicked   -= OnContinue;
        if (_btnNewGame    != null) _btnNewGame.clicked    -= OnNewGame;
        if (_btnSetting    != null) _btnSetting.clicked    -= OnSetting;
        if (_btnExit       != null) _btnExit.clicked       -= OnExit;
        if (_btnBack       != null) _btnBack.clicked       -= ShowMain;
        if (_btnConfirmYes != null) _btnConfirmYes.clicked -= OnConfirmYes;
        if (_btnConfirmNo  != null) _btnConfirmNo.clicked  -= ShowMain;

        if (_sliderMusic != null && _onMusicChanged != null)
            _sliderMusic.UnregisterValueChangedCallback(_onMusicChanged);
        if (_sliderSFX != null && _onSFXChanged != null)
            _sliderSFX.UnregisterValueChangedCallback(_onSFXChanged);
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
