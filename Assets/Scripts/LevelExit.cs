using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelExit : MonoBehaviour
{
    public string nextLevel;   

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.name == "Player")
            SceneManager.LoadScene(nextLevel);
    }
}