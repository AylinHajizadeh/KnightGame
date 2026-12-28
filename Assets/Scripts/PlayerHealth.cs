using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public static int hp = 3;

    void Update()
    {
        if (transform.position.y < -10)  
        {
            Damage();
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    public void Damage()
    {
        hp--;
        if (hp <= 0)  
        {
            hp = 3;
            Coin.score = 0;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    void OnGUI()
    {
        GUI.skin.label.fontSize = 30;
        GUI.Label(new Rect(20, 20, 400, 50), "HP: " + hp + "   Score: " + Coin.score);
    }
}