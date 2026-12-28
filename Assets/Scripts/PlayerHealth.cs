using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public static int hp = 3;
    Rigidbody2D rb;
    Vector3 safePos;   
    float safeUntil;    
    bool gameOver;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        safePos = transform.position;
        Time.timeScale = 1;
    }

    void Update()
    {
        if (Mathf.Abs(rb.velocity.y) < 0.01f && Ground(-0.6f) && Ground(0.6f))
            safePos = transform.position;

        if (transform.position.y < -10)   
        {
            Damage();
            Respawn();
        }
    }

    bool Ground(float dx)  
    {
        Vector2 from = transform.position + Vector3.right * dx;
        foreach (var hit in Physics2D.RaycastAll(from, Vector2.down, 1.2f))
            if (!hit.collider.isTrigger && hit.collider.gameObject != gameObject)
                return true;
        return false;
    }

    public void Damage()
    {
        if (gameOver || Time.time < safeUntil) return;
        hp--;
        safeUntil = Time.time + 1.5f;

        if (hp <= 0)
        {
            gameOver = true;
            Time.timeScale = 0;   
        }
        else Respawn();
    }

    void Respawn()
    {
        rb.velocity = Vector2.zero;
        transform.position = safePos;
    }

    void OnGUI()
    {
        GUI.skin.label.fontSize = 40;
        GUI.color = Color.red;
        GUI.Label(new Rect(20, 10, 200, 60), new string('♥', Mathf.Max(hp, 0)));
        GUI.color = Color.white;
        GUI.Label(new Rect(20, 60, 300, 60), "Score: " + Coin.score);

        if (!gameOver) return;

        float x = Screen.width / 2 - 120, y = Screen.height / 2 - 100;
        GUI.Box(new Rect(x - 20, y - 20, 280, 220), "");
        GUI.Label(new Rect(x, y, 260, 60), "GAME OVER");
        GUI.skin.button.fontSize = 28;

        if (GUI.Button(new Rect(x, y + 70, 240, 50), "Restart"))
            Load(SceneManager.GetActiveScene().name);
        if (GUI.Button(new Rect(x, y + 130, 240, 50), "Menu"))
            Load("MainMenu");
    }

    void Load(string scene)
    {
        hp = 3;
        Coin.score = 0;
        Time.timeScale = 1;
        SceneManager.LoadScene(scene);
    }
}