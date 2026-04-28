using UnityEngine;
using Spine.Unity;

public class BallMerge : MonoBehaviour
{
    public enum MoveMode { Linear, SmoothDamp, Lerp, PhysicsPhysics } // 增加物理物理模式
    [Header("移动模式切换")]
    public MoveMode currentMode = MoveMode.PhysicsPhysics;

    private bool isMerging = false;
    private Vector3 targetPos;

    [Header("通用参数")]
    public float moveSpeed = 8f;        // 物理模式下作为力的大小
    public float stopDistance = 0.25f;  // 判定聚合成功的距离

    [Header("SmoothDamp 参数")]
    public float smoothTime = 0.2f;
    private Vector3 currentVelocity = Vector3.zero;

    [Header("排斥逻辑设置")]
    public float avoidForce = 1.5f;     // 物理模式下建议加大
    public LayerMask ballLayer;

    private Rigidbody2D rb;
    private SkeletonAnimation skeletonAnimation;

    [SpineAnimation] public string moveToCenter_AnimationName;
    [SpineAnimation] public string fusion_AnimationName;

    public GameObject mergeSprite;
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        skeletonAnimation = GetComponent<SkeletonAnimation>();
        if(mergeSprite != null )
        mergeSprite.SetActive(false);
    }

    // 由管理器调用：更新鼠标当前的最新位置
    public void UpdateTarget(Vector3 newPos)
    {
        targetPos = newPos;
    }

    // 由管理器调用：开始吸引
    public void StartAttracting(Vector3 mousePos)
    {
        if (isMerging) { targetPos = mousePos; return; }

        isMerging = true;
        targetPos = mousePos;

        // --- 核心物理改动 ---
        rb.isKinematic = false;    // 开启物理，让碰撞体生效产生“对抗”
        rb.gravityScale = 0;       // 关闭重力防止聚合时掉落
        rb.drag = 15f;             // 【关键】极高阻尼，确保移动顺滑且不会炸飞
        rb.constraints = RigidbodyConstraints2D.FreezeRotation; // 禁止旋转

        // 切换到聚合专用物理层 (需在编辑器设置该层自己碰撞自己)
        // gameObject.layer = LayerMask.NameToLayer("MergingBalls");

        if (skeletonAnimation.skeleton.Data.FindAnimation(moveToCenter_AnimationName) != null)
        {
            skeletonAnimation.AnimationState.SetAnimation(0, moveToCenter_AnimationName, true);
        }
    }

    // 由管理器调用：如果中途松开鼠标
    public void StopAttracting()
    {
        isMerging = false;
        rb.velocity = Vector2.zero;
        // 这里可以加逻辑让它重新变回 Kinematic 或受重力
    }

    void FixedUpdate() // 物理驱动逻辑建议放在 FixedUpdate
    {
        if (!isMerging) return;

        ExecuteMove();

        // 距离检测
        float dist = Vector2.Distance(transform.position, targetPos);
        if (dist < stopDistance)
        {
            StartFusion();
        }
    }

    private void ExecuteMove()
    {
        // 自动计算当前半径，适配缩放
        float dynamicRadius = GetDynamicRadius() * 1.1f;

        switch (currentMode)
        {
            case MoveMode.PhysicsPhysics:
                // --- 最佳对抗感模式 ---
                // 1. 获取基础朝向向量
                Vector2 dir = (Vector2)targetPos - rb.position;

                // 2. 计算排斥偏移（仅辅助，主要靠物理碰撞）
                Vector3 separation = CalculateSeparation(dynamicRadius);

                // 3. 结合目标拉力与水平约束
                Vector2 finalDir = (dir + (Vector2)separation);
                finalDir.y *= 0.5f; // 【解决问题3】削弱Y轴，防止上下乱跳

                // 4. 应用速度
                rb.velocity = finalDir * moveSpeed;
                break;

            case MoveMode.SmoothDamp:
                // 传统程序模式
                Vector3 sep = CalculateSeparation(dynamicRadius);
                transform.position = Vector3.SmoothDamp(transform.position, targetPos + sep, ref currentVelocity, smoothTime);
                break;

            case MoveMode.Linear:
                transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
                break;
        }
    }

    private void StartFusion()
    {
        if (!isMerging) return;
        isMerging = false;

        rb.velocity = Vector2.zero;

        if (skeletonAnimation.skeleton.Data.FindAnimation(fusion_AnimationName) != null)
        {
            skeletonAnimation.AnimationState.SetAnimation(0, fusion_AnimationName, false);
        }
        GetComponent<SpineColorController>().ChangeEyeColorToPickedColor();
        if (mergeSprite != null)
            mergeSprite.SetActive(true);
        LeanTween.scale(gameObject, Vector3.zero, 0.3f)
            .setEase(LeanTweenType.easeInBack)
            .setOnComplete(() => Destroy(gameObject));
    }

    private float GetDynamicRadius()
    {
        var col = GetComponent<CircleCollider2D>();
        return col != null ? col.radius * transform.localScale.x : 0.5f;
    }

    private Vector3 CalculateSeparation(float radius)
    {
        Vector3 totalPush = Vector3.zero;
        Collider2D[] neighbors = Physics2D.OverlapCircleAll(transform.position, radius, ballLayer);

        foreach (var neighbor in neighbors)
        {
            if (neighbor.gameObject == gameObject) continue;
            Vector3 diff = transform.position - neighbor.transform.position;

            diff.y *= 0.1f; // 水平优先

            float dist = diff.magnitude;
            if (dist < radius && dist > 0.001f)
            {
                float strength = (radius - dist) / radius;
                totalPush += diff.normalized * strength * avoidForce;
            }
        }
        return totalPush;
    }
}