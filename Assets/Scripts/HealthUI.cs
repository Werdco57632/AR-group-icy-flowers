using UnityEngine;
using System.Collections.Generic;

public class HealthUI : MonoBehaviour
{
    [Header("References")]
    public PlayerHealth playerHealth;
    public Transform iconContainer;

    [Header("Prefabs")]
    public GameObject heartPrefab;
    public GameObject coloredPencilPrefab;

    private List<GameObject> icons =
        new List<GameObject>();

    private int previousHealth = -1;
    private int previousPencils = -1;

    void Update()
    {
        if (playerHealth == null)
            return;

        if (previousHealth != playerHealth.currentHealth ||
            previousPencils != playerHealth.coloredPencils)
        {
            RefreshHealthUI();
        }
    }

    public void RefreshHealthUI()
    {
        if (playerHealth == null ||
            iconContainer == null ||
            heartPrefab == null ||
            coloredPencilPrefab == null)
            return;

        // Remove previous icons
        foreach (GameObject icon in icons)
        {
            if (icon != null)
            {
                icon.SetActive(false);
                Destroy(icon);
            }
        }

        icons.Clear();

        // Display regular hearts
        for (int i = 0; i < playerHealth.currentHealth; i++)
        {
            GameObject heart = Instantiate(
                heartPrefab, iconContainer
            );

            icons.Add(heart);
        }

        // Display colored pencils after hearts
        for (int i = 0; i < playerHealth.coloredPencils; i++)
        {
            GameObject pencil = Instantiate(
                coloredPencilPrefab, iconContainer
            );

            icons.Add(pencil);
        }

        previousHealth = playerHealth.currentHealth;
        previousPencils = playerHealth.coloredPencils;
    }
}