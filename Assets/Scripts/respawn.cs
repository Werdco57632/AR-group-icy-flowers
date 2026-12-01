using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    private Vector3 spawnPosition;
    private Rigidbody rb;

    public Checkpoint currentCheckpoint;

    void Awake()
    {
        spawnPosition = transform.position;
        rb = GetComponent<Rigidbody>();
    }

    public void SetCheckpoint(Checkpoint checkpoint)
    {
        if (checkpoint == null ||
            currentCheckpoint == checkpoint)
            return;

        // Deactivate the previous checkpoint.
        if (currentCheckpoint != null)
            currentCheckpoint.SetActive(false);

        currentCheckpoint = checkpoint;

        // Save the new respawn location.
        spawnPosition = checkpoint.GetSpawnPosition();

        currentCheckpoint.SetActive(true);

        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayCheckpoint();

        Debug.Log("CHECKPOINT GET!");
    }

    public void Respawn()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        rb.position = spawnPosition;

        Debug.Log("HERE I COME SAN FRANCISCO");
    }
}