using UnityEngine;

[RequireComponent(typeof(EnemyHealth), typeof(Rigidbody))]
public class Fairyco : MonoBehaviour
{
    public PlayerHealth player;
    public float detectionRadius = 5f, escapeRadius = 7f;
    public float idleRadius = 1.5f, idleSpeed = 1.5f;
    public float circleRadius = 2f, circleSpeed = 3f, circleDuration = 2f;
    public float swoopSpeed = 4.5f, swoopDuration = 0.7f, recoveryDuration = 0.8f;
    public SpriteRenderer sprite;
    private enum State { Idle, Circle, Swoop, Recover }
    private State state;
    private Rigidbody rb;
    private EnemyHealth health;
    private Vector3 home, swoopDirection;
    private float angle, timer;
    public bool IsSwooping => state == State.Swoop && !health.isDead && !health.isSquished;

    void Awake()
    {
        rb = GetComponent<Rigidbody>(); health = GetComponent<EnemyHealth>();
        rb.useGravity = false;
        rb.constraints |= RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotation;
        home = rb.position;
        if (sprite == null) sprite = GetComponentInChildren<SpriteRenderer>();
    }
    void Start() { if (player == null) player = FindFirstObjectByType<PlayerHealth>(); }
    void FixedUpdate()
    {
        if (health.isDead || health.isSquished) { rb.linearVelocity = Vector3.zero; return; }
        float dt = Time.fixedDeltaTime;
        Vector3 pos = rb.position;
        Vector3 target = player != null ? player.transform.position : home;
        target.z = home.z;
        float distance = Vector3.Distance(pos, target);
        bool available = player != null && !player.isDead && player.gameObject.activeInHierarchy;
        if (!available || distance > Mathf.Max(escapeRadius, detectionRadius)) state = State.Idle;
        if (state == State.Idle && available && distance <= detectionRadius)
        {
            state = State.Circle; timer = 0;
            angle = Mathf.Atan2(pos.y-target.y,pos.x-target.x);
        }
        Vector3 velocity = Vector3.zero;
        timer += dt;
        switch (state)
        {
            case State.Idle:
                angle += dt * idleSpeed / Mathf.Max(idleRadius, 0.1f);
                velocity = Toward(home + new Vector3(Mathf.Cos(angle), Mathf.Sin(angle)*0.5f,0)*idleRadius, idleSpeed);
                break;
            case State.Circle:
                angle += dt * circleSpeed / Mathf.Max(circleRadius, 0.1f);
                velocity = Toward(target + new Vector3(Mathf.Cos(angle), Mathf.Sin(angle),0)*circleRadius, circleSpeed);
                if (timer >= circleDuration) { swoopDirection = (target-pos).normalized; state = State.Swoop; timer = 0; velocity = swoopDirection*swoopSpeed; }
                break;
            case State.Swoop:
                velocity = swoopDirection * swoopSpeed;
                if (timer >= swoopDuration) { state = State.Recover; timer = 0; velocity = Vector3.up * idleSpeed; }
                break;
            case State.Recover:
                velocity = Vector3.up * idleSpeed;
                if (timer >= recoveryDuration) { state = State.Circle; timer = 0; angle = Mathf.Atan2(pos.y-target.y,pos.x-target.x); }
                break;
        }
        velocity.z = 0; rb.linearVelocity = velocity;
        if (sprite != null && Mathf.Abs(velocity.x)>0.01f) sprite.flipX = velocity.x < 0;
    }
    Vector3 Toward(Vector3 target, float speed)
    {
        return Vector3.ClampMagnitude((target-rb.position)/Time.fixedDeltaTime, speed);
    }
}
