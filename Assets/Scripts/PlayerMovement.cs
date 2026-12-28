using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;     
    public float jumpForce = 8f;  
    private Rigidbody2D rb;
    private bool onGround;        

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        
        float x = Input.GetAxisRaw("Horizontal");
        GetComponent<Animator>().Play(x != 0 ? "Run" : "Idle");

        if (x != 0) GetComponent<SpriteRenderer>().flipX = x < 0;
        rb.velocity = new Vector2(x * speed, rb.velocity.y);

        if (Input.GetKeyDown(KeyCode.Space) && onGround)
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
    }

    void OnCollisionStay2D(Collision2D c)
    {
        if (c.GetContact(0).normal.y > 0.5f) onGround = true;
    }

    void OnCollisionExit2D(Collision2D c)
    {
        onGround = false;
    }
}