using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameUIManager : MonoBehaviour
{
    [Header("Pause")]
    public GameLoopManager gameLoopManager;
    public GameObject pausePanel;
    public Button pauseButton;
    public Button resumeButton;

    [Header("Links")]
    public FlaskMixer flaskMixer;
    public ColorRecipeDatabase recipeDatabase;

    [Header("UI")]
    public TMP_Text scoreText;
    public Image[] dropIndicators;

    [Header("Buttons")]
    public Button redButton;
    public Button yellowButton;
    public Button blueButton;
    public Button clearButton;

    [Header("GAME OVER screen")]
    public GameObject gameOverPanel;
    public TMP_Text finalScoreText;
    public Button restartButton;

    private readonly List<PigmentType> _currentDropsHistory = new List<PigmentType>();

    private void Start()
    {
        gameOverPanel.SetActive(false);

        pausePanel.SetActive(false);
        pauseButton.onClick.AddListener(() => gameLoopManager.TogglePause());
        resumeButton.onClick.AddListener(() => gameLoopManager.TogglePause());

        redButton.onClick.AddListener(() => OnPigmentPressed(PigmentType.Red));
        yellowButton.onClick.AddListener(() => OnPigmentPressed(PigmentType.Yellow));
        blueButton.onClick.AddListener(() => OnPigmentPressed(PigmentType.Blue));
        clearButton.onClick.AddListener(OnClearPressed);
        restartButton.onClick.AddListener(RestartGame);

        UpdateScore(0);
        ClearDropIndicators();
    }

    private void Update()
    {
        AnimateButtonPress(redButton, Input.GetKey(KeyCode.A));
        AnimateButtonPress(yellowButton, Input.GetKey(KeyCode.S));
        AnimateButtonPress(blueButton, Input.GetKey(KeyCode.D));
        AnimateButtonPress(clearButton, Input.GetKey(KeyCode.Space));
    }

    public void RegisterDropAdded(PigmentType type)
    {
        if (_currentDropsHistory.Count < dropIndicators.Length)
        {
            _currentDropsHistory.Add(type);
            RefreshDropIndicators();
        }
    }

    public void ClearDropIndicators()
    {
        _currentDropsHistory.Clear();
        RefreshDropIndicators();
    }

    private void RefreshDropIndicators()
    {
        for (int i = 0; i < dropIndicators.Length; i++)
        {
            if (i < _currentDropsHistory.Count)
            {
                dropIndicators[i].color = GetColorForPigment(_currentDropsHistory[i]);
            }
            else
            {
                dropIndicators[i].color = new Color(0.25f, 0.25f, 0.28f, 1f);
            }
        }
    }

    private Color GetColorForPigment(PigmentType type)
    {
        switch (type)
        {
            case PigmentType.Red: return new Color(0.95f, 0.22f, 0.25f);
            case PigmentType.Yellow: return new Color(1f, 0.85f, 0.15f);
            case PigmentType.Blue: return new Color(0.18f, 0.55f, 0.98f);
            default: return Color.white;
        }
    }

    public void UpdateScore(int newScore)
    {
        scoreText.text = $"Счёт: {newScore}";
    }

    public void ShowGameOver(int finalScore)
    {
        Debug.Log("Вызван ShowGameOver! Панель: " + (gameOverPanel != null ? gameOverPanel.name : "NULL"));
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            if (finalScoreText != null)
                finalScoreText.text = $"Игра окончена!\nВаш счёт: {finalScore}";
        }
    }


    private void OnPigmentPressed(PigmentType type) => flaskMixer.AddPigment(type);
    private void OnClearPressed() => flaskMixer.ClearFlask();
    public void SetPausePanel(bool isPaused)
    {
        if (pausePanel != null)
            pausePanel.SetActive(isPaused);
    }

    private void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void AnimateButtonPress(Button btn, bool isPressed)
    {
        if (btn == null) return;
        float targetScale = isPressed ? 0.9f : 1.0f;
        btn.transform.localScale = Vector3.Lerp(btn.transform.localScale, Vector3.one * targetScale, Time.deltaTime * 25f);
    }
}