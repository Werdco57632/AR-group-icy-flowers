using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [Header("Respawn Location")]
    public Transform respawnPoint;

    [Header("Appearance")]
    public SpriteRenderer spriteRenderer;

    public Sprite inactiveSprite;
    public Sprite activeSprite;

    public Color inactiveColor = Color.gray;
    public Color activeColor = Color.green;

    [Header("Status")]
    public bool isActivated;

    void Start()
    {
        SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        PlayerRespawn player =
            other.GetComponentInParent<PlayerRespawn>();

        if (player == null)
            return;

        PlayerHealth health =
            player.GetComponent<PlayerHealth>();

        if (health != null && health.isDead)
            return;

        player.SetCheckpoint(this);
    }

    public Vector3 GetSpawnPosition()
    {
        if (respawnPoint != null)
            return respawnPoint.position;

        return transform.position;
    }

    public void SetActive(bool activated)
    {
        isActivated = activated;

        if (spriteRenderer == null)
            return;

        Sprite targetSprite = activated
            ? activeSprite
            : inactiveSprite;

        if (targetSprite != null)
        {
            spriteRenderer.sprite = targetSprite;
            spriteRenderer.color = Color.white;
        }
        else
        {
            spriteRenderer.color = activated
                ? activeColor
                : inactiveColor;
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;

        Gizmos.DrawWireSphere(
            GetSpawnPosition(), 0.25f
        );
    }
}