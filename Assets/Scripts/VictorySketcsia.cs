using UnityEngine;

public class VictorySounds : MonoBehaviour
{
    public AudioSource audioSource;

    public AudioClip driftSound;
    public AudioClip jumpSound;
    public AudioClip landingSound;
    public AudioClip thumbsUpSound;

    public void PlayDrift()
    {
        audioSource.PlayOneShot(driftSound);
    }

    public void PlayJump()
    {
        audioSource.Stop();
        audioSource.PlayOneShot(jumpSound);
    }

    public void PlayLanding()
    {
        audioSource.Stop();
        audioSource.PlayOneShot(landingSound);
    }

    public void PlayThumbsUp()
    {
        audioSource.PlayOneShot(thumbsUpSound);
    }
}