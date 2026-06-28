using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Quiet Hang / Freeze-to-Blend — hold Q or Space to become still.
/// Sets PlayerController2D.detectionMultiplier = 0 while active.
/// Tints sprite to a darker color to signal "blended" state.
/// </summary>
public class QuietHang2D : MonoBehaviour
{
    [Header("Visual Feedback")]
    public Color activeColor = new Color(0.3f, 0.3f, 0.35f, 1f); // dark = blended
    public Color normalColor = Color.white;

    private PlayerController2D pc;
    private SpriteRenderer     sr;
    private bool               wasQuiet;

    void Awake()
    {
        pc = GetComponent<PlayerController2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        bool holdQuiet = kb.qKey.isPressed || kb.spaceKey.isPressed;

        if (holdQuiet == wasQuiet) return;  // no change

        wasQuiet = holdQuiet;
        pc?.SetQuiet(holdQuiet);

        if (sr != null)
            sr.color = holdQuiet ? activeColor : normalColor;

        Debug.Log($"[QuietHang] {(holdQuiet ? "ACTIVE — blending in" : "inactive — moving")}");
    }
}
