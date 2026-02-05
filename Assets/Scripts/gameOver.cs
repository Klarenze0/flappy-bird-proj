using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOver : MonoBehaviour
{
    private GameObject gameOverPanel;
    [SerializeField] private bool pauseTimeOnGameOver = true;

    private bool isGameOver = false;

    private void Awake()
    {
        if (gameOverPanel == null)
        {
            Canvas canvas = FindObjectOfType<Canvas>();
            if (canvas != null)
            {
                Transform gameUITransform = canvas.transform.Find("GameUI");
                if (gameUITransform != null)
                {
                    gameOverPanel = gameUITransform.gameObject;
                }
                else
                {
                    Debug.LogError("GameUI not found under Canvas!");
                }
            }
            else
            {
                Debug.LogError("No Canvas found in scene!");
            }
        }
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isGameOver) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            TriggerGameOver();
        }
    }

    public void TriggerGameOver()
    {
        isGameOver = true;

        gameOverPanel?.SetActive(true);

        if (pauseTimeOnGameOver)
            Time.timeScale = 0f;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

}
