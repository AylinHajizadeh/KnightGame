using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void Play()   // دکمه PLAY
    {
        SceneManager.LoadScene("Level1");
    }

    public void Exit()   // دکمه EXIT
    {
        Application.Quit();  
    }
}