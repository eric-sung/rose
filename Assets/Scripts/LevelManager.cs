using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [Header("Level Settings")]
    public int currentLevel;
    public int totalScrewRods;
    public int maxScrewsPerRod = 5; // 固定每个螺丝杆上最多放置5个螺丝
    public float rodSpacing = 2.0f;
    public float rodSpacingY = 3.0f;
    public float screwSpacing = 0.5f;
    public float baseY = 0f;
    public int lineNum = 4; 

    [Header("Screw Colors")]
    public Color[] screwColors;
    public string[] colorNames = { "红色", "黄色", "绿色", "蓝色", "青色", "紫色", "粉色", "橙色", "银色" };
    
    [Header("Prefabs")]
    public GameObject screwRodPrefab;
    public GameObject screwPrefab;
    
    [Header("References")]
    private List<ScrewRod> screwRods = new List<ScrewRod>();
    private List<Screw> screws = new List<Screw>();

    // For fun mode levels (5, 15, 25, 35, 45)
    private bool isFunMode;
    private int extraRods = 1;
    private bool isColorMode;

    private void Start()
    {
        // Initialize colors if not set in inspector
        if (screwColors == null || screwColors.Length == 0)
        {
            InitializeDefaultColors();
        }
    }

    private void InitializeDefaultColors()
    {
        screwColors = new Color[9];
        screwColors[0] = Color.red;                                  // 红色
        screwColors[1] = Color.yellow;                               // 黄色
        screwColors[2] = Color.green;                                // 绿色
        screwColors[3] = Color.blue;                                 // 蓝色
        screwColors[4] = new Color(0, 1, 1);                         // 青色
        screwColors[5] = new Color(0.5f, 0, 0.5f);                   // 紫色
        screwColors[6] = new Color(1, 0.5f, 0.5f);                   // 粉色
        screwColors[7] = new Color(1, 0.5f, 0);                      // 橙色
        screwColors[8] = new Color(0.75f, 0.75f, 0.75f);             // 银色
    }

    public void GenerateLevel(int level)
    {
        currentLevel = level;
        ClearLevel();
        
        // Determine if this is a fun mode level
        isFunMode = GameManager.Instance.IsFunModeLevel(level);
        
        // Determine if this is a challenge level
        bool isChallenge = GameManager.Instance.IsChallengeLevel(level);
        
        // Calculate number of colors to use based on level
        // 根据关卡难度调整颜色种类
        int baseColors = 2; // 基础颜色数量
        if (level >1){
            baseColors = 5;
        }
        
        // 每十关增加一种颜色
        int additionalColors = level / 10;
        
        // 挑战关卡颜色更多
        if (isChallenge) {
            additionalColors += 1;
        }
        
        // 趣味模式颜色稍少
        if (isFunMode) {
            additionalColors = Mathf.Max(0, additionalColors - 1);
        }
        
        int colorsToUse = Mathf.Min(baseColors + additionalColors, screwColors.Length);

        // Debug.Log("color to use"+colorsToUse);
        
        // Calculate number of screw rods (colors + 1 + any extra rods from rewards)
        // extraRods = PlayerPrefs.GetInt("ExtraRods", 0);

        // 关卡大于1时，额外螺丝杆数量为2
        if (level > 1){
            extraRods = 2;
        }

        
        totalScrewRods = colorsToUse + extraRods;
        
        // 螺丝杆上最多放置5个螺丝，不再根据关卡难度动态调整
        maxScrewsPerRod = 5;
        
        // Generate screw rods
        GenerateScrewRods(colorsToUse,isColorMode);
        
        // Generate screws with appropriate distribution
        GenerateScrews(colorsToUse, isChallenge);
    }

    private void GenerateScrewRods(int colorsToUse, bool isColorMode)
    {
        // Position rods in a circle or line based on count
        float angleStep = 360f / totalScrewRods;
        float radius = totalScrewRods * 0.5f;
        
        for (int i = 0; i < totalScrewRods; i++)
        {
            float angle = i * angleStep;
            Vector3 position;
            
            // Line formation for fewer rods
            position = GetRodPosition(i);

            int colorIndex =0;
            Color color = new Color(1, 1, 1); ;
            string colorName = "";
            if (isColorMode){
                colorIndex = i;
                color = screwColors[colorIndex];
                colorName = colorNames[colorIndex];
            }
            
            GameObject rodObj = Instantiate(screwRodPrefab, position, Quaternion.identity, transform);
            ScrewRod rod = rodObj.GetComponent<ScrewRod>();
            rod.Initialize(i, maxScrewsPerRod,colorIndex,color,colorName);
            screwRods.Add(rod);
        }
    }

    private Vector3 GetRodPosition(int i){
        // 0-2 之间取值
        int line = i % lineNum;
        float x = line * rodSpacing - (lineNum - 1) * rodSpacing * 0.5f;
        float y = -Mathf.Floor(i/lineNum) * rodSpacingY + baseY;
        
        return new Vector3(x, y, 0); 
    }

    private void GenerateScrewRodOne()
    {
        Vector3 position = GetRodPosition(totalScrewRods-1);
        // 生成一个螺丝杆
        GameObject rodObj = Instantiate(screwRodPrefab, position, Quaternion.identity, transform);
        ScrewRod rod = rodObj.GetComponent<ScrewRod>();
        rod.Initialize(0, maxScrewsPerRod,0,new Color(0, 1, 1),"");
        screwRods.Add(rod);
    }

    private void GenerateScrews(int colorsToUse, bool isChallenge)
    {
        // Create a list to track how many screws of each color we need
        int[] screwsPerColor = new int[colorsToUse];
        int totalScrews = 0;
        
        // Calculate how many screws of each color based on difficulty
        for (int i = 0; i < colorsToUse; i++)
        {
            // 每种颜色的螺丝数量固定为5个
            int count = 5;
            
            screwsPerColor[i] = count;
            totalScrews += count;
        }
        
        // Create a list of all screws we need to distribute
        List<int> screwColorIndices = new List<int>();
        for (int i = 0; i < colorsToUse; i++)
        {
            for (int j = 0; j < screwsPerColor[i]; j++)
            {
                screwColorIndices.Add(i);
            }
        }
        
        // Shuffle the list for random distribution
        ShuffleList(screwColorIndices);
        
        // Distribute screws among rods
        int screwIndex = 0;
        // First, ensure each rod has at least one screw (except the last one which can be empty)
        for (int i = 0; i < screwRods.Count - extraRods; i++)
        {
            if (screwIndex < screwColorIndices.Count)
            {
                int colorIndex = screwColorIndices[screwIndex];
                AddScrewToRod(screwRods[i], colorIndex, 0);
                screwIndex++;
            }
        }
        // Then distribute remaining screws randomly
        while (screwIndex < screwColorIndices.Count)
        {
            // Pick a random rod
            int rodIndex = Random.Range(0, screwRods.Count-extraRods);
            ScrewRod rod = screwRods[rodIndex];
            
            // If the rod isn't full, add a screw
            if (rod.GetScrewCount() < maxScrewsPerRod)
            {
                int colorIndex = screwColorIndices[screwIndex];
                AddScrewToRod(rod, colorIndex, rod.GetScrewCount());
                screwIndex++;
            }
        }
        
        // For fun mode levels, hide lower screws
        if (isFunMode)
        {
            foreach (ScrewRod rod in screwRods)
            {
                rod.SetFunMode(true);
            }
        }
    }

    private void AddScrewToRod(ScrewRod rod, int colorIndex, int position)
    {
        GameObject screwObj = Instantiate(screwPrefab, Vector3.zero, Quaternion.identity);
        Screw screw = screwObj.GetComponent<Screw>();
        
        // Initialize the screw with color
        screw.Initialize(colorIndex, screwColors[colorIndex], colorNames[colorIndex]);
        
        // Add to rod at position
        rod.AddScrew(screw, position);
        
        // Add to our tracking list
        screws.Add(screw);
    }

    private void ShuffleList<T>(List<T> list)
    {
        int n = list.Count;
        while (n > 1)
        {
            n--;
            int k = Random.Range(0, n + 1);
            T value = list[k];
            list[k] = list[n];
            list[n] = value;
        }
    }

    public void ClearLevel()
    {
        // Destroy all screw rods and screws
        foreach (ScrewRod rod in screwRods)
        {
            if (rod != null)
            {
                Destroy(rod.gameObject);
            }
        }
        
        screwRods.Clear();
        
        // Clear screws list (screws are children of rods, so they're already destroyed)
        screws.Clear();
    }

    public bool IsLevelComplete()
    {
        // Check if all rods have screws of the same color
        foreach (ScrewRod rod in screwRods)
        {
            if (!rod.AreScrewsSameColor())
            {
                return false;
            }
            // 数量不是5个并且不是0个
            if (rod.GetScrewCount() != maxScrewsPerRod && rod.GetScrewCount() != 0)
            {
                return false;
            }
        }
        
        return true;
    }

    public void AddExtraRod()
    {
        totalScrewRods++;
        extraRods++;

        GenerateScrewRodOne();
    }

    public int GetTotalScrewCount()
    {
        return screws.Count;
    }

    public int GetColorCount()
    {
        return screwColors.Length;
    }
}
