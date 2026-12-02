using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleScreenManager : MonoBehaviour
{
    [SerializeField] private string levelName = "Level1_official";

    [Header("Keyboard Testing")]
    [SerializeField] private bool keyboardPreview = true;

    private bool starting = false;

    private void Update()
    {
        // Allow testing without hand tracking
        if (keyboardPreview && Input.GetKeyDown(KeyCode.Return))
        {
            StartGame();
        }
    }

    // Called when the peace sign is detected
    public void StartGame()
    {
        // Prevent multiple scene loading requests
        if (starting)
            return;

        starting = true;

        Time.timeScale = 1f;

        SceneManager.LoadScene(levelName);
    }
}