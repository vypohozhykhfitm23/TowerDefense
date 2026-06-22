using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("HUD")]
    public TextMeshProUGUI moneyText;
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI waveText;
    public Button pauseButton;
    public TextMeshProUGUI pauseButtonText;

    [Header("Panels")]
    public GameObject gameOverPanel;
    public GameObject winPanel;
    public GameObject pausePanel;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        UpdateUI();
        gameOverPanel.SetActive(false);
        winPanel.SetActive(false);
        pausePanel.SetActive(false);
    }

    public void UpdateUI()
    {
        moneyText.text = "$ " + GameManager.Instance.money;
        healthText.text = "HP: " + GameManager.Instance.baseHealth;
    }

    public void UpdateWaveText(int current, int total)
    {
        waveText.text = "Wave " + current + " / " + total;
    }

    public void UpdatePauseButton(bool isPaused)
    {
        pauseButtonText.text = isPaused ? "▶" : "⏸";
    }

    public void ShowGameOver()
    {
        gameOverPanel.SetActive(true);
    }

    public void ShowWin()
    {
        winPanel.SetActive(true);
    }

    public void OnPauseButton()
    {
        GameManager.Instance.TogglePause();
        pausePanel.SetActive(GameManager.Instance.isPaused);
    }

    public void OnRestartButton()
    {
        GameManager.Instance.RestartGame();
    }
}