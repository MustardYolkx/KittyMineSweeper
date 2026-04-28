using Spine.Unity;
using UnityEngine;

public class BallSquash : MonoBehaviour
{
    private Rigidbody2D rb;
    private SkeletonAnimation skeletonAnimation;
    private bool isStuck = false;

    [Header("分裂后的排斥设置")]
    public float socialDistance = 0.5f; // 理想的间距
    public float correctionTime = 0.3f; // 挪动的时间

    public LayerMask ballLayer;
    private Vector2 originScale;
    [SpineAnimation] public string idleAnimationName = "idle"; // 在面板选择待机动画
    [SpineAnimation] public string impactAnimationName = "impact"; // 如果有撞击动画

    void Awake()
    {
        originScale = transform.localScale;
        rb = GetComponent<Rigidbody2D>();
        skeletonAnimation = GetComponent<SkeletonAnimation>();

        // 初始状态：可以禁用 Spine 的自动更新，或者让它处于暂停状态
        skeletonAnimation.enabled = false;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isStuck && collision.gameObject.CompareTag("Environment"))
        {
            StickToSurface(collision);
        }
    }

    void StickToSurface(Collision2D collision)
    {
        isStuck = true;

        // 1. 物理锁定
        rb.velocity = Vector2.zero;
        rb.isKinematic = true;

        // 2. 视觉挤压动画 (程序驱动)
        Vector2 hitNormal = collision.contacts[0].normal;
        Vector3 squashScale = CalculateSquashScale(hitNormal);

        // 先执行程序缩放
        LeanTween.scale(gameObject, squashScale, 0.1f)
            .setEase(LeanTweenType.easeOutQuad)
            .setOnComplete(() => {

                // 3. 动画接力：恢复原始缩放并开启 Spine
                LeanTween.scale(gameObject, originScale, 0.15f)
                    .setEase(LeanTweenType.easeOutBack)
                    .setOnComplete(() => {
                        EnableSpineAnimation();
                        StartPositionCorrection();
                    });
            });

        
    }

    void EnableSpineAnimation()
    {
        skeletonAnimation.enabled = true; // 激活 Spine 组件

        // 4. 播放 Spine 动画
        // 如果有专门的“落地恢复”动画，先播放它，再循环 idle
        var track = skeletonAnimation.AnimationState.SetAnimation(0, idleAnimationName, true);

        // 细节：让 Spine 动画的播放起点随机化，防止所有小球动画完全同步（显得死板）
        track.TrackTime = Random.Range(0f, 1f);
    }
    // 在之前的 StickToSurface 逻辑链条末尾调用此方法
    void StartPositionCorrection()
    {
        // 1. 检测附近的小球
        // 建议只检测同样已经“进入静止状态”的小球，避免和飞在空中的球打架
        Collider2D[] neighbors = Physics2D.OverlapCircleAll(transform.position, socialDistance, ballLayer);

        Vector3 correctionDir = Vector3.zero;
        int overlapCount = 0;

        foreach (var neighbor in neighbors)
        {
            if (neighbor.gameObject == gameObject) continue;

            float dist = Vector3.Distance(transform.position, neighbor.transform.position);
            if (dist < socialDistance)
            {
                // 计算逃离方向：从邻居指向自己
                Vector3 diff = transform.position - neighbor.transform.position;
                // 距离越近，推力权重越大
                correctionDir += diff.normalized * (socialDistance - dist);
                overlapCount++;
            }
        }

        // 2. 如果重叠了，执行平滑挪动
        if (overlapCount > 0)
        {
            Vector3 targetPos = transform.position + correctionDir;

            // 使用 LeanTween 挪开，避免生硬
            LeanTween.move(gameObject, targetPos, correctionTime)
                .setEase(LeanTweenType.easeOutCubic)
                .setOnComplete(() => {
                    // 挪完后可以再次检查，或者直接开启待机 Spine 动画
                    EnableSpineAnimation();
                });
        }
        else
        {
            EnableSpineAnimation();
        }
    }
    Vector3 CalculateSquashScale(Vector2 normal)
    {
        return Mathf.Abs(normal.y) > Mathf.Abs(normal.x)
            ? new Vector3(1.2f*originScale.x, 0.7f * originScale.y, 1f)
            : new Vector3(0.7f * originScale.x, 1.2f * originScale.y, 1f);
    }
}