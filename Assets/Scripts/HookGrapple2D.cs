using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Hook mechanic — right-click fires to nearest tagged "Anchor" within hookRange.
/// Hold to reel in. Release to detach.
/// Uses DistanceJoint2D (added/removed at runtime).
/// Inspector params: hookRange, reelSpeed.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class HookGrapple2D : MonoBehaviour
{
    [Header("Hook Settings")]
    public float hookRange  = 8f;
    public float reelSpeed  = 4f;

    [Header("Debug")]
    public bool showGizmos = true;

    private DistanceJoint2D joint;
    private Transform       hookedAnchor;
    private Rigidbody2D     rb;
    private bool            isHooked;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        var mouse = Mouse.current;
        if (mouse == null) return;

        if (mouse.rightButton.wasPressedThisFrame)  TryHook();
        if (mouse.rightButton.wasReleasedThisFrame) ReleaseHook();

        // Reel in while holding
        if (isHooked && joint != null && mouse.rightButton.isPressed)
            joint.distance = Mathf.Max(0.5f, joint.distance - reelSpeed * Time.deltaTime);
    }

    void TryHook()
    {
        // Find the nearest "Anchor" tagged collider within range
        Collider2D[] hits    = Physics2D.OverlapCircleAll(transform.position, hookRange);
        Transform    nearest = null;
        float        bestDist = float.MaxValue;

        foreach (var hit in hits)
        {
            if (!hit.CompareTag("Anchor")) continue;
            float d = Vector2.Distance(transform.position, hit.transform.position);
            if (d < bestDist) { bestDist = d; nearest = hit.transform; }
        }

        if (nearest == null) return;

        hookedAnchor = nearest;
        isHooked     = true;

        joint                   = gameObject.AddComponent<DistanceJoint2D>();
        joint.connectedAnchor   = nearest.position;
        joint.distance          = bestDist;
        joint.maxDistanceOnly   = true;   // pendulum-style swing
        joint.enableCollision   = true;

        Debug.Log($"[Hook] Hooked to {nearest.name} at distance {bestDist:F2}");
    }

    void ReleaseHook()
    {
        isHooked     = false;
        hookedAnchor = null;
        if (joint != null) { Destroy(joint); joint = null; }
        Debug.Log("[Hook] Released");
    }

    void OnDrawGizmos()
    {
        if (!showGizmos) return;
        Gizmos.color = isHooked ? Color.cyan : new Color(0.5f, 0.5f, 0.5f, 0.5f);
        Gizmos.DrawWireSphere(transform.position, hookRange);

        if (isHooked && hookedAnchor != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(transform.position, hookedAnchor.position);
        }
    }
}
