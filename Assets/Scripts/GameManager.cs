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

    [Header("Undo Settings")]
    public int maxUndoSteps = 10; // 最大回退步数
    public bool canUndo = true;   // 是否允许回退

    [Header("References")]
    public LevelManager levelManager;
    public UIManager uiManager;
    public ParticleEffectManager particleEffectManager;
    public AudioManager audioManager;
    private Camera mainCamera;
    // public ShakeData shakeData= null;

    private Vector3 deltaPos = Vector3.zero;

    // 移动历史记录系统
    private Stack<MoveRecord> moveHistory = new Stack<MoveRecord>();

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

        // 清空移动历史
        ClearMoveHistory();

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

        // 清空移动历史
        ClearMoveHistory();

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
            uiManager.UpdateUndoButtonState();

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
        // 清空移动历史记录
        ClearMoveHistory();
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

    // 记录移动历史
    public void RecordMove(List<Screw> movedScrews, ScrewRod sourceRod, ScrewRod targetRod)
    {
        MoveRecord record = new MoveRecord(movedScrews, sourceRod, targetRod, movesLeft);
        moveHistory.Push(record); 

        // 限制历史记录数量
        if (moveHistory.Count > maxUndoSteps)
        {
            // 移除最旧的记录
            Stack<MoveRecord> tempStack = new Stack<MoveRecord>();
            List<MoveRecord> records = new List<MoveRecord>(moveHistory);

            // 移除最旧的记录
            records.RemoveAt(records.Count - 1);

            // 重新构建堆栈
            for (int i = records.Count - 1; i >= 0; i--)
            {
                tempStack.Push(records[i]);
            }

            moveHistory = tempStack;
        }

        // 更新UI中回退按钮状态
        if (uiManager != null)
        {
            uiManager.UpdateUndoButtonState();
        }
    }

    // 回退上一步操作
    public void UndoLastMove()
    {
        if (!canUndo || moveHistory.Count == 0 || isGameOver || isLevelComplete)
        {
            return;
        }

        MoveRecord lastMove = moveHistory.Pop();

        // 找到源和目标螺丝杆
        ScrewRod sourceRod = FindScrewRodById(lastMove.sourceRodId);
        ScrewRod targetRod = FindScrewRodById(lastMove.targetRodId);

        if (sourceRod == null || targetRod == null)
        {
            Debug.LogError("无法找到源或目标螺丝杆进行回退操作");
            return;
        }

        // 执行回退移动
        StartCoroutine(UndoMoveCoroutine(lastMove, targetRod, sourceRod));
    }

    private IEnumerator UndoMoveCoroutine(MoveRecord record, ScrewRod currentRod, ScrewRod originalRod)
    {
        // 播放回退音效
        if (audioManager != null)
        {
            audioManager.PlayUndoSound();
        }

        // 获取需要回退的螺丝（按位置倒序，从上到下）
        List<Screw> screwsToUndo = new List<Screw>();
        List<int> positions = new List<int>();

        for (int i = record.movedScrews.Count - 1; i >= 0; i--)
        {
            ScrewData screwData = record.movedScrews[i];

            // 在当前螺丝杆上找到对应的螺丝
            Screw screw = currentRod.GetTopScrew();
            if (screw != null)
            {
                screwsToUndo.Add(screw);

                // 移除螺丝
                currentRod.RemoveTopScrew();
                screw.transform.SetParent(null);
            }
        }

        // 延迟一帧确保螺丝被正确移除
        yield return null;

        // 将螺丝移回原螺丝杆
        for (int i = 0; i < screwsToUndo.Count; i++)
        {
            Screw screw = screwsToUndo[i];
            // Debug.Log($"回退移动螺丝: {screw.GetColorName()}");

            // 计算目标位置
            int targetPosition = originalRod.GetScrewCount();

            // 添加回原螺丝杆
            originalRod.AddScrew(screw, targetPosition);

            // 播放放置音效
            if (audioManager != null && i == screwsToUndo.Count - 1)
            {
                audioManager.PlayScrewTightenSound();
            }
        }

        // 恢复步数
        movesLeft = record.moveCount;
        if (uiManager != null)
        {
            uiManager.UpdateMovesText(movesLeft);
        }

        // 更新回退按钮状态
        if (uiManager != null)
        {
            uiManager.UpdateUndoButtonState();
        }

        // 重新检查关卡完成状态
        CheckLevelComplete();
    }

    private ScrewRod FindScrewRodById(int rodId)
    {
        ScrewRod[] allRods = FindObjectsOfType<ScrewRod>();
        foreach (ScrewRod rod in allRods)
        {
            if (rod.rodId == rodId)
            {
                return rod;
            }
        }
        return null;
    }

    private Screw FindScrewByData(ScrewRod rod, ScrewData data)
    {
        List<Screw> screws = rod.GetScrews();
        foreach (Screw screw in screws)
        {
            if (screw != null &&
                screw.GetColorIndex() == data.colorIndex &&
                screw.GetColorName() == data.colorName)
            {
                return screw;
            }
        }
        return null;
    }

    // 清空移动历史
    public void ClearMoveHistory()
    {
        moveHistory.Clear();

        if (uiManager != null)
        {
            uiManager.UpdateUndoButtonState();
        }
    }

    // 检查是否可以回退
    public bool CanUndo()
    {
        return canUndo && moveHistory.Count > 0 && !isGameOver && !isLevelComplete;
    }

    // 获取可回退步数
    public int GetAvailableUndoSteps()
    {
        return moveHistory.Count;
    }
}
