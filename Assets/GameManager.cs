using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject gameOverScreen;

    private bool isGameOver = false;

    public void GameOver()
    {
        if (isGameOver) return;
        isGameOver = true;

        gameOverScreen.SetActive(true);
        Time.timeScale = 0f; // หยุดเกม
        Debug.Log("Game Over");
    }

    public void RestartGame()
    {
        Time.timeScale = 1f; // กลับมาเล่นต่อได้
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
