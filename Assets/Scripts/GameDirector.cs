using UnityEngine;
using TMPro;

public class GameDirector : MonoBehaviour
{
    [Header("遊戲設定")]
    [SerializeField] private float timeRemaining = 60f;

    [Header("物件參照")]
    [SerializeField] private PlayerController player;
    [SerializeField] private TMP_Text moneyText;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private GameObject gameOverUI;

    private int currentMoney = 0;
    public bool IsGameOver { get; private set; } = false;

    private void OnEnable()
    {
        if (player != null)
        {
            player.OnCoinCaught += AddMoney;
        }
    }

    private void OnDisable()
    {
        if (player != null)
        {
            player.OnCoinCaught -= AddMoney;
        }
    }

    private void Start()
    {
        Time.timeScale = 1f;
        if (gameOverUI != null) gameOverUI.SetActive(false);
        UpdateUI();
    }

    private void Update()
    {
        if (IsGameOver) return;

        timeRemaining -= Time.deltaTime;
        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            EndGame();
        }

        UpdateTimerUI();
    }

    private void AddMoney(int amount)
    {
        if (IsGameOver) return;
        currentMoney += amount;
        UpdateMoneyUI();
    }

    private void EndGame()
    {
        IsGameOver = true;
        UpdateTimerUI();
        if (gameOverUI != null) gameOverUI.SetActive(true);
        Time.timeScale = 0f; // 凍結時間以停止所有移動與物理運算
    }

    private void UpdateUI()
    {
        UpdateMoneyUI();
        UpdateTimerUI();
    }

    private void UpdateMoneyUI()
    {
        if (moneyText != null)
        {
            moneyText.text = $"Money: ${currentMoney}";
        }
    }

    private void UpdateTimerUI()
    {
        if (timerText != null)
        {
            timerText.text = $"Time: {Mathf.CeilToInt(timeRemaining)}s";
        }
    }
}