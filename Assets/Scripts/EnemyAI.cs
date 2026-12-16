using System.Collections;
using UnityEngine;

// Slow enemy that patrols between points, chases the player when close,
// and does a telegraphed (flashing) attack before hitting.
// Works for both enemies (duck + cloth blob) -- just tweak the numbers in the Inspector.
[RequireComponent(typeof(Rigidbody))]
public class EnemyAI : MonoBehaviour
{
    private enum State { Patrol, Chase, Attack }

    [Header("Movement")]
    [SerializeField] private float patrolSpeed = 1f;
    [SerializeField] private float chaseSpeed = 1.8f;      // keep slower than the player so they can escape
    [SerializeField] private float turnSpeed = 180f;       // degrees per second

    [Header("Patrol")]
    [SerializeField] private Transform[] patrolPoints;     // empty GameObjects in the scene
    [SerializeField] private float pointReachedDistance = 0.3f;
    [SerializeField] private float waitAtPoint = 1f;       // pause at each point (seconds)

    [Header("Detection")]
    [SerializeField] private float detectRange = 6f;       // starts chasing inside this
    [SerializeField] private float loseRange = 9f;         // gives up chasing outside this

    [Header("Attack")]
    [SerializeField] private float attackRange = 1.3f;
    [SerializeField] private float windUpTime = 0.8f;      // the "telegraph" -- player's window to dodge
    [SerializeField] private float cooldown = 1.5f;        // pause after attacking
    [SerializeField] private int damage = 1;
    [SerializeField] private Color windUpColor = Color.red;

    private Rigidbody rb;
    private Transform player;
    private State state = State.Patrol;
    private int patrolIndex;
    private float waitTimer;
    private bool isAttacking;

    private Renderer[] renderers;
    private Animator animator; // optional: plays the attack animation (e.g. the duck's peck)
    private Color[] originalColors;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotation; // physics can't tip the enemy over
        animator = GetComponentInChildren<Animator>();

        // Remember every body part's color so we can flash them and restore them later
        renderers = GetComponentsInChildren<Renderer>();
        originalColors = new Color[renderers.Length];
        for (int i = 0; i < renderers.Length; i++)
            originalColors[i] = renderers[i].material.color;
    }

    void Start()
    {
        GameObject p = GameObject.FindWithTag("Player");
        if (p != null) player = p.transform;
        else Debug.LogWarning(name + ": no object tagged 'Player' found, enemy will only patrol.");
    }

    void FixedUpdate()
    {
        if (isAttacking) { StopMoving(); return; }

        // Flat distance (ignores height): the enemy's position is at its feet, Croak's is mid-body
        float dist = player != null ? FlatDistance(transform.position, player.position) : Mathf.Infinity;

        // Decide what to do this physics step
        if (dist <= attackRange)
            state = State.Attack;
        else if (dist <= detectRange || (state != State.Patrol && dist <= loseRange))
            state = State.Chase;
        else
            state = State.Patrol;

        switch (state)
        {
            case State.Patrol: Patrol(); break;
            case State.Chase: MoveTowards(player.position, chaseSpeed); break;
            case State.Attack: StartCoroutine(AttackRoutine()); break;
        }
    }

    void Patrol()
    {
        if (patrolPoints == null || patrolPoints.Length == 0) { StopMoving(); return; }

        Transform target = patrolPoints[patrolIndex];
        if (FlatDistance(transform.position, target.position) <= pointReachedDistance)
        {
            StopMoving();
            waitTimer += Time.fixedDeltaTime;
            if (waitTimer >= waitAtPoint)
            {
                waitTimer = 0f;
                patrolIndex = (patrolIndex + 1) % patrolPoints.Length; // loop back to the first point
            }
            return;
        }

        MoveTowards(target.position, patrolSpeed);
    }

    // Turns toward the target, then walks forward (tank-style, like the player)
    void MoveTowards(Vector3 target, float speed)
    {
        Vector3 dir = target - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.0001f) { StopMoving(); return; }

        Quaternion look = Quaternion.LookRotation(dir.normalized);
        rb.MoveRotation(Quaternion.RotateTowards(rb.rotation, look, turnSpeed * Time.fixedDeltaTime));

        Vector3 velocity = transform.forward * speed;
        velocity.y = rb.linearVelocity.y; // keep gravity working
        rb.linearVelocity = velocity;
    }

    void StopMoving()
    {
        rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
    }

    IEnumerator AttackRoutine()
    {
        isAttacking = true;
        StopMoving();

        // Wind-up: flash toward windUpColor and face the player
        float t = 0f;
        while (t < windUpTime)
        {
            t += Time.deltaTime;
            SetFlash(Mathf.PingPong(t * 6f, 1f));

            if (player != null)
            {
                Vector3 dir = player.position - transform.position;
                dir.y = 0f;
                if (dir.sqrMagnitude > 0.0001f)
                    transform.rotation = Quaternion.RotateTowards(transform.rotation,
                        Quaternion.LookRotation(dir), turnSpeed * Time.deltaTime);
            }
            yield return null;
        }
        SetFlash(0f);
        if (animator != null) animator.SetTrigger("Attack"); // strike animation at the moment of the hit

        // Only hits if the player didn't get away during the wind-up
        if (player != null && FlatDistance(transform.position, player.position) <= attackRange + 0.3f)
            player.SendMessage("TakeDamage", damage, SendMessageOptions.DontRequireReceiver);

        yield return new WaitForSeconds(cooldown);
        isAttacking = false;
    }

    void SetFlash(float amount)
    {
        for (int i = 0; i < renderers.Length; i++)
            renderers[i].material.color = Color.Lerp(originalColors[i], windUpColor, amount);
    }

    static float FlatDistance(Vector3 a, Vector3 b)
    {
        a.y = 0f; b.y = 0f;
        return Vector3.Distance(a, b);
    }

    // Draws the ranges in the Scene view when the enemy is selected -- handy for level design
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow; Gizmos.DrawWireSphere(transform.position, detectRange);
        Gizmos.color = Color.red; Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}