using UnityEngine;

public class Coin : MonoBehaviour
{
    public static int score = 0;   

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.name == "Player")
        {
            score++;
            Destroy(gameObject);   
        }
    }

    void OnGUI()   
    {
        GUI.skin.label.fontSize = 30;
        GUI.Label(new Rect(20, 20, 300, 50), "Score: " + score);
    }
}
