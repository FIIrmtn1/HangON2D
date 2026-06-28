using UnityEngine;

/// <summary>
/// 2D Vision Cone.
/// Renders a filled fan + outline via LineRenderer — works in URP without shader lookup.
/// Color shifts blue → yellow → red with suspicion level.
/// Wall occlusion clips each ray in real time.
/// </summary>
public class VisionCone2D : MonoBehaviour
{
    [Header("Cone Shape")]
    public float coneAngle = 60f;
    public float coneRange = 7f;
    public int   rayCount  = 14;

    [Header("Suspicion")]
    public float suspicionRate  = 0.4f;
    public float suspicionDecay = 0.25f;
    [Range(0f, 1f)] public float suspicionLevel = 0f;

    [Header("Layer Masks")]
    public LayerMask wallMask;
    public LayerMask playerMask;

    [Header("State (read-only)")]
    public bool playerDetected = false;

    bool playerInCone;

    // ── LineRenderer cone outline ─────────────────────────────────────
    LineRenderer lr;

    static readonly Color ColSafe       = new Color(0.0f, 0.55f, 1.0f, 0.55f);
    static readonly Color ColSuspicious = new Color(1.0f, 0.80f, 0.0f, 0.70f);
    static readonly Color ColAlert      = new Color(1.0f, 0.10f, 0.0f, 0.90f);

    // ─────────────────────────────────────────────────────────────────

    void Start()
    {
        // Create LineRenderer on a child so it doesn't conflict with the enemy's sprite
        var coneGO      = new GameObject("__Cone_" + gameObject.name);
        coneGO.transform.SetParent(transform, false);

        lr = coneGO.AddComponent<LineRenderer>();
        lr.useWorldSpace   = true;
        lr.loop            = false;
        lr.startWidth      = 0.12f;
        lr.endWidth        = 0.08f;
        lr.sortingOrder    = 6;
        lr.material        = new Material(GetComponent<SpriteRenderer>().material);
        lr.positionCount   = rayCount + 2;  // centre → edges → centre
    }

    void Update()
    {
        ScanCone();
        UpdateSuspicion();
        DrawCone();
    }

    // ── Raycast scan ─────────────────────────────────────────────────

    void ScanCone()
    {
        playerInCone = false;
        float   halfAngle = coneAngle * 0.5f;
        float   step      = rayCount > 1 ? coneAngle / (rayCount - 1) : 0f;
        Vector2 origin    = transform.position;
        float   baseAngle = transform.eulerAngles.z;

        for (int i = 0; i < rayCount; i++)
        {
            float        angle = baseAngle - halfAngle + step * i;
            Vector2      dir   = AngleToDir(angle);
            RaycastHit2D wall  = Physics2D.Raycast(origin, dir, coneRange, wallMask);
            float        rLen  = wall ? wall.distance : coneRange;

            if (Physics2D.Raycast(origin, dir, rLen, playerMask))
            {
                playerInCone = true;
                break;
            }
        }
    }

    // ── Suspicion FSM ─────────────────────────────────────────────────

    void UpdateSuspicion()
    {
        float mult = 1f;

        if (playerInCone)
        {
            var pc = FindAnyObjectByType<PlayerController2D>();
            if (pc != null) mult = pc.detectionMultiplier;
            suspicionLevel = Mathf.Min(1f, suspicionLevel + suspicionRate * mult * Time.deltaTime);
        }
        else
        {
            suspicionLevel = Mathf.Max(0f, suspicionLevel - suspicionDecay * Time.deltaTime);
        }

        playerDetected = suspicionLevel >= 1f;

        if (playerDetected)
        {
            Debug.LogWarning("[VisionCone] Caught! " + gameObject.name);
            GameManager.Instance?.TriggerGameOver();
            suspicionLevel = 0f;
        }
    }

    // ── LineRenderer cone shape ───────────────────────────────────────

    void DrawCone()
    {
        if (lr == null) return;

        Color   c         = CurrentColor();
        float   halfAngle = coneAngle * 0.5f;
        float   step      = rayCount > 1 ? coneAngle / (rayCount - 1) : 0f;
        Vector3 origin    = transform.position;
        float   baseAngle = transform.eulerAngles.z;

        lr.startColor = c;
        lr.endColor   = c;

        // Point 0: centre (enemy position)
        lr.SetPosition(0, origin);

        // Points 1 .. rayCount: wall-clipped ray endpoints
        for (int i = 0; i < rayCount; i++)
        {
            float        angle = baseAngle - halfAngle + step * i;
            Vector2      dir   = AngleToDir(angle);
            RaycastHit2D wall  = Physics2D.Raycast(origin, dir, coneRange, wallMask);
            float        rLen  = wall ? wall.distance : coneRange;
            Vector2      ep    = (Vector2)origin + dir * rLen;

            lr.SetPosition(i + 1, new Vector3(ep.x, ep.y, 0f));
        }

        // Final point: back to centre to close the shape
        lr.SetPosition(rayCount + 1, origin);
    }

    // ── Helpers ───────────────────────────────────────────────────────

    static Vector2 AngleToDir(float deg)
    {
        float r = deg * Mathf.Deg2Rad;
        return new Vector2(Mathf.Cos(r), Mathf.Sin(r));
    }

    Color CurrentColor() =>
        suspicionLevel < 0.4f ? ColSafe :
        suspicionLevel < 0.8f ? ColSuspicious : ColAlert;

    void OnDrawGizmos()
    {
        Gizmos.color = CurrentColor();
        float halfAngle = coneAngle * 0.5f;
        float step      = rayCount > 1 ? coneAngle / (rayCount - 1) : 0f;
        Vector2 origin  = transform.position;
        float baseAngle = transform.eulerAngles.z;

        for (int i = 0; i < rayCount; i++)
        {
            float   angle = baseAngle - halfAngle + step * i;
            Vector2 dir   = AngleToDir(angle);
            Gizmos.DrawRay(origin, dir * coneRange);
        }
    }
}
