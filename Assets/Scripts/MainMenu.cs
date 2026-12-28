using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    void OnGUI()
    {
        GUI.skin.button.fontSize = 32;
        if (GUI.Button(new Rect(Screen.width / 2 - 120, Screen.height / 2 - 30, 240, 60), "Play"))
            SceneManager.LoadScene("Level1");
    }
}
