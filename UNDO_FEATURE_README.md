# 回退功能实现说明

## 功能概述

为螺丝杆分类游戏添加了完整的回退（Undo）功能，允许玩家回退最近的操作，提高游戏体验和容错性。

## 核心特性

### 1. 移动历史记录系统
- **MoveRecord.cs**: 存储每步操作的详细信息
  - 移动的螺丝列表及属性
  - 源螺丝杆和目标螺丝杆ID
  - 操作时的步数
  - 时间戳记录

### 2. 智能回退管理
- **最大回退步数**: 可配置（默认10步）
- **自动清理**: 超出限制时自动移除最旧记录
- **状态检查**: 只在合适时机允许回退

### 3. 完整的UI集成
- **回退按钮**: 动态显示可用回退次数
- **状态更新**: 按钮启用/禁用状态自动管理
- **视觉反馈**: 按钮点击缩放效果

## 新增文件

1. **MoveRecord.cs**
   - 移动记录数据结构
   - 螺丝数据保存和恢复

2. **UndoTest.cs** (可选)
   - 测试脚本，用于开发调试
   - 支持快捷键测试回退功能

## 修改的文件

### 1. GameManager.cs
```csharp
// 新增属性
public int maxUndoSteps = 10;
public bool canUndo = true;
private Stack<MoveRecord> moveHistory;

// 新增方法
- RecordMove() - 记录移动历史
- UndoLastMove() - 执行回退操作
- ClearMoveHistory() - 清空历史记录
- CanUndo() - 检查是否可回退
- GetAvailableUndoSteps() - 获取可回退步数
```

### 2. PlayerController.cs
- 在螺丝移动完成后调用 `GameManager.Instance.RecordMove()`

### 3. UIManager.cs
```csharp
// 新增UI元素
public Button undoButton;

// 新增方法
- OnUndoButtonClicked() - 回退按钮点击事件
- UpdateUndoButtonState() - 更新回退按钮状态
```

### 4. AudioManager.cs
```csharp
// 新增音效
public string undoSound = "Undo";
public void PlayUndoSound() // 播放回退音效
```

## 使用方法

### 1. 在Unity编辑器中设置

1. **添加回退按钮**:
   - 在游戏界面添加一个Button
   - 设置Button文本为"回退"
   - 将Button拖拽到UIManager的undoButton字段

2. **配置音效**:
   - 在AudioManager中添加名为"Undo"的音效
   - 设置适当的音频剪辑和音量

3. **调整参数**:
   - 在GameManager中设置maxUndoSteps
   - 启用/禁用canUndo选项

### 2. 运行时操作

- **点击回退按钮**: 回退最近一次操作
- **按钮状态**: 显示可用回退次数 (如 "回退 (3)")
- **自动禁用**: 无历史记录时按钮自动禁用

### 3. 回退时机限制

以下情况下无法回退:
- 游戏已结束 (isGameOver = true)
- 关卡已完成 (isLevelComplete = true)
- 回退功能被禁用 (canUndo = false)
- 没有移动历史记录

## 技术实现细节

### 1. 数据结构
```csharp
[System.Serializable]
public class MoveRecord
{
    public List<ScrewData> movedScrews; // 移动的螺丝数据
    public int sourceRodId;             // 源螺丝杆ID
    public int targetRodId;             // 目标螺丝杆ID
    public int moveCount;               // 移动时的步数
    public float timestamp;             // 时间戳
}
```

### 2. 回退算法
1. 获取最近的移动记录
2. 找到对应的源和目标螺丝杆
3. 按相反顺序将螺丝移回原位
4. 恢复移动时的步数
5. 更新UI状态
6. 重新检查关卡完成条件

### 3. 状态同步
- 每次移动后自动记录历史
- 每次回退后更新UI状态
- 关卡重置时清空历史记录

## 性能考虑

- **内存管理**: 限制历史记录数量，避免内存占用过大
- **查找效率**: 使用ID快速查找螺丝杆，避免线性搜索
- **异步操作**: 回退使用协程，避免阻塞主线程

## 测试建议

1. **基本功能测试**:
   - 移动螺丝后点击回退
   - 连续移动多次后逐次回退
   - 超过最大回退步数限制

2. **边界条件测试**:
   - 无历史记录时点击回退
   - 游戏结束后尝试回退
   - 关卡完成后尝试回退

3. **UI状态测试**:
   - 按钮文本显示正确
   - 按钮启用/禁用状态正确
   - 步数显示正确

## 扩展可能

1. **重做功能**: 可以在回退基础上实现重做(Redo)功能
2. **快捷键支持**: 添加Ctrl+Z快捷键支持
3. **历史记录可视化**: 显示详细的操作历史
4. **性能优化**: 对于复杂关卡，可以优化数据结构

## 注意事项

1. **螺丝ID唯一性**: 确保每个螺丝杆有唯一ID用于回退定位
2. **数据一致性**: 回退操作必须完全还原到移动前状态
3. **特殊关卡**: 趣味模式关卡需要正确处理螺丝可见性
4. **音效配置**: 确保回退音效文件存在且正确配置

## 故障排除

1. **回退按钮不工作**: 检查Button组件是否正确连接到UIManager
2. **找不到螺丝杆**: 确认所有螺丝杆都有正确的rodId设置
3. **UI状态不更新**: 检查UIManager的UpdateUndoButtonState调用时机
4. **音效不播放**: 确认AudioManager中的undoSound配置正确

通过这个实现，玩家现在可以安全地尝试不同的策略，并在出错时回退操作，大大提升了游戏的容错性和用户体验。