using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Top-down 2D controller for Bendy the hanger.
/// WASD / Arrow keys = movement. Other skills (Hook, Dash, QuietHang) read isQuiet / detectionMultiplier.
/// Inspector params: moveSpeed, linearDamping.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController2D : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;

    [Header("State (read-only in Inspector)")]
    public bool   isQuiet            = false;
    public float  detectionMultiplier = 1f;  // 0 = fully blended, 1 = fully visible

    private Rigidbody2D rb;
    private Vector2     moveInput;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale  = 0f;
        rb.linearDamping = 5f;
        rb.constraints   = RigidbodyConstraints2D.FreezeRotation;
    }

    void Update()
    {
        if (isQuiet) { moveInput = Vector2.zero; return; }

        var kb = Keyboard.current;
        if (kb == null) return;

        float h = 0f, v = 0f;
        if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) h += 1f;
        if (kb.aKey.isPressed || kb.leftArrowKey.isPressed)  h -= 1f;
        if (kb.wKey.isPressed || kb.upArrowKey.isPressed)    v += 1f;
        if (kb.sKey.isPressed || kb.downArrowKey.isPressed)  v -= 1f;

        moveInput = new Vector2(h, v).normalized;
    }

    void FixedUpdate()
    {
        if (!isQuiet)
            rb.AddForce(moveInput * moveSpeed, ForceMode2D.Force);
    }

    /// <summary>Called by QuietHang2D to freeze / unfreeze the player.</summary>
    public void SetQuiet(bool quiet)
    {
        isQuiet              = quiet;
        detectionMultiplier  = quiet ? 0f : 1f;
        rb.linearVelocity    = quiet ? Vector2.zero : rb.linearVelocity;
        rb.linearDamping     = quiet ? 20f : 5f;
    }

    public Vector2 GetMoveInput() => moveInput;
}
