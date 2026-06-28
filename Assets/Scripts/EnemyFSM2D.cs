using UnityEngine;

public enum EnemyState { Patrol, Suspicious, Chase, ReturnToPatrol }

/// <summary>
/// Enemy Finite State Machine for top-down 2D stealth.
/// States: Patrol → Suspicious → Chase → back to Patrol on losing player.
/// Reads suspicionLevel from the sibling VisionCone2D.
/// Waypoints: assign in Inspector OR let Start() auto-discover GameObjects named WP1, WP2, …
/// Inspector params: waypoints[], patrolSpeed, suspiciousSpeed, chaseSpeed, thresholds.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(VisionCone2D))]
public class EnemyFSM2D : MonoBehaviour
{
    [Header("Patrol")]
    public Transform[] waypoints;
    public float patrolSpeed       = 2f;
    public float waypointTolerance = 0.3f;

    [Header("Suspicious")]
    public float suspiciousSpeed   = 1f;

    [Header("Chase")]
    public float chaseSpeed        = 5f;

    [Header("Suspicion Thresholds")]
    public float suspicionEnterThresh = 0.1f;
    public float chaseThresh          = 0.8f;
    public float loseThresh           = 0.3f;
    public float calmThresh           = 0f;

    [Header("State (read-only)")]
    public EnemyState currentState = EnemyState.Patrol;

    private Rigidbody2D  rb;
    private VisionCone2D cone;
    private Transform    player;
    private Vector2      lastKnownPos;
    private int          waypointIndex;

    // ──────────────────────────────────────────────

    void Start()
    {
        rb            = GetComponent<Rigidbody2D>();
        rb.gravityScale   = 0f;
        rb.constraints    = RigidbodyConstraints2D.FreezeRotation;
        rb.linearDamping  = 3f;

        cone = GetComponent<VisionCone2D>();

        var playerGO = GameObject.FindGameObjectWithTag("Player");
        if (playerGO) player = playerGO.transform;

        // Auto-discover waypoints if none assigned in Inspector
        if (waypoints == null || waypoints.Length == 0)
        {
            var list = new System.Collections.Generic.List<Transform>();
            for (int i = 1; i <= 20; i++)
            {
                var go = GameObject.Find($"WP{i}");
                if (go == null) break;
                list.Add(go.transform);
            }
            if (list.Count > 0)
            {
                waypoints = list.ToArray();
                Debug.Log($"[EnemyFSM2D] {name}: auto-discovered {waypoints.Length} waypoints.");
            }
            else
            {
                Debug.LogWarning($"[EnemyFSM2D] {name}: no waypoints found. Enemy will stand still in Patrol.");
            }
        }
    }

    // ── FSM Evaluation ─────────────────────────────

    void Update()
    {
        if (cone == null) return;
        float s = cone.suspicionLevel;

        switch (currentState)
        {
            case EnemyState.Patrol:
                if (s > suspicionEnterThresh) Transition(EnemyState.Suspicious);
                break;

            case EnemyState.Suspicious:
                if (s >= chaseThresh)     Transition(EnemyState.Chase);
                else if (s <= calmThresh) Transition(EnemyState.ReturnToPatrol);
                break;

            case EnemyState.Chase:
                if (s <= loseThresh) Transition(EnemyState.Suspicious);
                break;

            case EnemyState.ReturnToPatrol:
                Transition(EnemyState.Patrol);
                break;
        }
    }

    void FixedUpdate()
    {
        switch (currentState)
        {
            case EnemyState.Patrol:          DoPatrol();     break;
            case EnemyState.Suspicious:      DoSuspicious(); break;
            case EnemyState.Chase:           DoChase();      break;
            case EnemyState.ReturnToPatrol:  DoPatrol();     break;
        }
    }

    // ── State Behaviours ───────────────────────────

    void DoPatrol()
    {
        if (waypoints == null || waypoints.Length == 0) return;

        Transform wp  = waypoints[waypointIndex];
        if (wp == null) return;

        Vector2 dir = ((Vector2)wp.position - (Vector2)transform.position).normalized;
        rb.linearVelocity = dir * patrolSpeed;
        FaceDir(dir);

        if (Vector2.Distance(transform.position, wp.position) < waypointTolerance)
            waypointIndex = (waypointIndex + 1) % waypoints.Length;
    }

    void DoSuspicious()
    {
        rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, Vector2.zero, 0.2f);
        if (player != null) lastKnownPos = player.position;
        FaceDir(lastKnownPos - (Vector2)transform.position);
    }

    void DoChase()
    {
        if (player == null) return;
        lastKnownPos      = player.position;
        Vector2 dir       = ((Vector2)player.position - (Vector2)transform.position).normalized;
        rb.linearVelocity = dir * chaseSpeed;
        FaceDir(dir);
    }

    // ── Helpers ────────────────────────────────────

    void Transition(EnemyState next)
    {
        if (next == currentState) return;
        Debug.Log($"[EnemyFSM2D] {name}: {currentState} → {next}");
        currentState = next;
    }

    void FaceDir(Vector2 dir)
    {
        if (dir == Vector2.zero) return;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }
}
