using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class Scene3Manager : MonoBehaviour
{
    public void OnRestart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public TextMeshProUGUI statusText;

    bool gameEnded = false;

    void Start()
    {
        statusText.text = "Drag and release";
    }

    void Update()
    {
        if (gameEnded && Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    public void Win()
    {
        if (gameEnded) return;
        gameEnded = true;

        statusText.text = "YOU WIN";
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void Lose()
    {
        if (gameEnded) return;
        gameEnded = true;

        statusText.text = "YOU LOSE";
    }

    public bool IsEnded()
    {
        return gameEnded;
    }
}