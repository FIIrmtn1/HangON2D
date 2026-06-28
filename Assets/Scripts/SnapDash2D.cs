using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Snap Spring / Charged Dash — hold Left Shift to charge, release to burst.
/// Force scales with charge level. Cooldown between dashes.
/// Inspector params: maxDashForce, chargeTime, dashCooldown.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class SnapDash2D : MonoBehaviour
{
    [Header("Dash Settings")]
    public float maxDashForce  = 18f;
    public float chargeTime    = 1.2f;   // seconds to reach full charge
    public float dashCooldown  = 0.8f;   // seconds before next dash
    public float dashDamping   = 3f;     // linear damping applied during dash

    [Header("State (read-only)")]
    [Range(0f, 1f)] public float chargeLevel = 0f;
    public bool isCharging = false;
    public bool isDashing  = false;

    private float              cooldownTimer;
    private Rigidbody2D        rb;
    private PlayerController2D pc;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        pc = GetComponent<PlayerController2D>();
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        cooldownTimer -= Time.deltaTime;

        bool canCharge = cooldownTimer <= 0f && !isDashing;

        if (kb.leftShiftKey.isPressed && canCharge)
        {
            isCharging  = true;
            chargeLevel = Mathf.Min(1f, chargeLevel + Time.deltaTime / chargeTime);
        }

        if (kb.leftShiftKey.wasReleasedThisFrame && isCharging)
            FireDash();

        if (!kb.leftShiftKey.isPressed && !isDashing)
            isCharging = false;
    }

    void FireDash()
    {
        isCharging = false;
        isDashing  = true;

        // Dash in the current movement direction; fall back to transform.right
        Vector2 dir = (pc != null && pc.GetMoveInput() != Vector2.zero)
                    ? pc.GetMoveInput()
                    : (Vector2)transform.right;

        float force = maxDashForce * chargeLevel;
        chargeLevel = 0f;

        rb.linearDamping = dashDamping;
        rb.AddForce(dir * force, ForceMode2D.Impulse);

        cooldownTimer = dashCooldown;
        Invoke(nameof(EndDash), 0.3f);

        Debug.Log($"[SnapDash] Fired! force={force:F1} dir={dir}");
    }

    void EndDash()
    {
        isDashing        = false;
        rb.linearDamping = 5f; // restore default
    }
}
