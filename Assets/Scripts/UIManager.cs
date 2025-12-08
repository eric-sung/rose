using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject mainMenuPanel;
    public GameObject gamePanel;
    public GameObject levelCompletePanel;
    public GameObject gameOverPanel;
    public GameObject gameCompletedPanel;
    public GameObject pausePanel;
    
    [Header("UI Elements")]
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI movesText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timerText;
    public Button resetButton;
    public Button menuButton;
    public Button pauseButton;
    public Button startButton;
    public Button undoButton;
    
    [Header("Level Complete UI")]
    public TextMeshProUGUI levelCompleteScoreText;
    public TextMeshProUGUI levelCompleteStarsText;
    public Button nextLevelButton;
    public Button retryButton;
    public Button levelSelectButton;
    
    [Header("Game Over UI")]
    public TextMeshProUGUI gameOverScoreText;
    public Button gameOverRetryButton;
    public Button gameOverMenuButton;
    
    [Header("Level Selection")]
    public GameObject levelSelectionPanel;
    public GameObject levelButtonPrefab;
    public Transform levelButtonContainer;
    
    [Header("References")]
    private int currentScore = 0;

    [Header("Button Setting")]
    public float shrinkAmount = 0.9f;
    
    private void Start()
    {
        // Add listeners to buttons
        if (resetButton != null)
        {
            resetButton.onClick.AddListener(OnResetButtonClicked);
            // resetButton.onDeselect.AddListener(OnResetButtonUnClicked);
        }
        
        if (menuButton != null)
        {
            menuButton.onClick.AddListener(OnMenuButtonClicked);
            // menuButton.onDeselect.AddListener(OnMenuButtonUnClicked);
        }
        
        if (pauseButton != null)
        {
            pauseButton.onClick.AddListener(OnPauseButtonClicked);
        }

        if (startButton != null)
        {
            startButton.onClick.AddListener(OnStartButtonClicked);
        }

        if (undoButton != null)
        {
            undoButton.onClick.AddListener(OnUndoButtonClicked);
        }

        if (nextLevelButton != null)
        {
            nextLevelButton.onClick.AddListener(OnNextLevelButtonClicked);
        }
        
        if (retryButton != null)
        {
            retryButton.onClick.AddListener(OnRetryButtonClicked);
        }
        
        if (gameOverRetryButton != null)
        {
            gameOverRetryButton.onClick.AddListener(OnRetryButtonClicked);
        }
        
        if (gameOverMenuButton != null)
        {
            gameOverMenuButton.onClick.AddListener(OnMenuButtonClicked);
        }
        
        // Initialize UI
        ShowGamePanel();
    }
    
    public void UpdateLevelText(int level)
    {
        if (levelText != null)
        {
            levelText.text = "LEVEL:" + level + "";
        }
    }
    
    public void UpdateMovesText(int moves)
    {
        if (movesText != null)
        {
            movesText.text = "" + moves;
        }
    }

    public void UpdateTimerText(string time)
    {
        if (timerText != null)
        {
            timerText.text = time;
        }
    }
    
    public void UpdateScoreText(int score)
    {
        currentScore = score;
        
        if (scoreText != null)
        {
            scoreText.text = "" + score;
        }
    }
    
    public void ShowMainMenu()
    {
        HideAllPanels();
        
        if (mainMenuPanel != null)
        {
            mainMenuPanel.SetActive(true);
        }
    }
    
    public void ShowGamePanel()
    {
        HideAllPanels();
        
        if (gamePanel != null)
        {
            gamePanel.SetActive(true);
        }
    }
    
    public void ShowLevelCompletePanel()
    {
        if (levelCompletePanel != null)
        {
            levelCompletePanel.SetActive(true);
            
            // Update level complete UI
            if (levelCompleteScoreText != null)
            {
                levelCompleteScoreText.text = "" + currentScore;
            }
            
            // Calculate stars based on moves left
            int stars = CalculateStars();
            
            if (levelCompleteStarsText != null)
            {
                levelCompleteStarsText.text = "" + stars;
            }
        }
    }
    
    public void ShowGameOverPanel()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            
            // Update game over UI
            if (gameOverScoreText != null)
            {
                gameOverScoreText.text = "" + currentScore;
            }
        }
    }
    
    public void ShowGameCompletedPanel()
    {
        if (gameCompletedPanel != null)
        {
            gameCompletedPanel.SetActive(true);
        }
    }
    
    public void ShowPausePanel()
    {
        if (pausePanel != null)
        {
            pausePanel.SetActive(true);
            Time.timeScale = 0; // Pause the game
        }
    }
    
    public void HidePausePanel()
    {
        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
            Time.timeScale = 1; // Resume the game
        }
    }
    
    public void ShowLevelSelectionPanel()
    {
        HideAllPanels();
        
        if (levelSelectionPanel != null)
        {
            levelSelectionPanel.SetActive(true);
            
            // Generate level buttons
            GenerateLevelButtons();
        }
    }
    
    private void GenerateLevelButtons()
    {
        // Clear existing buttons
        foreach (Transform child in levelButtonContainer)
        {
            Destroy(child.gameObject);
        }
        
        // Get the highest unlocked level
        int highestUnlockedLevel = PlayerPrefs.GetInt("LastUnlockedLevel", 1);
        
        // Generate buttons for all levels
        for (int i = 1; i <= 50; i++)
        {
            GameObject buttonObj = Instantiate(levelButtonPrefab, levelButtonContainer);
            Button button = buttonObj.GetComponent<Button>();
            TextMeshProUGUI buttonText = buttonObj.GetComponentInChildren<TextMeshProUGUI>();
            
            // Set button text
            if (buttonText != null)
            {
                buttonText.text = i.ToString();
            }
            
            // Set button interactability based on unlock status
            button.interactable = (i <= highestUnlockedLevel);
            
            // Add listener
            int levelNumber = i; // Capture the current value
            button.onClick.AddListener(() => OnLevelButtonClicked(levelNumber));
        }
    }
    
    private void HideAllPanels()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (gamePanel != null) gamePanel.SetActive(false);
        if (levelCompletePanel != null) levelCompletePanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (gameCompletedPanel != null) gameCompletedPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);
        if (levelSelectionPanel != null) levelSelectionPanel.SetActive(false);
    }
    
    private int CalculateStars()
    {
        int movesLeft = GameManager.Instance.movesLeft;
        int level = GameManager.Instance.currentLevel;
        
        // Calculate total moves for this level
        int totalMoves = 10 + (level / 5) * 2;
        if (level % 10 == 0) // Challenge levels
        {
            totalMoves = Mathf.Max(10, totalMoves - 5);
        }
        else if (level % 10 == 5) // Fun mode levels
        {
            totalMoves += 3;
        }
        
        // Calculate percentage of moves left
        float percentage = (float)movesLeft / totalMoves;
        
        // Assign stars based on percentage
        if (percentage >= 0.7f) return 3;
        if (percentage >= 0.4f) return 2;
        return 1;
    }
    
    // Button event handlers
    private void OnResetButtonClicked()
    {
        GameManager.Instance.RestartLevel();
        ShrinkButton(resetButton,true);

    }

    private void OnResetButtonUnClicked()
    {
        ShrinkButton(resetButton,false);

    }
    
    private void OnMenuButtonClicked()
    {
        GameManager.Instance.AddExtraRod();
    }

    private void OnMenuButtonUnClicked()
    {
         ShrinkButton(menuButton,false);
    }
    
    private void OnPauseButtonClicked()
    {
        ShowPausePanel();
    }
    
    private void OnStartButtonClicked()
    {
        SceneManager.LoadScene("GameScene");
    }

    private void OnUndoButtonClicked()
    {
        GameManager.Instance.UndoLastMove();
        ShrinkButton(undoButton, true);
    }
    
    private void OnNextLevelButtonClicked()
    {
        GameManager.Instance.NextLevel();
        levelCompletePanel.SetActive(false);
    }
    
    private void OnRetryButtonClicked()
    {
        GameManager.Instance.RestartLevel();
        gameOverPanel.SetActive(false);
    }
    
    private void OnLevelButtonClicked(int levelNumber)
    {
        GameManager.Instance.LoadLevel(levelNumber);
        ShowGamePanel();
    }

    public void ShrinkButton(Button button,bool active)
    {
        Vector3 originalScale = transform.localScale;

        if (active){
            button.transform.localScale = new Vector3(originalScale.x * shrinkAmount, originalScale.y * shrinkAmount, originalScale.z * shrinkAmount);
        }else{
            button.transform.localScale = new Vector3(originalScale.x / shrinkAmount, originalScale.y / shrinkAmount, originalScale.z / shrinkAmount);
        }
    }

    // 更新回退按钮状态
    public void UpdateUndoButtonState()
    {
        if (undoButton != null && GameManager.Instance != null)
        {
            bool canUndo = GameManager.Instance.CanUndo();
            undoButton.interactable = canUndo;

            // 如果有回退步数，可以显示数量
            int availableSteps = GameManager.Instance.GetAvailableUndoSteps();

            // 可选：更新按钮文本来显示可用回退次数
            TextMeshProUGUI buttonText = undoButton.GetComponentInChildren<TextMeshProUGUI>();
            if (buttonText != null)
            {
                if (availableSteps > 0)
                {
                    buttonText.text = $"回退 ({availableSteps})";
                }
                else
                {
                    buttonText.text = "回退";
                }
            }
        }
    }
}
