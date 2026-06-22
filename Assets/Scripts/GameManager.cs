using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Player Stats")]
    public int money = 100;
    public int baseHealth = 10;

    [Header("State")]
    public bool isGameOver = false;
    public bool isPaused = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void AddMoney(int amount)
    {
        money += amount;
        UIManager.Instance.UpdateUI();
    }

    public bool SpendMoney(int amount)
    {
        if (money >= amount)
        {
            money -= amount;
            UIManager.Instance.UpdateUI();
            return true;
        }
        return false;
    }

    public void TakeDamage(int damage)
    {
        if (isGameOver) return;
        baseHealth -= damage;
        UIManager.Instance.UpdateUI();

        if (baseHealth <= 0) GameOver();
    }

    public void GameOver()
    {
        isGameOver = true;
        Time.timeScale = 0f;
        UIManager.Instance.ShowGameOver();
    }

    public void WinGame()
    {
        isGameOver = true;
        Time.timeScale = 0f;
        UIManager.Instance.ShowWin();
    }

    public void TogglePause()
    {
        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0f : 1f;
        UIManager.Instance.UpdatePauseButton(isPaused);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void GoToNextLevel()
    {
        Time.timeScale = 1f;
        int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextIndex >= SceneManager.sceneCountInBuildSettings)
        {
            WinGame();
        }
        else
        {
            SceneManager.LoadScene(nextIndex);
        }
    }
}