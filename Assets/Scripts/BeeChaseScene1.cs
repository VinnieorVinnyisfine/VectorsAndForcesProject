using UnityEngine;

public class BeeChase : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float speed = 8f;
    [SerializeField] private float slowMultiplier = 0.5f;

    private float originalSpeed;
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        originalSpeed = speed;
    }

    private void FixedUpdate()
    {
        if (target == null) return;

        Vector2 direction = ((Vector2)target.position - rb.position).normalized;
        rb.linearVelocity = direction * speed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Obstacle"))
        {
            speed = originalSpeed * slowMultiplier;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Obstacle"))
        {
            speed = originalSpeed;
        }
    }
}