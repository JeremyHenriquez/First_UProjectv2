using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void playGame()
    {
        SceneManager.LoadScene("Scene 1");
    }
    public void goSettings()
    {
        SceneManager.LoadScene("Settings Menu");
    }
    public void goInstructions()
    {
        SceneManager.LoadScene("Instructions");
    }
    public void goStart()
    {
        SceneManager.LoadScene("Starting Menu");
    }
}
