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

   
}
