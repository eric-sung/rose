using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Selection Settings")]
    public LayerMask screwLayer;
    public LayerMask rodLayer;
    public float selectionDistance = 500f;
    public Material selectionMaterial;
    public Material normalMaterial;
    
    [Header("Movement Settings")]
    public float movementSpeed = 10f;
    public float rotationSpeed = 360f;
    public float screwInRotations = 2f; // 螺丝拧入时旋转的圈数
    public AnimationCurve movementCurve;
    public AnimationCurve rotationCurve; // 控制旋转速度的曲线
    
    [Header("Rod Detection Settings")]
    public float rodDetectionRadius = 1.5f; // 螺丝杆检测半径
    
    [Header("References")]
    private Camera mainCamera;
    private Screw selectedScrew;
    private List<Screw> selectedScrews = new List<Screw>();
    private ScrewRod targetRod;
    private bool isMoving = false;
    
    // 存储所有螺丝杆的引用，用于范围检测
    private List<ScrewRod> allScrewRods = new List<ScrewRod>();

    //是否可以拖动当前对象
    public bool isDrag = false;
    private Vector3 offset;
    
    private void Start()
    {
        mainCamera = Camera.main;
        
        // Initialize movement curve if not set
        if (movementCurve.keys.Length == 0)
        {
            movementCurve = new AnimationCurve(
                new Keyframe(0, 0, 0, 1),
                new Keyframe(1, 1, 1, 0)
            );
        }
        
        // Initialize rotation curve if not set
        if (rotationCurve.keys.Length == 0)
        {
            rotationCurve = new AnimationCurve(
                new Keyframe(0, 0, 0, 2),  // 开始时旋转较慢
                new Keyframe(0.3f, 0.5f, 1, 1), // 中间加速
                new Keyframe(0.8f, 0.9f, 0.5f, 0.5f), // 接近结束减速
                new Keyframe(1, 1, 0, 0)  // 结束时平滑停止
            );
        }
        
        // 获取场景中所有的螺丝杆
        FindAllScrewRods();
    }
    
    // 在关卡加载后，重新获取所有螺丝杆
    public void FindAllScrewRods()
    {
        allScrewRods.Clear();
        ScrewRod[] rods = FindObjectsOfType<ScrewRod>();
        allScrewRods.AddRange(rods);
    }
    
    private void Update()
    {
        // Don't process input if game is over or level is complete
        if (GameManager.Instance.isGameOver || GameManager.Instance.isLevelComplete || isMoving)
        {
            return;
        }
        
        // Handle selection and movement
        if (Input.GetMouseButtonDown(0))
        {
            HandleSelection();
            if (selectedScrew != null){
                selectedScrew.SetOriginPostion();
            }
        }
        //鼠标左键按下状态
        if (Input.GetMouseButton (0)) {
//             if (isDrag == true) {
// Debug.Log("isDrag: " + isDrag);
//                 Vector3 currentMousePos = new Vector3(Input.mousePosition.x, Input.mousePosition.y, Camera.main.nearClipPlane);
//                 Vector3 worldPoint = Camera.main.ScreenToWorldPoint(currentMousePos);
//                 worldPoint.z = 0;
//                 if (selectedScrew!=null){
//                     selectedScrew.transform.position = worldPoint + offset;
//                 } 
//             }
        }
        if (Input.GetMouseButtonUp (0)) {
            // if (isDrag){
            //     HandleSelection();
            // }
        }
    }
    
    private void HandleSelection()
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        
        if (Physics.Raycast(ray, out hit, selectionDistance))
        {
            // If we hit a screw
            Screw screw = hit.collider.GetComponent<Screw>();
            if (screw != null)
            {
                // Debug.Log("screw: " + screw.name);
                // If no screw is selected, select this one and all adjacent same-color screws
                if (selectedScrew == null)
                {
                    Screw topScrew = screw.GetRod().GetTopScrew();
                    SelectScrew(topScrew);
                }
                // If a screw is already selected, deselect it
                else
                {
                    TryMoveToRod(screw.GetRod());
                }
            }
            // If we hit a rod and have a screw selected
            else
            {
                ScrewRod rod = hit.collider.GetComponent<ScrewRod>();
                if (rod != null && selectedScrew != null)
                {
                    // Try to move the selected screws to this rod
                    TryMoveToRod(rod);
                }
                else
                {
                    // 点击了其他物体，但我们可以检查是否在任何螺丝杆的范围内
                    if (selectedScrew != null)
                    {
                        if (rod == null){
                            // 不在任何螺丝杆范围内，取消选择
                            DeselectScrews(false);
                        }
                    }else{
                        if (rod !=null){
                            // 获取最上方螺母
                            Screw topScrew = rod.GetTopScrew();
                            
                            if (topScrew !=null){
                                SelectScrew(topScrew);
                            }
                        }else{
                            // 检查点击位置是否在任何螺丝杆的范围内
                            ScrewRod nearestRod = FindNearestRodToPoint(hit.point);
                            if (nearestRod != null)
                            {
                                Screw topScrew = rod.GetTopScrew();
                                SelectScrew(topScrew);
                            }
                        }
                    }
                }
            }
        }else{
             // 不在任何螺丝杆范围内，取消选择
             DeselectScrews(false);
        }
    }
    
    // 查找距离指定点最近的螺丝杆
    private ScrewRod FindNearestRodToPoint(Vector3 point)
    {
        ScrewRod nearestRod = null;
        float nearestDistance = rodDetectionRadius; // 只考虑在检测半径内的螺丝杆
        
        foreach (ScrewRod rod in allScrewRods)
        {
            if (rod == null) continue;
            
            // 计算点到螺丝杆的水平距离（忽略Y轴）
            Vector3 rodPos = rod.transform.position;
            Vector3 flatPoint = new Vector3(point.x, 0, point.z);
            Vector3 flatRodPos = new Vector3(rodPos.x, 0, rodPos.z);
            float distance = Vector3.Distance(flatPoint, flatRodPos);
            
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestRod = rod;
            }
        }
        
        return nearestRod;
    }
    
    private void SelectScrew(Screw screw)
    {
        // 启动倒计时
        GameManager.Instance.StartTimer();
        // Get all adjacent screws of the same color
        selectedScrews = screw.GetAdjacentSameColorScrews();
        
        // Set the main selected screw
        selectedScrew = screw;

        // drageable
        isDrag = true;

        offset = screw.transform.position - Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, Camera.main.nearClipPlane));
        
        // Highlight all selected screws
        foreach (Screw s in selectedScrews)
        {
            s.SetSelected(true);
        }
        selectedScrew.SetPositionTopToRod(true);
        if (GameManager.Instance.audioManager != null)
        {
            GameManager.Instance.audioManager.PlayScrewSelectSound();
        }
    }
    
    private void DeselectScrews(bool isMove)
    {
        // Remove highlight from all selected screws
        foreach (Screw s in selectedScrews)
        {
            if (s != null)
            {
                s.SetSelected(false);
            }
        }

        Debug.Log("is move: " + isMove);

        if (selectedScrew!= null&&!isMove) {
            selectedScrew.SetPositionTopToRod(false);
            // selectedScrew.ResetOriginPostion();
        }
        
        // Clear selection
        selectedScrew = null;
        selectedScrews.Clear();
        isDrag = false;
    }
    
    private void TryMoveToRod(ScrewRod targetRod)
    {
        // Check if the selected screws can be moved to the target rod
        if (CanMoveToRod(targetRod))
        {
            // Start the movement
            StartCoroutine(MoveScrew(targetRod));
            
            // Decrease moves count
            // GameManager.Instance.DecreaseMoves();
        }else{
            // 播放音效
        if (GameManager.Instance.audioManager != null)
        {
            GameManager.Instance.audioManager.PlayScrewDisSelectSound();
        }
        // 取消选择
        DeselectScrews(false);
        }
    }
    
    private bool CanMoveToRod(ScrewRod targetRod)
    {
        // Can't move to the same rod
        if (targetRod == selectedScrew.GetRod())
        {
            return false;
        }
        
        // Check if the target rod has enough space
        if (targetRod.GetScrewCount() + selectedScrews.Count > targetRod.maxScrews)
        {
            return false;
        }
        
        // Check if the top screw on the target rod matches our color
        Screw topScrew = targetRod.GetTopScrew();
        if (topScrew != null && topScrew.GetColorIndex() != selectedScrew.GetColorIndex())
        {
            return false;
        }
        
        return true;
    }
    
    private IEnumerator MoveScrew(ScrewRod targetRod)
    {
        isMoving = true;
        
        // 播放音效
        if (GameManager.Instance.audioManager != null)
        {
            GameManager.Instance.audioManager.PlayScrewMoveSound();
        }
        
        // Remove screws from current rod (in reverse order to maintain stack integrity)
        List<Screw> screwsToMove = new List<Screw>(selectedScrews);
        ScrewRod sourceRod = selectedScrew.GetRod();
        
        // Sort screws by height (highest first)
        screwsToMove.Sort((a, b) => 
            b.transform.position.y.CompareTo(a.transform.position.y));
        
        // Remove screws from source rod
        List<Screw> removedScrews = new List<Screw>();
        foreach (Screw screw in screwsToMove)
        {
            if (sourceRod.GetTopScrew() == screw)
            {
                Screw removed = sourceRod.RemoveTopScrew();
                if (removed != null)
                {
                    removedScrews.Add(removed);
                    removed.transform.SetParent(null); // Detach from rod
                }
            }
        }
        
        // Animate the movement of each screw
        List<Vector3> targetPositions = new List<Vector3>();
        List<Quaternion> startRotations = new List<Quaternion>();
        
        // 保存初始旋转状态并设置中间点位置（螺丝移动的弧线路径）
        List<Vector3> midPositions = new List<Vector3>();
        
        // Calculate target positions on the new rod
        int startPosition = targetRod.GetScrewCount();
        for (int i = 0; i < removedScrews.Count; i++)
        {
            // 保存初始旋转
            startRotations.Add(removedScrews[i].transform.rotation);
            
            // Calculate world position for final destination
            Vector3 localPos = new Vector3(0, (startPosition + i) * targetRod.screwSpacing, 0);
            Vector3 worldPos = targetRod.transform.TransformPoint(localPos);
            targetPositions.Add(worldPos);
            
            // 计算中间点位置（弧线路径）
            Vector3 startPos = removedScrews[i].transform.position;
            Vector3 midPos = Vector3.Lerp(startPos, worldPos, 0.5f);
            // 添加一些高度，创建抛物线效果
            midPos.y += 1.0f;
            midPositions.Add(midPos);
        }
        
        // 第一阶段：移动到目标螺丝杆上方
        float moveDuration = 0.1f;
        float moveTimer = 0;
        
        // Store initial positions
        List<Vector3> startPositions = new List<Vector3>();
        foreach (Screw screw in removedScrews)
        {
            startPositions.Add(screw.transform.position);
        }
        
        // 移动到螺丝杆上方
        while (moveTimer < moveDuration)
        {
            moveTimer += Time.deltaTime;
            float t = moveTimer / moveDuration;
            float curvedT = movementCurve.Evaluate(t);
            
            // 使用贝塞尔曲线实现弧线移动
            for (int i = 0; i < removedScrews.Count; i++)
            {
                // 二次贝塞尔曲线：B(t) = (1-t)²P₀ + 2(1-t)tP₁ + t²P₂
                float oneMinusT = 1f - curvedT;
                Vector3 position = oneMinusT * oneMinusT * startPositions[i] + 
                                  2f * oneMinusT * curvedT * midPositions[i] + 
                                  curvedT * curvedT * new Vector3(targetPositions[i].x, targetPositions[i].y + 0.5f, targetPositions[i].z);
                
                removedScrews[i].transform.position = position;
                
                // 在移动过程中稍微旋转，增加动感
                removedScrews[i].transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
            }
            
            yield return null;
        }
        
        // 第二阶段：旋转并下降，模拟螺丝拧入效果
        float screwInDuration = 0.1f;
        float screwInTimer = 0;
        
        // 记录螺丝旋转开始位置
        List<Vector3> screwInStartPositions = new List<Vector3>();
        for (int i = 0; i < removedScrews.Count; i++)
        {
            screwInStartPositions.Add(removedScrews[i].transform.position);
        }
        
        // 旋转并下降
        while (screwInTimer < screwInDuration)
        {
            screwInTimer += Time.deltaTime;
            float t = screwInTimer / screwInDuration;
            float rotationT = rotationCurve.Evaluate(t); // 使用旋转曲线
            float positionT = movementCurve.Evaluate(t); // 使用移动曲线
            
            for (int i = 0; i < removedScrews.Count; i++)
            {
                // 计算当前旋转角度
                float rotationAngle = 360f * screwInRotations * rotationT;
                
                // 设置旋转 - 围绕Y轴旋转模拟拧螺丝
                removedScrews[i].transform.rotation = startRotations[i] * Quaternion.Euler(0, rotationAngle, 0);
                
                // 同时下降到最终位置
                removedScrews[i].transform.position = Vector3.Lerp(
                    screwInStartPositions[i],
                    targetPositions[i],
                    positionT
                );
            }
            
            yield return null;
        }
        
        // 确保所有螺丝都在最终位置
        for (int i = 0; i < removedScrews.Count; i++)
        {
            removedScrews[i].transform.position = targetPositions[i];
        }
        
        // 添加螺丝到目标螺丝杆
        for (int i = 0; i < removedScrews.Count; i++)
        {
            targetRod.AddScrew(removedScrews[i], startPosition + i);
        }
        
        // 播放拧紧音效
        if (GameManager.Instance.audioManager != null)
        {
            GameManager.Instance.audioManager.PlayScrewTightenSound();
        }
        
        // 取消选择螺丝
        DeselectScrews(true);

        // 检查单个螺丝是否完成
        if (targetRod.IsRodComplete())   
        {
            // 播放螺丝完成音效
            // if (GameManager.Instance.audioManager != null)
            // {
            //     GameManager.Instance.audioManager.PlayScrewCompleteSound();
            // }
            // 获取颜色
            Screw screw = targetRod.GetTopScrew();
            //播放粒子效果
            Vector3 ePos = screw.transform.position;
            ePos.y +=3;
            GameManager.Instance.RodComplete(ePos,screw.screwColor);
        }
        // 记录移动历史
        GameManager.Instance.RecordMove(removedScrews, sourceRod, targetRod);

        // 检查关卡是否完成
        GameManager.Instance.CheckLevelComplete();

        isMoving = false;

         
    }
}
