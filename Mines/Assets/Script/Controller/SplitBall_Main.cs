using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class SplitBall_Main : MonoBehaviour
{
    public GameObject ballPrefab; // 子球预制体
    public int ballCount = 8;     // 分裂数量
    public float explosionForce = 5f; // 爆发力
    public float animationTime = 0.3f; // 缩放动画时间
    public float miniBallSize = 0.8f;
    [SpineAnimation] public string splitAirAnimation;

    private Vector3 originScale;

    private bool isSplit = false;
    void Update()
    {
        if (!isSplit)
        {
            // 模拟点击物体
            if (Input.GetMouseButtonDown(0))
            {
                Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);

                if (hit.collider != null && hit.collider.gameObject == gameObject)
                {
                    PerformSplit();
                }
            }
        }

    }

    void PerformSplit()
    {
        isSplit= true;
        originScale = transform.localScale;
        // 1. 主体缩放动画（先稍微缩小再消失，增加“积攒能量”的感觉）
        LeanTween.scale(gameObject, originScale * 0.6f, 0.1f).setOnComplete(() =>
        {
            SpawnMiniBalls();
            gameObject.SetActive(false); // 隐藏主体
        });
    }

    //void SpawnMiniBalls()
    //{
    //    for (int i = 0; i < ballCount; i++)
    //    {
    //        GameObject ball = Instantiate(ballPrefab, transform.position, Quaternion.identity);
    //        ball.transform.localScale = Vector3.zero;

    //        Vector2 miniball_size = new Vector2(miniBallSize, miniBallSize);
    //        // 视觉上的弹出感
    //        LeanTween.scale(ball, miniball_size, 0.4f).setEase(LeanTweenType.easeOutBack);

    //        Rigidbody2D rb = ball.GetComponent<Rigidbody2D>();

    //        // 计算散开方向：不仅是左右，给一个向上的力 (Vector2.up)
    //        float angle = Random.Range(0f, 180f); // 只往上方180度散开
    //        Vector2 dir = Quaternion.Euler(0, 0, angle) * Vector2.right;

    //        // 增加一个随机的爆发力，配合高 Drag，会产生“喷涌而出又迅速落地”的效果
    //        float randomForce = Random.Range(explosionForce * 0.8f, explosionForce * 1.2f);
    //        rb.AddForce(dir * randomForce, ForceMode2D.Impulse);

    //        // 关键点：给一个小小的随机旋转，增加生动感
    //        rb.AddTorque(Random.Range(-10f, 10f), ForceMode2D.Impulse);
    //    }
    //}
    void SpawnMiniBalls()
    {
        for (int i = 0; i < ballCount; i++)
        {
            GameObject ball = Instantiate(ballPrefab, transform.position, Quaternion.identity);

            // --- 核心修复：确保物理属性正确 ---
            Rigidbody2D rb = ball.GetComponent<Rigidbody2D>();
            rb.isKinematic = false;    // 确保不是动力学模式，才能受重力影响
            rb.gravityScale = 2.0f;     // 提高重力感，让下落更干脆
            rb.drag = 1.0f;             // 空气阻力，防止飞太远
            rb.angularDrag = 5.0f;      // 高旋转阻尼，防止疯狂旋转


            //Set sorting layer

            var skeletonAnimation = ball.GetComponent<SkeletonAnimation>();
            skeletonAnimation.enabled = true;
            // 修改 Sorting Layer 名字
            skeletonAnimation.GetComponent<MeshRenderer>().sortingLayerName = "MiniBall";

            // 修改 Order in Layer (数字越大越靠前)
            // 比如给分裂的小球随机一个层级，防止视觉闪烁
            skeletonAnimation.GetComponent<MeshRenderer>().sortingOrder = i;

            //Set start animation
            skeletonAnimation.Initialize(true);

            // --- 赋予随机颜色 ---
            var colorCtrl = ball.GetComponent<SpineColorController>();
            if (colorCtrl != null) colorCtrl.ApplyRandomColor();

            skeletonAnimation.AnimationState.SetAnimation(0, splitAirAnimation, false);
            skeletonAnimation.AnimationState.Apply(skeletonAnimation.Skeleton);


            Vector2 miniball_size = new Vector2(miniBallSize, miniBallSize);
            // 视觉弹出效果
            ball.transform.localScale = Vector3.zero;
            LeanTween.scale(ball, miniball_size, 0.4f).setEase(LeanTweenType.easeOutBack);

            // --- 修复方向逻辑：向上半圆散开 ---
            // 限制在 30 到 150 度之间，确保小球是“向上喷发”然后受重力落下
            float angle = Random.Range(30f, 150f);
            Vector2 dir = Quaternion.Euler(0, 0, angle) * Vector2.right;

            float randomForce = Random.Range(explosionForce * 0.8f, explosionForce * 1.2f);
            rb.AddForce(dir * randomForce, ForceMode2D.Impulse);

            // 给予极小的随机旋转，或者干脆不加
            rb.AddTorque(Random.Range(-1f, 1f), ForceMode2D.Impulse);
        }
    }
}