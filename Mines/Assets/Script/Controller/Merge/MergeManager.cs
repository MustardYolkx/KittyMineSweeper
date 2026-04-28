using UnityEngine;
using System.Collections.Generic;
using System.Linq; // 引入用于计算中心点

public class MergeManager : MonoBehaviour
{
    [Header("Settings")]
    public float detectionRadius = 5f;
    public float requiredHoldTime = 1.5f; // 需按住的时长
    public GameObject mainBodyPrefab;
    public LayerMask ballLayer;

    private List<BallMerge> activeBalls = new List<BallMerge>();
    private float holdTimer = 0f;
    private bool isMerging = false; // 是否已经进入不可逆的合并过程
    private Vector3 mergeCenter; // 合并的中心点

    void Update()
    {
        // 如果正在执行不可逆合并，跳过输入检测
        if (isMerging)
        {
            CheckAllBallsMerged();
            return;
        }

        HandleInput();
    }

    void HandleInput()
    {
        if (Input.GetMouseButton(0))
        {
            holdTimer += Time.deltaTime;

            // 1. 达到时长，触发合并
            if (holdTimer >= requiredHoldTime)
            {
                StartFinalMerge();
            }
            else
            {
                // 2. 未达到时长前，可以保持普通的吸引预览效果（可选）
                Vector3 mousePos = GetMouseWorldPos();
                PreviewAttract(mousePos);
            }
        }
        else if (Input.GetMouseButtonUp(0))
        {
            // 松开按键，重置计时和状态
            holdTimer = 0f;
            StopPreview();
        }
    }

    // 预览吸引（可以被打断）
    void PreviewAttract(Vector3 pos)
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(pos, detectionRadius, ballLayer);
        foreach (var col in colliders)
        {
            BallMerge ball = col.GetComponent<BallMerge>();
            if (ball != null && !activeBalls.Contains(ball))
            {
                activeBalls.Add(ball);
            }
        }

        foreach (var ball in activeBalls)
        {
            if (ball != null) ball.UpdateTarget(pos);
        }
    }

    // 停止预览
    void StopPreview()
    {
        foreach (var ball in activeBalls)
        {
            if (ball != null) ball.StopAttracting();
        }
        activeBalls.Clear();
    }

    // 核心逻辑：开始不可逆的合并
    void StartFinalMerge()
    {
        activeBalls.RemoveAll(item => item == null);

        if (activeBalls.Count == 0)
        {
            holdTimer = 0; // 没球就不触发
            return;
        }

        isMerging = true;

        // 计算当前所有球的平均中心点作为合并终点
        mergeCenter = Vector3.zero;
        foreach (var ball in activeBalls)
        {
            mergeCenter += ball.transform.position;
        }
        mergeCenter /= activeBalls.Count;

        // 让所有球全速冲向中心点
        foreach (var ball in activeBalls)
        {
            if (ball != null)
            {
                // 这里假设 BallMerge 脚本里有处理“合并中”的逻辑
                // 我们给每个球一个微小的偏移防止重叠计算错误
                Vector3 target = mergeCenter + (Vector3)Random.insideUnitCircle * 0.1f;
                ball.StartAttracting(target);
            }
        }
    }

    void CheckAllBallsMerged()
    {
        // 移除已经销毁（合并掉）的球
        activeBalls.RemoveAll(item => item == null);

        // 如果球全部消失了
        if (activeBalls.Count == 0)
        {
            ShowMainBody();
            ResetManager();
        }
        else
        {
            // 强制所有剩下的球继续向中心点靠拢（防止位置偏移）
            foreach (var ball in activeBalls)
            {
                if (ball != null) ball.UpdateTarget(mergeCenter);
            }
        }
    }

    void ShowMainBody()
    {
        GameObject mainBody = Instantiate(mainBodyPrefab, mergeCenter, Quaternion.identity);
        Vector3 targetScale = mainBody.transform.localScale;
        mainBody.transform.localScale = Vector3.zero;
        LeanTween.scale(mainBody, targetScale, 0.5f).setEase(LeanTweenType.easeOutElastic);
    }

    void ResetManager()
    {
        isMerging = false;
        holdTimer = 0f;
        activeBalls.Clear();
    }

    Vector3 GetMouseWorldPos()
    {
        Vector3 pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        pos.z = 0;
        return pos;
    }
}