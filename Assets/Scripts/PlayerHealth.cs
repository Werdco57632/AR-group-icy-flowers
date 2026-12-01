using UnityEngine;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    [Header("Player Health")]
    public int maxHealth = 3;
    public int currentHealth;

    [Header("Colored Pencils")]
    public int coloredPencils = 0;

    [Header("Invincibility Settings")]
    public float invincibilityDuration = 1.5f;
    public float flashInterval = 0.1f;

    [Header("References")]
    public SpriteRenderer spriteRenderer;

    [Header("Current Status")]
    public bool isInvincible = false;
    public bool isDead = false;

    private playerPerish perish;
    private PlayerCombo playerCombo;
    private Coroutine invincibilityCoroutine;

    void Awake()
    {
        currentHealth = maxHealth;

        perish = GetComponent<playerPerish>();
        playerCombo = GetComponent<PlayerCombo>();

        if (spriteRenderer == null)
        {
            spriteRenderer =
                GetComponentInChildren<SpriteRenderer>();
        }
    }

    public bool TakeDamage(int damage)
    {
        if (isInvincible || isDead || damage <= 0)
            return false;

        if (playerCombo != null)
            playerCombo.LoseCombo();

        // Consume colored pencils first
        int absorbedDamage = Mathf.Min(
            coloredPencils, damage
        );

        coloredPencils -= absorbedDamage;
        damage -= absorbedDamage;

        // Remaining damage affects regular hearts
        currentHealth = Mathf.Max(
            0, currentHealth - damage
        );

        Debug.Log("Sketchsia HP: " + currentHealth);
        Debug.Log("Colored Pencils: " + coloredPencils);

        if (currentHealth <= 0)
        {
            perish.Die();
            return false;
        }

        // Play damage sound for nonfatal hits
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayDamage();

        BeginInvincibility();

        return true;
    }

    public void AddColoredPencils(int amount)
    {
        if (isDead || amount <= 0)
            return;

        coloredPencils += amount;

        Debug.Log("BONUS HP! +" + amount);
    }

    public void ClearColoredPencils()
    {
        coloredPencils = 0;
    }

    public void Heal(int amount)
    {
        if (isDead || amount <= 0)
            return;

        currentHealth = Mathf.Min(
            maxHealth, currentHealth + amount
        );
    }

    void BeginInvincibility()
    {
        StopInvincibility();

        invincibilityCoroutine =
            StartCoroutine(InvincibilityFrames());
    }

    IEnumerator InvincibilityFrames()
    {
        isInvincible = true;

        float elapsed = 0f;
        float flashTimer = 0f;

        while (elapsed < invincibilityDuration)
        {
            elapsed += Time.deltaTime;
            flashTimer += Time.deltaTime;

            if (flashTimer >= flashInterval)
            {
                if (spriteRenderer != null)
                {
                    spriteRenderer.enabled =
                        !spriteRenderer.enabled;
                }

                flashTimer = 0f;
            }

            yield return null;
        }

        if (spriteRenderer != null)
            spriteRenderer.enabled = true;

        isInvincible = false;
        invincibilityCoroutine = null;
    }

    void StopInvincibility()
    {
        if (invincibilityCoroutine != null)
        {
            StopCoroutine(invincibilityCoroutine);
            invincibilityCoroutine = null;
        }

        isInvincible = false;

        if (spriteRenderer != null)
            spriteRenderer.enabled = true;
    }

    public void OnPlayerDeath()
    {
        if (isDead)
            return;

        StopInvincibility();

        if (playerCombo != null)
            playerCombo.LoseCombo();

        isDead = true;
        currentHealth = 0;

        ClearColoredPencils();

        // Play death jingle
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayDeath();

        Debug.Log("Sketchsia McDied!");
    }

    public void OnPlayerRespawn()
    {
        currentHealth = maxHealth;
        isDead = false;

        ClearColoredPencils();

        // Play respawn sound
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayRespawn();

        BeginInvincibility();

        Debug.Log("Health restored!");
    }

    [ContextMenu("Test Damage")]
    void TestDamage()
    {
        if (Application.isPlaying)
            TakeDamage(1);
    }

    [ContextMenu("Test Add Colored Pencil")]
    void TestAddColoredPencil()
    {
        if (Application.isPlaying)
            AddColoredPencils(1);
    }

    [ContextMenu("Test Heal")]
    void TestHeal()
    {
        if (Application.isPlaying)
            Heal(1);
    }
}