using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Goal : MonoBehaviour
{
    [Header("Win UI (optional)")]
    [SerializeField] private TMP_Text winText;

    [Header("Next Scene")]
    [SerializeField] private int nextSceneBuildIndex = -1; 
    [SerializeField] private float delay = 0.8f;

    private bool won;

    private void Awake()
    {
        if (winText != null) winText.gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (won) return;

        if (!other.CompareTag("Player")) return;

        won = true;

        if (winText != null)
        {
            winText.gameObject.SetActive(true);
            winText.text = "YOU WIN!";
        }

        var controller = other.GetComponent<PlayerPlatformerController>();
        if (controller != null) controller.enabled = false;

        var rb = other.GetComponent<Rigidbody2D>();
        if (rb != null) rb.linearVelocity = Vector2.zero;

        Invoke(nameof(LoadNext), delay);
    }

    private void LoadNext()
    {
        if (nextSceneBuildIndex >= 0)
            SceneManager.LoadScene(nextSceneBuildIndex);
        else
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}