using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public PlayerMovement player;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI gameOverText;
    public TextMeshProUGUI restartText;
    public TextMeshProUGUI youWinText;
    

    bool isGameOver = false;

    void Start()
    {
        Time.timeScale = 1f;
        isGameOver = false;
        gameOverText.gameObject.SetActive(false);
        restartText.gameObject.SetActive(false);
    }

    void Update()
    {
        scoreText.text = "Coins: " + player.coinCount;

        if (isGameOver && Keyboard.current.rKey.wasPressedThisFrame)
        {
            RestartGame();
        }
    }

    public void GameOver()
    {
        isGameOver = true;
        gameOverText.gameObject.SetActive(true);
        restartText.gameObject.SetActive(true);

        player.enabled = false;
    }

    void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void YouWin()
{
    isGameOver = true;

    youWinText.gameObject.SetActive(true);
    restartText.gameObject.SetActive(true);

    player.enabled = false;
}
}