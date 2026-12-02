using UnityEngine;
using UnityEngine.SceneManagement;

public class DemoEnd : MonoBehaviour
{
    public void ReturnToTitle()
    {
        // Restore time before leaving the shop.
        Time.timeScale = 1f;

        // Return to the title screen.
        SceneManager.LoadScene("DemoTitle");
    }
}