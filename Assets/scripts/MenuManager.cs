using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene("MainScene");
    }

    public void PlayCutscene()
    {
        SceneManager.LoadScene("Cutscene");
    }

    public void OpenOptions()
    {
        Debug.Log("OPTIONS OPENED");
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("QUIT GAME");
    }
}
