using UnityEngine;

[RequireComponent(typeof(EnemyHealth), typeof(Rigidbody), typeof(Collider))]
public class Icyrbo : MonoBehaviour
{
    public float walkSpeed = 1.5f;
    public float edgeLookAhead = 0.15f;
    public float groundCheckDistance = 0.35f;
    public float wallCheckDistance = 0.15f;
    public LayerMask groundLayers;
    public SpriteRenderer sprite;
    public bool startsFacingRight = true;
    private Rigidbody rb;
    private Collider body;
    private EnemyHealth health;
    private int direction;

    void Awake()
    {
        rb = GetComponent<Rigidbody>(); body = GetComponent<Collider>();
        health = GetComponent<EnemyHealth>();
        direction = startsFacingRight ? 1 : -1;
        rb.constraints |= RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotation;
        if (sprite == null) sprite = GetComponentInChildren<SpriteRenderer>();
    }
    void FixedUpdate()
    {
        Vector3 v = rb.linearVelocity;
        if (health.isDead || health.isSquished) { rb.linearVelocity = new Vector3(0,v.y,0); return; }
        Bounds b = body.bounds;
        bool Safe(int d)
        {
            Vector3 foot = new Vector3(b.center.x + d * (b.extents.x + edgeLookAhead), b.min.y + 0.05f, b.center.z);
            Vector3 side = b.center + Vector3.right * d * (b.extents.x + 0.01f);
            return Physics.Raycast(foot, Vector3.down, groundCheckDistance, groundLayers, QueryTriggerInteraction.Ignore)
                && !Physics.Raycast(side, Vector3.right * d, wallCheckDistance, groundLayers, QueryTriggerInteraction.Ignore);
        }
        if (!Safe(direction)) direction = -direction;
        rb.linearVelocity = new Vector3(Safe(direction) ? direction * walkSpeed : 0, v.y, 0);
        if (sprite != null) sprite.flipX = direction < 0;
    }
}
