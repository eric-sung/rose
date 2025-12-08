using System.Collections.Generic;
using UnityEngine;

// 移动记录数据结构，用于存储每步操作的信息
[System.Serializable]
public class MoveRecord
{
    public List<ScrewData> movedScrews; // 移动的螺丝列表
    public int sourceRodId;             // 源螺丝杆ID
    public int targetRodId;             // 目标螺丝杆ID
    public int moveCount;               // 移动时的步数
    public float timestamp;             // 移动时间戳

    public MoveRecord(List<Screw> screws, ScrewRod source, ScrewRod target, int moves)
    {
        movedScrews = new List<ScrewData>();

        // 保存每个螺丝的数据
        foreach (Screw screw in screws)
        {
            movedScrews.Add(new ScrewData(screw));
        }

        sourceRodId = source.rodId;
        targetRodId = target.rodId;
        moveCount = moves;
        timestamp = Time.time;
    }
}

// 螺丝数据结构，用于保存螺丝状态
[System.Serializable]
public class ScrewData
{
    public int colorIndex;
    public string colorName;
    public Color screwColor;
    public int originalPosition; // 在源螺丝杆上的原始位置
    public int targetPosition;   // 在目标螺丝杆上的位置

    public ScrewData(Screw screw)
    {
        colorIndex = screw.GetColorIndex();
        colorName = screw.GetColorName();
        screwColor = screw.GetColor();
        originalPosition = -1; // 将在回退时设置
        targetPosition = -1;   // 将在回退时设置
    }
}