using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerPlatformerController : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;

    [Header("Move (AddForce)")]
    [SerializeField] private float moveForce = 35f;
    [SerializeField] private float maxSpeed = 7f;
    [SerializeField] private float linearDrag = 6f;

    [Header("Jump")]
    [SerializeField] private float jumpImpulse = 9f;
    [SerializeField] private float groundCheckRadius = 0.18f;

    [Header("Lose Condition")]
    [SerializeField] private float loseY = -6f;

    private Vector2 moveInput;
    private bool jumpPressed;
    private bool lost = false;

    private void Reset()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Awake()
    {
        if (rb == null) rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (lost) return;

        if (transform.position.y < loseY)
        {
            lost = true;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    private void FixedUpdate()
    {
        if (lost) return;

        MoveWithForce();
        ApplyDragWhenNoInput();
        ClampHorizontalSpeed();
        TryJump();
    }

    private void MoveWithForce()
    {
        float x = moveInput.x;
        rb.AddForce(Vector2.right * x * moveForce, ForceMode2D.Force);
    }

    private void ApplyDragWhenNoInput()
    {
        rb.linearDamping = (Mathf.Abs(moveInput.x) < 0.01f) ? linearDrag : 0f;
    }

    private void ClampHorizontalSpeed()
    {
        Vector2 v = rb.linearVelocity;
        if (Mathf.Abs(v.x) > maxSpeed)
        {
            v.x = Mathf.Sign(v.x) * maxSpeed;
            rb.linearVelocity = v;
        }
    }

    private void TryJump()
    {
        if (!jumpPressed) return;

        jumpPressed = false;

        if (!IsGrounded()) return;

        Vector2 v = rb.linearVelocity;
        if (v.y < 0f) v.y = 0f;
        rb.linearVelocity = v;

        rb.AddForce(Vector2.up * jumpImpulse, ForceMode2D.Impulse);
    }

    private bool IsGrounded()
    {
        if (groundCheck == null) return false;
        return Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    public void OnMove(UnityEngine.InputSystem.InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    public void OnJump(UnityEngine.InputSystem.InputValue value)
    {
        if (value.isPressed) jumpPressed = true;
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }

    public void OnRestart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}