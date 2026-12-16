using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    [SerializeField] private GameObject gameOverPanel;

    private void Awake()
    {
        // Make sure the Game Over UI starts hidden and game time is running
        Time.timeScale = 1f;
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }

    // Hook this into your Player's Health -> OnDeath () event
    public void ShowGameOver()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        // Pause gameplay in the background
        Time.timeScale = 0f;
    }

    // Hook this into your Restart Button -> OnClick ()
    public void RestartGame()
    {
        // Always reset Time.timeScale before reloading the scene
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Hook this into your Quit Button -> OnClick ()
    public void QuitGame()
    {
        Debug.Log("Quitting game...");
        Application.Quit();

#if UNITY_EDITOR
        // Also stops Play mode when testing inside the Unity Editor
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}