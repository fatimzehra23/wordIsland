// using UnityEngine;

// public class PlayerController : MonoBehaviour
// {
//     public float moveSpeed = 5f;
//     public float jumpForce = 7f;
//     private Rigidbody2D rb;

//     private bool isGrounded = true; // Simple check au sol

//     void Start() 
//     {
//         rb = GetComponent<Rigidbody2D>();
//     }

//     void Update() 
//     {
//         float moveX = Input.GetAxis("Horizontal");

//         // Déplacement horizontal
//         rb.linearVelocity = new Vector2(moveX * moveSpeed, rb.linearVelocity.y);

//         // Saut
//         if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
//         {
//             rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
//             isGrounded = false;
//         }
//     } 

//     // Détection d'atterrissage simple
//     private void OnCollisionEnter2D(Collision2D collision)
//     {
//         if (collision.contacts[0].normal.y > 0.5f)
//         {
//             isGrounded = true;
//         }
//     }
// }
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 7f;
    public float doubleJumpForce = 5f; // Usually slightly lower than the first jump
    public float gravityScale = 2f;
    
    private Rigidbody2D rb;
    private bool isGrounded = true;
    private bool canDoubleJump = false;
    
    void Start() 
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = gravityScale;
    }
    
    void Update() 
    {
        float moveX = Input.GetAxis("Horizontal");
        
        // Horizontal movement
        rb.linearVelocity = new Vector2(moveX * moveSpeed, rb.linearVelocity.y);
        
        // Jump logic
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // First jump when grounded
            if (isGrounded)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                isGrounded = false;
                canDoubleJump = true;
                Debug.Log("First jump!");
            }
            // Double jump when in the air and double jump is available
            else if (canDoubleJump)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, doubleJumpForce);
                canDoubleJump = false;
                Debug.Log("Double jump!");
            }
        }
    }
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Check if the contact is from below (ground)
        if (collision.contacts[0].normal.y > 0.5f)
        {
            isGrounded = true;
            canDoubleJump = false; // Reset double jump ability when landing
            Debug.Log("Player grounded!");
        }
    }
}
