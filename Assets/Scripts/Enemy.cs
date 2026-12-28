using UnityEngine;

public class Enemy : MonoBehaviour
{
    float startX;

    void Start() { startX = transform.position.x; }

    void Update()   
    {
        float x = startX + Mathf.PingPong(Time.time, 2f) - 1f;
        transform.position = new Vector3(x, transform.position.y, 0);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.name != "Player") return;
        var rb = other.GetComponent<Rigidbody2D>();

        if (rb.velocity.y < -0.1f)   
        {
            rb.velocity = new Vector2(rb.velocity.x, 6f);
            Destroy(gameObject);
        }
        else other.GetComponent<PlayerHealth>().Damage();
    }
}