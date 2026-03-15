using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

[RequireComponent(typeof(Rigidbody2D))]
public class SpaceShipController : MonoBehaviour
{
    [Header("Thrust (AddForce)")]
    public float thrust = 20f;

    [Header("UI")]
    public TextMeshProUGUI statusText;

    private Rigidbody2D rb;
    private bool gameEnded = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
    }

    void FixedUpdate()
    {
        if (gameEnded) return;

        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");

        Vector2 input = new Vector2(x, y).normalized;
        rb.AddForce(input * thrust);
    }

    void Update()
    {
       if (Input.GetKeyDown(KeyCode.R))
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
}
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (gameEnded) return;

        if (collision.collider.CompareTag("Pluto"))
        {
            gameEnded = true;
            rb.linearVelocity = Vector2.zero;

            if (statusText != null)
                statusText.text = "YOU WIN!";

            Invoke(nameof(LoadNextScene), 0.5f);
            return;
        }

        if (collision.collider.CompareTag("Planet"))
        {
            gameEnded = true;
            rb.linearVelocity = Vector2.zero;

            if (statusText != null)
                statusText.text = "YOU LOSE! Press R to Restart";
        }
    }

    void LoadNextScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}