using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    float moveSpeed = 5f;

    Rigidbody2D rb;

    float jumpForce = 7f;
    int maxJumps = 2;
    int jumpsRemaining;

    public int coinCount = 0;

    public GameManager gameManager;

    SpriteRenderer spriteRenderer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        jumpsRemaining = maxJumps;
        gameManager = FindAnyObjectByType<GameManager>();
    }

    void Update()
    {
        float moveInput = 0f;

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
        {
            moveInput = -1f;
        }
        else if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
        {
            moveInput = 1f;
        }

        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);

        if (Keyboard.current.spaceKey.wasPressedThisFrame && jumpsRemaining > 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpsRemaining--;
        }

        if (moveInput < 0)
        {
            spriteRenderer.flipX = false;
        }
        else if (moveInput > 0)
        {
            spriteRenderer.flipX = true;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            jumpsRemaining = maxJumps;
        }

        if (collision.gameObject.CompareTag("Coin"))
        {
            Debug.Log("Coin collected!");
            coinCount++;
            Destroy(collision.gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Water"))
        {
            gameManager.GameOver();
        }

        if(other.CompareTag("Goal") && coinCount >= 3)
        {
            gameManager.YouWin();
        }

        if (other.CompareTag("Enemy"))
        {
            gameManager.GameOver();
        }
    }
}
