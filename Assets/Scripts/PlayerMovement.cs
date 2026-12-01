using UnityEngine;
using System.Collections.Generic;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float runSpeed = 7.5f;
    public float runDelay = 1.5f;
    public float jumpForce = 7f;
    public float acceleration = 30f;
    public float deceleration = 50f;

    [Header("Knockback")]
    public float knockbackDuration = 0.2f;

    [Header("Clotheslines")]
    public float clotheslineJumpForce = 7f;
    public float regrabCooldown = 0.25f;
    public bool isOnClothesline;

    [Header("Animation")]
    public Animator animator;

    private Rigidbody rb;
    private PlayerCombo playerCombo;
    private PlayerHealth playerHealth;
    private SpriteRenderer spriteRenderer;

    private float horizontalInput;
    private bool isGrounded;
    private float knockbackTimer;
    private bool hasTouchedGround;

    // Automatic running
    private float walkTimer;
    private float previousDirection;
    private bool isRunning;

    // Air movement
    private float airSpeed;
    private float airDirection;

    // Touch controls
    private bool touchLeft;
    private bool touchRight;
    private bool touchJump;

    // Clotheslines
    private Clothesline activeClothesline;
    private Clothesline lastClothesline;
    private Vector3 clotheslineTarget;
    private Vector3 clotheslineDirection;
    private float regrabTimer;
    private bool previousGravity;

    private HashSet<Collider> groundContacts =
        new HashSet<Collider>();

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        playerCombo = GetComponent<PlayerCombo>();
        playerHealth = GetComponent<PlayerHealth>();

        spriteRenderer =
            animator.GetComponent<SpriteRenderer>();

        airSpeed = moveSpeed;
    }

    void Update()
    {
        if (Time.timeScale == 0 ||
            (playerHealth != null && playerHealth.isDead))
        {
            touchJump = false;
            return;
        }

        regrabTimer -= Time.deltaTime;

        float keyboardInput =
            Input.GetAxisRaw("Horizontal");

        float mobileInput =
            (touchRight ? 1f : 0f) -
            (touchLeft ? 1f : 0f);

        horizontalInput = Mathf.Clamp(
            keyboardInput + mobileInput,
            -1f, 1f
        );

        bool jumpPressed =
            Input.GetKeyDown(KeyCode.Space) ||
            touchJump;

        touchJump = false;

        if (isOnClothesline)
        {
            if (jumpPressed)
                LeaveClothesline(true);

            return;
        }

        animator.SetFloat(
            "Speed",
            Mathf.Clamp01(
                Mathf.Abs(rb.linearVelocity.x) /
                Mathf.Max(moveSpeed, 0.01f)
            )
        );

        if (spriteRenderer != null)
        {
            if (horizontalInput > 0)
                spriteRenderer.flipX = false;
            else if (horizontalInput < 0)
                spriteRenderer.flipX = true;
        }

        if (jumpPressed &&
            isGrounded &&
            knockbackTimer <= 0)
        {
            CaptureAirMomentum();

            rb.AddForce(
                Vector3.up * jumpForce,
                ForceMode.Impulse
            );

            groundContacts.Clear();
            isGrounded = false;

            animator.SetTrigger("Jump");

            if (SoundManager.Instance != null)
                SoundManager.Instance.PlayJump();
        }

        animator.SetBool("IsGrounded", isGrounded);
    }

    void FixedUpdate()
    {
        if (playerHealth != null && playerHealth.isDead)
            return;

        if (isOnClothesline)
        {
            TravelClothesline();
            return;
        }

        if (knockbackTimer > 0)
        {
            knockbackTimer -= Time.fixedDeltaTime;
            return;
        }

        Vector3 velocity = rb.linearVelocity;

        if (isGrounded)
        {
            UpdateRunning();

            float maximumSpeed =
                isRunning ? runSpeed : moveSpeed;

            float targetSpeed =
                horizontalInput * maximumSpeed;

            bool changingDirection =
                horizontalInput != 0 &&
                velocity.x * horizontalInput < 0;

            float changeRate = acceleration;

            if (horizontalInput == 0 ||
                changingDirection ||
                Mathf.Abs(targetSpeed) <
                Mathf.Abs(velocity.x))
            {
                changeRate = deceleration;
            }

            velocity.x = Mathf.MoveTowards(
                velocity.x,
                targetSpeed,
                changeRate * Time.fixedDeltaTime
            );

            // Remember momentum in case we walk off a ledge.
            airSpeed = Mathf.Max(
                moveSpeed,
                Mathf.Abs(velocity.x)
            );

            airDirection =
                Mathf.Abs(velocity.x) > 0.01f
                ? Mathf.Sign(velocity.x)
                : 0f;
        }
        else
        {
            // Responsive airborne movement.
            if (Mathf.Abs(horizontalInput) < 0.01f)
            {
                // Stop immediately when input is released.
                velocity.x = 0f;

                airSpeed = moveSpeed;
                airDirection = 0f;

                ResetRunning();
            }
            else
            {
                float direction =
                    Mathf.Sign(horizontalInput);

                // Reverse immediately at walking speed.
                if (direction != airDirection)
                {
                    airSpeed = moveSpeed;
                    airDirection = direction;

                    ResetRunning();
                }

                velocity.x =
                    horizontalInput * airSpeed;
            }
        }

        velocity.z = 0f;
        rb.linearVelocity = velocity;
    }

    // AIR MOMENTUM

    void CaptureAirMomentum()
    {
        float currentSpeed = rb.linearVelocity.x;

        airSpeed = Mathf.Max(
            moveSpeed,
            Mathf.Abs(currentSpeed)
        );

        airDirection =
            Mathf.Abs(currentSpeed) > 0.01f
            ? Mathf.Sign(currentSpeed)
            : 0f;
    }

    // AUTOMATIC RUNNING

    void UpdateRunning()
    {
        float direction =
            Mathf.Abs(horizontalInput) > 0.01f
            ? Mathf.Sign(horizontalInput)
            : 0f;

        if (direction == 0)
        {
            ResetRunning();
            return;
        }

        if (direction != previousDirection)
        {
            ResetRunning();
            previousDirection = direction;
        }

        bool movingForward =
            rb.linearVelocity.x * direction > 0.1f;

        if (movingForward)
        {
            walkTimer += Time.fixedDeltaTime;

            if (walkTimer >= runDelay)
                isRunning = true;
        }
        else
        {
            walkTimer = 0f;
            isRunning = false;
        }
    }

    void ResetRunning()
    {
        walkTimer = 0f;
        previousDirection = 0f;
        isRunning = false;
    }

    // TOUCHSCREEN CONTROLS

    public void LeftDown()
    {
        touchLeft = true;
    }

    public void LeftUp()
    {
        touchLeft = false;
    }

    public void RightDown()
    {
        touchRight = true;
    }

    public void RightUp()
    {
        touchRight = false;
    }

    public void JumpDown()
    {
        if (isActiveAndEnabled &&
            Time.timeScale > 0 &&
            (playerHealth == null || !playerHealth.isDead))
        {
            touchJump = true;
        }
    }

    // CLOTHESLINES

    public void TryGrabClothesline(Clothesline line)
    {
        if (!isActiveAndEnabled ||
            isOnClothesline ||
            isGrounded ||
            knockbackTimer > 0 ||
            Time.timeScale == 0 ||
            line == null)
            return;

        if (playerHealth != null && playerHealth.isDead)
            return;

        if (line == lastClothesline && regrabTimer > 0)
            return;

        if (line.pointA == null || line.pointB == null)
            return;

        Vector3 start = line.GetStart();
        Vector3 end = line.GetEnd();
        Vector3 segment = end - start;

        if (segment.sqrMagnitude < 0.001f)
            return;

        float t = Mathf.Clamp01(
            Vector3.Dot(rb.position - start, segment) /
            segment.sqrMagnitude
        );

        Vector3 grabPosition = start + segment * t;

        clotheslineTarget =
            t <= 0.5f ? end : start;

        clotheslineDirection =
            (clotheslineTarget - grabPosition).normalized;

        activeClothesline = line;
        isOnClothesline = true;

        ResetRunning();

        previousGravity = rb.useGravity;
        rb.useGravity = false;

        groundContacts.Clear();
        isGrounded = false;

        rb.position = grabPosition;

        rb.linearVelocity =
            clotheslineDirection * line.travelSpeed;

        animator.SetBool("IsGrounded", false);
        animator.SetFloat("Speed", 0f);

        if (spriteRenderer != null)
        {
            spriteRenderer.flipX =
                clotheslineDirection.x < 0;
        }

        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayClothesline();
    }

    void TravelClothesline()
    {
        if (activeClothesline == null)
        {
            LeaveClothesline(false);
            return;
        }

        float speed = activeClothesline.travelSpeed;

        Vector3 remaining =
            clotheslineTarget - rb.position;

        float step = speed * Time.fixedDeltaTime;

        if (remaining.magnitude <= step)
        {
            rb.position = clotheslineTarget;
            LeaveClothesline(false);
            return;
        }

        rb.linearVelocity =
            remaining.normalized * speed;
    }

    void LeaveClothesline(bool jumping)
    {
        if (!isOnClothesline)
            return;

        Vector3 exitVelocity = rb.linearVelocity;

        if (activeClothesline != null)
        {
            exitVelocity =
                clotheslineDirection *
                activeClothesline.travelSpeed;
        }

        lastClothesline = activeClothesline;
        activeClothesline = null;

        isOnClothesline = false;
        regrabTimer = regrabCooldown;

        rb.useGravity = previousGravity;

        if (jumping)
        {
            exitVelocity.y = Mathf.Max(
                exitVelocity.y, 0f
            ) + clotheslineJumpForce;

            animator.SetTrigger("Jump");

            if (SoundManager.Instance != null)
                SoundManager.Instance.PlayJump();
        }

        rb.linearVelocity = exitVelocity;

        CaptureAirMomentum();
    }

    // COMBAT

    public void ApplyKnockback(
        float direction,
        float horizontalForce,
        float verticalForce)
    {
        if (isOnClothesline)
            LeaveClothesline(false);

        ResetRunning();

        knockbackTimer = knockbackDuration;

        groundContacts.Clear();
        isGrounded = false;

        rb.linearVelocity = new Vector3(
            direction * horizontalForce,
            verticalForce,
            0f
        );

        airSpeed = moveSpeed;
        airDirection = 0f;
    }

    public void StompBounce(float bounceForce)
    {
        if (isOnClothesline)
            LeaveClothesline(false);

        groundContacts.Clear();
        isGrounded = false;

        knockbackTimer = 0f;

        rb.linearVelocity = new Vector3(
            rb.linearVelocity.x,
            bounceForce,
            0f
        );

        CaptureAirMomentum();

        animator.SetTrigger("Jump");
    }

    // GROUND DETECTION

    void OnCollisionEnter(Collision collision)
    {
        CheckGround(collision);
    }

    void OnCollisionStay(Collision collision)
    {
        CheckGround(collision);
    }

    void CheckGround(Collision collision)
    {
        if (isOnClothesline)
            return;

        if (playerHealth != null && playerHealth.isDead)
            return;

        if (collision.collider
            .GetComponentInParent<EnemyHealth>() != null)
            return;

        if (knockbackTimer > 0 ||
            rb.linearVelocity.y > 0.1f)
        {
            groundContacts.Remove(collision.collider);
            isGrounded = groundContacts.Count > 0;
            return;
        }

        bool wasGrounded = isGrounded;
        bool validGround = false;

        foreach (ContactPoint contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                validGround = true;
                break;
            }
        }

        if (validGround)
            groundContacts.Add(collision.collider);
        else
            groundContacts.Remove(collision.collider);

        isGrounded = groundContacts.Count > 0;

        if (!wasGrounded && isGrounded)
        {
            if (hasTouchedGround &&
                SoundManager.Instance != null)
            {
                SoundManager.Instance.PlayLanding();
            }

            hasTouchedGround = true;
        }
    }

    void LateUpdate()
    {
        if (isGrounded &&
            playerCombo != null &&
            (playerHealth == null || !playerHealth.isDead))
        {
            playerCombo.BankCombo();
        }
    }

    void OnCollisionExit(Collision collision)
    {
        groundContacts.Remove(collision.collider);
        isGrounded = groundContacts.Count > 0;
    }

    void OnDisable()
    {
        if (isOnClothesline && rb != null)
            rb.useGravity = previousGravity;

        isOnClothesline = false;
        activeClothesline = null;
        lastClothesline = null;
        regrabTimer = 0f;

        knockbackTimer = 0f;
        horizontalInput = 0f;

        ResetRunning();

        airSpeed = moveSpeed;
        airDirection = 0f;

        touchLeft = false;
        touchRight = false;
        touchJump = false;

        groundContacts.Clear();
        isGrounded = false;
        hasTouchedGround = false;
    }
}