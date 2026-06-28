using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Drives the UI Toolkit HUD. Attach to the UIDocument GameObject.
/// Reads PlayerController2D, SnapDash2D, VisionCone2D, and GameManager each frame.
/// </summary>
[RequireComponent(typeof(UIDocument))]
public class HUD : MonoBehaviour
{
    // UI element references (resolved from UXML on Start)
    VisualElement barFill;
    Label         stateLabel;
    Label         chargeLabel;
    Label         gameOverLabel;

    // Game references
    PlayerController2D pc;
    SnapDash2D         dash;
    VisionCone2D       cone;
    GameManager        gm;

    int lastGameOverCount;
    bool flashRunning;

    void Start()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        barFill       = root.Q<VisualElement>("bar-fill");
        stateLabel    = root.Q<Label>("state-label");
        chargeLabel   = root.Q<Label>("charge-label");
        gameOverLabel = root.Q<Label>("gameover-label");

        pc   = FindAnyObjectByType<PlayerController2D>();
        dash = FindAnyObjectByType<SnapDash2D>();
        cone = FindAnyObjectByType<VisionCone2D>();
        gm   = GameManager.Instance;

        lastGameOverCount = gm != null ? gm.gameOverCount : 0;
    }

    void Update()
    {
        UpdateSuspicionBar();
        UpdateStateLabel();
        CheckGameOver();
    }

    void UpdateSuspicionBar()
    {
        if (barFill == null || cone == null) return;

        float s = Mathf.Clamp01(cone.suspicionLevel);
        barFill.style.width = Length.Percent(s * 100f);

        // Green → Yellow → Red
        Color c;
        if (s < 0.5f)
            c = Color.Lerp(new Color(0.2f, 0.8f, 0.2f), new Color(1f, 0.85f, 0f), s * 2f);
        else
            c = Color.Lerp(new Color(1f, 0.85f, 0f), new Color(1f, 0.1f, 0.1f), (s - 0.5f) * 2f);

        barFill.style.backgroundColor = c;
    }

    void UpdateStateLabel()
    {
        if (stateLabel == null || pc == null) return;

        if (pc.isQuiet)
        {
            stateLabel.text = "QUIET  ♦";
            stateLabel.style.color = new Color(0.5f, 1f, 0.5f);
            HideCharge();
        }
        else if (dash != null && dash.isCharging)
        {
            stateLabel.text = "CHARGING...";
            stateLabel.style.color = new Color(1f, 0.85f, 0.1f);
            ShowCharge(dash.chargeLevel);
        }
        else if (dash != null && dash.isDashing)
        {
            stateLabel.text = "DASH!!";
            stateLabel.style.color = new Color(1f, 0.4f, 0.1f);
            HideCharge();
        }
        else
        {
            stateLabel.text = "MOVING";
            stateLabel.style.color = new Color(0.3f, 0.9f, 1f);
            HideCharge();
        }
    }

    void ShowCharge(float level)
    {
        if (chargeLabel == null) return;
        chargeLabel.AddToClassList("charge-visible");
        chargeLabel.text = new string('|', Mathf.RoundToInt(level * 20)).PadRight(20, '·');
    }

    void HideCharge()
    {
        chargeLabel?.RemoveFromClassList("charge-visible");
    }

    void CheckGameOver()
    {
        if (gm == null || flashRunning) return;
        if (gm.gameOverCount > lastGameOverCount)
        {
            lastGameOverCount = gm.gameOverCount;
            StartCoroutine(FlashGameOver());
        }
    }

    IEnumerator FlashGameOver()
    {
        flashRunning = true;
        if (gameOverLabel != null)
        {
            gameOverLabel.text = $"CAUGHT!   (×{gm.gameOverCount})";
            gameOverLabel.AddToClassList("gameover-visible");
        }
        yield return new WaitForSeconds(1.4f);
        gameOverLabel?.RemoveFromClassList("gameover-visible");
        flashRunning = false;
    }
}
