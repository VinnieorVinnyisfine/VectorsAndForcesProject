using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerDrag : MonoBehaviour
{
    private Rigidbody2D rb;
    private Vector2 startPos;
    private Vector2 dragPos;
    private bool isDragging = false;

    [Header("Launch Settings")]
    public float power = 5f;

    [Header("Lose Condition")]
    public float loseY = -10f;

    [Header("UI")]
    public TextMeshProUGUI powerText;
    public TextMeshProUGUI angleText;

    private Scene3Manager manager;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        startPos = transform.position;

        manager = FindFirstObjectByType<Scene3Manager>();

        if (powerText != null) powerText.text = "Power: 0";
        if (angleText != null) angleText.text = "Angle: 0";
    }

    void Update()
    {
        if (manager != null && manager.IsEnded()) return;

        if (transform.position.y < loseY)
        {
            if (manager != null) manager.Lose();
        }
    }

    void OnMouseDown()
    {
        if (manager != null && manager.IsEnded()) return;

        isDragging = true;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        startPos = rb.position;
    }

    void OnMouseDrag()
    {
        if (!isDragging) return;
        if (manager != null && manager.IsEnded()) return;
        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        dragPos = new Vector2(mouseWorld.x, mouseWorld.y);

        UpdatePowerAndAngle();
    }

    void OnMouseUp()
    {
        if (!isDragging) return;
        if (manager != null && manager.IsEnded()) return;

        Vector2 direction = startPos - dragPos;
        rb.AddForce(direction * power, ForceMode2D.Impulse);

        isDragging = false;

        if (powerText != null) powerText.text = "Power: 0";
        if (angleText != null) angleText.text = "Angle: 0";
    }

    private void UpdatePowerAndAngle()
    {
        Vector2 dragVector = dragPos - startPos;
        float currentPower = dragVector.magnitude * power;
        float angle = Mathf.Atan2(-dragVector.y, -dragVector.x) * Mathf.Rad2Deg;
        if (angle < 0f) angle += 360f;
        if (powerText != null)
            powerText.text = "Power: " + currentPower.ToString("F0");
        if (angleText != null)
            angleText.text = "Angle: " + angle.ToString("F0");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (manager != null && manager.IsEnded()) return;

        if (other.CompareTag("Target"))
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            if (manager != null) manager.Win();
        }
    }

    public void OnRestart(InputValue value)
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}