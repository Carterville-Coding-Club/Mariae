using UnityEngine;

// An optimized 2D movement and jumping controller for a player in Unity
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovementController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 250f;
    [SerializeField] private float jumpForce = 12f;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Vector2 groundCheckSize = new Vector2(0.5f, 0.1f);

    private Rigidbody2D rb;
    private float playerInput;
    private bool isJumpRequested;
    private bool isGrounded;

    // Cache the transform component for a tiny performance gain
    private Transform myTransform;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        myTransform = transform;
    }

    void Update()
    {
        // Gather input in Update to ensure no keystrokes are missed
        playerInput = Input.GetAxisRaw("Horizontal");

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            isJumpRequested = true;
        }

        // Only swap sprite scale if there is actual movement input
        if (playerInput != 0)
        {
            SwapSprite();
        }
    }

    void FixedUpdate()
    {
        // 1. Check if the player is touching the ground
        isGrounded = Physics2D.OverlapBox(groundCheck.position, groundCheckSize, 0f, groundLayer);

        // 2. Move horizontally while preserving the existing Y-velocity (Fixes Gravity)
        rb.linearVelocity = new Vector2(playerInput * speed * Time.fixedDeltaTime, rb.linearVelocity.y);

        // 3. Handle Jumping
        if (isJumpRequested)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isJumpRequested = false;
        }
    }

    private void SwapSprite()
    {
        Vector3 localScale = myTransform.localScale;
        
        // Use the sign of playerInput to determine direction without nested if-statements
        float targetXScale = Mathf.Sign(playerInput) * Mathf.Abs(localScale.x);

        // Optimization: Only modify transform if the scale actually needs to change
        if (!Mathf.Approximately(localScale.x, targetXScale))
        {
            myTransform.localScale = new Vector3(targetXScale, localScale.y, localScale.z);
        }
    }

    // Optional: Visualizes the ground check box in the Unity Editor
    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(groundCheck.position, groundCheckSize);
        }
    }
}
