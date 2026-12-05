using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TotemGameManager : MonoBehaviour
{
    [Header("Level settings")]
    public int totalTotems = 5;
    public float timeLimit = 90f;
    public string mainMenuSceneName = "SampleScene";

    [Header("UI in game mode")]
    public TMP_Text counterText;
    public TMP_Text timerText;

    [Header("Fin panel")]
    public GameObject winPanel;
    public GameObject losePanel;
    public PlayerMovement playerMovement;

    private int collectedTotems = 0;
    private float currentTime;
    private bool isGameOver = false;

    private void Start()
    {
        currentTime = timeLimit;
        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);
        UpdateUI();
    }

    private void Update()
    {
        if (isGameOver) return;

        currentTime -= Time.deltaTime;
        if (currentTime <= 0f)
        {
            currentTime = 0f;
            GameOver(false);
        }

        UpdateUI();
    }

    public void CollectTotem()
    {
        if (isGameOver) return;
        collectedTotems++;
        UpdateUI();

        if (collectedTotems >= totalTotems)
        {
            GameOver(true);
        }
    }

    private void UpdateUI()
    {
        if (counterText != null)
            counterText.text = $"Тотемы: {collectedTotems} / {totalTotems}";

        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(currentTime / 60f);
            int seconds = Mathf.FloorToInt(currentTime % 60f);
            timerText.text = $"{minutes:00}:{seconds:00}";
        }
    }

    private void GameOver(bool isWin)
    {
        isGameOver = true;

        if (isWin && winPanel != null) winPanel.SetActive(true);
        if (!isWin && losePanel != null) losePanel.SetActive(true);

        if (playerMovement != null) playerMovement.enabled = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMainScene()
    {
        SceneManager.LoadScene(mainMenuSceneName);
    }
}
