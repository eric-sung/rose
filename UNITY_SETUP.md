# Unity配置说明文档

本文档提供了设置和配置螺丝杆分类游戏项目的详细说明。

## 系统要求

- **Unity版本**：Unity 2020.3 LTS或更高版本
- **操作系统**：Windows 10/11, macOS 10.13+, Linux
- **显卡**：支持DirectX 11或OpenGL 4.5的显卡
- **内存**：至少4GB RAM（推荐8GB或更高）

## 项目设置

### 1. 基本设置

1. 打开Unity Hub，点击"添加"按钮，选择项目文件夹
2. 在Unity编辑器中，打开 Edit > Project Settings
3. 配置以下设置：
   - **Player Settings**:
     - Company Name: [您的公司名称]
     - Product Name: 螺丝杆分类游戏
     - Version: 1.0
   - **Quality Settings**:
     - 设置默认质量级别为"High"
   - **Physics Settings**:
     - 确保重力设置为 (0, -9.81, 0)

### 2. 输入系统设置

1. 打开 Edit > Project Settings > Input Manager
2. 确保以下输入已配置：
   - **Mouse 0** (鼠标左键)：用于选择螺丝和目标位置
   - **Escape** (Esc键)：用于打开暂停菜单

### 3. 图层设置

在 Edit > Project Settings > Tags and Layers 中设置以下图层：
- **Default**：默认图层
- **UI**：UI元素
- **Screw**：螺丝对象（Layer 8）
- **ScrewRod**：螺丝杆对象（Layer 9）

## 预制体设置

### 1. 螺丝杆预制体 (ScrewRod)

1. 创建一个圆柱体 (GameObject > 3D Object > Cylinder)
2. 调整比例：Scale = (0.2, 3, 0.2)
3. 添加以下组件：
   - **Box Collider**：用于检测点击
   - **ScrewRod** 脚本
4. 设置材质：使用Assets/Materials/RodMaterial
5. 将图层设置为"ScrewRod"
6. 创建预制体：将对象拖到Assets/Prefabs文件夹中

### 2. 螺丝预制体 (Screw)

1. 创建一个圆柱体 (GameObject > 3D Object > Cylinder)
2. 调整比例：Scale = (0.4, 0.1, 0.4)
3. 旋转：Rotation = (90, 0, 0)
4. 添加以下组件：
   - **Sphere Collider**：用于检测点击
   - **Screw** 脚本
5. 将图层设置为"Screw"
6. 创建预制体：将对象拖到Assets/Prefabs文件夹中

## 场景设置

### 1. 主菜单场景 (MainMenu)

1. 创建新场景：File > New Scene
2. 添加UI画布 (GameObject > UI > Canvas)
3. 在画布中添加以下UI元素：
   - 游戏标题文本
   - 开始游戏按钮
   - 关卡选择按钮
   - 设置按钮
   - 退出按钮
4. 添加空游戏对象，附加 **UIManager** 脚本
5. 保存场景到 Assets/Scenes/MainMenu

### 2. 游戏场景 (GameScene)

1. 创建新场景：File > New Scene
2. 设置摄像机位置：Position = (0, 10, -10)，Rotation = (45, 0, 0)
3. 添加方向光：GameObject > Light > Directional Light
4. 添加以下空游戏对象，并附加相应脚本：
   - **GameManager**：附加GameManager脚本
   - **LevelManager**：附加LevelManager脚本
   - **UIManager**：附加UIManager脚本
   - **PlayerController**：附加PlayerController脚本
   - **ParticleEffectManager**：附加ParticleEffectManager脚本
   - **AudioManager**：附加AudioManager脚本
5. 添加UI画布，包含以下元素：
   - 关卡文本
   - 剩余步数文本
   - 重置按钮
   - 菜单按钮
   - 关卡完成面板（初始隐藏）
   - 游戏结束面板（初始隐藏）
6. 保存场景到 Assets/Scenes/GameScene

## 步数限制配置

步数限制是游戏的核心机制之一，通过 **GameManager** 脚本中的 `SetMovesForLevel` 方法进行配置：

```csharp
public void SetMovesForLevel(int levelNumber)
{
    // 基础步数计算 - 随着关卡难度增加
    movesLeft = 10 + (levelNumber / 5) * 2;

    // 挑战关卡步数更少
    if (levelNumber % 10 == 0) // 10, 20, 30, 40, 50
    {
        movesLeft = Mathf.Max(10, movesLeft - 5); // 挑战关卡步数减少
    }
    else if (levelNumber % 10 == 5) // 5, 15, 25, 35, 45
    {
        movesLeft += 3; // 趣味模式关卡步数增加
    }
}
```

您可以根据游戏测试调整这些数值，以确保游戏的难度曲线合理。

## 粒子效果设置

### 1. 过关撒花特效

1. 创建粒子系统：GameObject > Effects > Particle System
2. 配置粒子系统参数：
   - Duration: 3
   - Start Lifetime: 3
   - Start Speed: 5
   - Start Size: 0.1
   - Shape: Cone (Angle: 25)
   - Color over Lifetime: 使用渐变色
   - Size over Lifetime: 逐渐减小
3. 将粒子系统保存为预制体：Assets/Prefabs/ConfettiParticle

### 2. 螺丝移除特效

1. 创建粒子系统：GameObject > Effects > Particle System
2. 配置粒子系统参数：
   - Duration: 1
   - Start Lifetime: 1
   - Start Speed: 2
   - Start Size: 0.05
   - Shape: Sphere
   - Color: 根据螺丝颜色动态设置
3. 将粒子系统保存为预制体：Assets/Prefabs/ScrewRemoveParticle

## 构建设置

1. 打开 File > Build Settings
2. 添加场景到构建：
   - Assets/Scenes/MainMenu
   - Assets/Scenes/GameScene
3. 设置目标平台（PC、移动设备等）
4. 配置播放器设置：
   - 设置图标
   - 配置分辨率和全屏模式
   - 启用或禁用控制台日志
5. 点击"Build"或"Build And Run"以构建游戏

## 性能优化提示

1. **对象池**：对于频繁创建和销毁的对象（如螺丝），考虑使用对象池
2. **LOD**：如果游戏包含复杂模型，可以设置不同级别的细节
3. **批处理**：尽可能使用相同的材质，以减少绘制调用
4. **光照烘焙**：对于静态场景元素，使用烘焙光照以提高性能

## 常见问题解决

1. **游戏卡顿**：
   - 检查Update方法中的计算是否过多
   - 考虑使用协程或Job System分散计算负载
   
2. **碰撞检测问题**：
   - 确保所有可交互对象都有适当的碰撞器
   - 检查图层碰撞矩阵设置

3. **UI元素不显示**：
   - 确保Canvas设置正确（Screen Space - Overlay或Camera）
   - 检查UI元素是否在摄像机视野内

4. **脚本错误**：
   - 检查控制台错误信息
   - 确保所有引用的对象都已正确分配

## 扩展功能建议

1. **成就系统**：添加游戏成就，如"完成所有关卡"、"使用最少步数通关"等
2. **排行榜**：添加本地或在线排行榜，记录玩家成绩
3. **自定义关卡**：添加关卡编辑器，允许玩家创建自己的关卡
4. **更多道具**：增加更多类型的道具，如"撤销上一步"、"提示"等
5. **主题切换**：添加不同的视觉主题，如"太空"、"海底"等
