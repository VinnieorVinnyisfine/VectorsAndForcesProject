using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHitRestart : MonoBehaviour
{
    private bool isGameOver = false;

    private void HandleHit(GameObject otherObject)
    {
        if (isGameOver) return;

        if (otherObject.CompareTag("Bee"))
        {
            isGameOver = true;

            var ui = FindFirstObjectByType<UIStatus>();
            if (ui != null)
                ui.SetMessage("YOU LOSE! Press R to restart");
        }

        if (otherObject.CompareTag("Goal"))
        {
            isGameOver = true;

            var ui = FindFirstObjectByType<UIStatus>();
            if (ui != null)
                ui.SetMessage("YOU WIN!");

            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        HandleHit(other.gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        HandleHit(collision.gameObject);
    }

    public void OnRestart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}