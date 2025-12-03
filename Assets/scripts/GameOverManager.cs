using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameOverManager : MonoBehaviour
{
    public static GameOverManager Instance;

    public GameObject gameOverScreen;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // Make sure the game isn't frozen when restarting
        Time.timeScale = 1f;
    }

    public void ShowGameOver()
    {
        gameOverScreen.SetActive(true);

        // Freeze the game AFTER a short delay so the death animation plays
        StartCoroutine(FreezeAfterDelay());
    }

    private IEnumerator FreezeAfterDelay()
    {
        yield return new WaitForSecondsRealtime(0.7f);
        Time.timeScale = 0f;
    }

    void Update()
    {
        // Restart the game when 'R' is pressed
        if (gameOverScreen.activeSelf && Input.GetKeyDown(KeyCode.R))
        {
            RestartGame();
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
