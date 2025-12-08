using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

using DG.Tweening;

// using FirstGearGames.SmoothCameraShaker;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game Settings")]
    public int currentLevel = 1;
    public int maxLevels = 50;
    public int movesLeft;
    public bool isGameOver = false;
    public bool isLevelComplete = false;
    public float countdownTime = 300f;
    public bool isTimerRuning = false;
    public float shakeAmount = 0.1f;

    [Header("References")]
    public LevelManager levelManager;
    public UIManager uiManager;
    public ParticleEffectManager particleEffectManager;
    public AudioManager audioManager;
    private Camera mainCamera;
    // public ShakeData shakeData= null;

    private Vector3 deltaPos = Vector3.zero;

    private void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        InitializeGame();

        mainCamera = Camera.main;
    }

    public void InitializeGame()
    {
        isGameOver = false;
        isLevelComplete = false;
        isTimerRuning = false;

        currentLevel = PlayerPrefs.GetInt("currentLevel", 1);

        LoadLevel(currentLevel);
        InitializeTimer();
    }

    public void LoadLevel(int levelNumber)
    {
        currentLevel = levelNumber;
        isGameOver = false;
        isLevelComplete = false;

        isTimerRuning = false;

        countdownTime = 300f;

        // Set moves based on level difficulty
        SetMovesForLevel(levelNumber);

        // Initialize level
        if (levelManager != null)
        {
            levelManager.GenerateLevel(levelNumber);
        }
        
        // 更新PlayerController中的螺丝杆列表
        PlayerController playerController = FindObjectOfType<PlayerController>();
        if (playerController != null)
        {
            // 等待一帧，确保所有螺丝杆都已生成
            StartCoroutine(UpdatePlayerControllerAfterDelay(playerController));
        }

        // Update UI
        if (uiManager != null)
        {
            uiManager.UpdateLevelText(levelNumber);
            uiManager.UpdateMovesText(movesLeft);

            string timeText = GetTimerText();
            uiManager.UpdateTimerText(timeText);
        }
    }
    
    private IEnumerator UpdatePlayerControllerAfterDelay(PlayerController playerController)
    {
        // 等待一帧，确保所有螺丝杆都已生成
        yield return null;
        
        // 更新PlayerController中的螺丝杆列表
        playerController.FindAllScrewRods();
    }

    public void SetMovesForLevel(int levelNumber)
    {
        // Base moves calculation - increases with level difficulty
        movesLeft = 20 + (levelNumber / 5) * 2;

        // Challenge levels have fewer moves
        if (levelNumber % 10 == 0) // 10, 20, 30, 40, 50
        {
            movesLeft = Mathf.Max(10, movesLeft - 5); // Challenge levels have fewer moves
        }
        else if (levelNumber % 10 == 5) // 5, 15, 25, 35, 45
        {
            movesLeft += 3; // Fun mode levels have more moves
        }
    }

    public void DecreaseMoves()
    {
        movesLeft--;
        
        if (uiManager != null)
        {
            uiManager.UpdateMovesText(movesLeft);
        }

        if (movesLeft <= 0)
        {
            GameOver();
        }
    }

    public void CheckLevelComplete()
    {
        // This will be called after each move to check if all screws are sorted by color
        if (levelManager.IsLevelComplete())
        {
            LevelComplete();
            // 相机抖动
            ShakeCamera();
            audioManager.PlayLevelCompleteSound();
        }
    }

    public void LevelComplete()
    {
        isLevelComplete = true;
        Debug.Log("LevelComplete");
        
        // Play celebration effects
        if (particleEffectManager != null)
        {
            particleEffectManager.PlayConfetti();
        }
        
        if (audioManager != null)
        {
            audioManager.PlayLevelCompleteSound();
        }

        // Show level complete UI
        if (uiManager != null)
        {
            uiManager.ShowLevelCompletePanel();
        }

        // 保存进度
        // 保存进度
        PlayerPrefs.SetInt("currentLevel", currentLevel+1);
        PlayerPrefs.Save();

        // 停止计时
        StopTimer();

        // Unlock next level if not already at max
        if (currentLevel < maxLevels)
        {
            // Save progress
            PlayerPrefs.SetInt("LastUnlockedLevel", Mathf.Max(PlayerPrefs.GetInt("LastUnlockedLevel", 1), currentLevel + 1));
            PlayerPrefs.Save();
        }
    }

    public void RodComplete(Vector3 position,Color color){
        if (particleEffectManager != null)
        {
            particleEffectManager.PlayScrewRemoveEffect(position,color);
        }
        if (audioManager != null)
        {
            audioManager.PlaySingleCompleteSound();
        }
    }

    public void GameOver()
    {
        isGameOver = true;
        
        if (audioManager != null)
        {
            audioManager.PlayGameOverSound();
        }

        // Show game over UI
        if (uiManager != null)
        {
            uiManager.ShowGameOverPanel();
        }
    }

    public void RestartLevel()
    {
        LoadLevel(currentLevel);
    }

    public void NextLevel()
    {
        if (currentLevel < maxLevels)
        {
            LoadLevel(currentLevel + 1);
        }
        else
        {
            // Game completed
            if (uiManager != null)
            {
                uiManager.ShowGameCompletedPanel();
            }
        }
    }

    public bool IsFunModeLevel(int level)
    {
        return level == 5 || level == 15 || level == 25 || level == 35 || level == 45;
    }

    public bool IsChallengeLevel(int level)
    {
        return level == 10 || level == 20 || level == 30 || level == 40 || level == 50;
    }

    public void AddExtraRod(){
        levelManager.AddExtraRod();
    }

    public void InitializeTimer(){
        string text = string.Format("{0:00}:{1:00}", Mathf.FloorToInt(countdownTime / 60), Mathf.FloorToInt(countdownTime % 60));
        uiManager.UpdateTimerText(text);
    }

    public void StartTimer()
    {
        
        if (!isTimerRuning){
            StartCoroutine(Countdown());
        }
        
        isTimerRuning = true;
    }

    public void StopTimer(){
        isTimerRuning = false;
    }


    IEnumerator Countdown()
    {
        if (!isTimerRuning){
            yield return null;
        }
        string text = GetTimerText();
        while (countdownTime > 0)
        {
            if (!isTimerRuning){
                break;
            }
            // 更新文本显示倒计时
            text = GetTimerText();
            uiManager.UpdateTimerText(text);
            yield return new WaitForSeconds(1f); // 每秒更新一次
            countdownTime -= 1; // 减少时间
        }

        if (isTimerRuning){
            text = "00:00"; // 时间结束时更新文本
            // 在这里可以添加时间结束后的逻辑，比如禁用某个功能或播放音效等
            uiManager.UpdateTimerText(text);
            GameOver();
        }
    }

    private string GetTimerText(){
        string text = string.Format("{0:00}:{1:00}", Mathf.FloorToInt(countdownTime / 60), Mathf.FloorToInt(countdownTime % 60));
        return text;
    }

    public void ShakeCamera(){
        mainCamera.DOShakePosition(0.5f, shakeAmount);
    }
}
