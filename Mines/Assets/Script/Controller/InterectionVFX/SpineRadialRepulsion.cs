using UnityEngine;
using Spine.Unity;
using System.Collections.Generic;

public class SpineVolumeConservingDeform : MonoBehaviour
{
    public SkeletonAnimation skeletonAnimation;
    public Transform ballCenter;

    [Header("自动获取设置")]
    public string bonePrefix = "target";

    [Header("物理参数")]
    public float effectRadius = 3.5f; // 建议调大一点，给补偿区留出空间
    public float compressStrength = 1.8f; // 凹陷强度
    public float compensationStrength = 1.2f; // 补偿凸起的强度
    public float springSpeed = 10f;

    [Header("体积补偿曲线")]
    // 关键点建议：
    // (0, -1) -> 核心压缩
    // (0.5, 0.8) -> 峰值补偿（肉挤出来的地方）
    // (1, 0) -> 边缘回归
    public AnimationCurve volumeCurve = AnimationCurve.EaseInOut(0, -1, 1, 0);

    private List<Spine.Bone> bones = new List<Spine.Bone>();
    private List<Vector2> originalLocalPositions = new List<Vector2>();

    void Start()
    {
        if (skeletonAnimation == null) skeletonAnimation = GetComponent<SkeletonAnimation>();
        if (ballCenter == null) ballCenter = transform;

        bones.Clear();
        originalLocalPositions.Clear();

        foreach (var bone in skeletonAnimation.Skeleton.Bones)
        {
            if (bone.Data.Name.StartsWith(bonePrefix))
            {
                bones.Add(bone);
                originalLocalPositions.Add(new Vector2(bone.X, bone.Y));
            }
        }
    }

    void Update()
    {
        if (bones.Count == 0 || Camera.main == null) return;

        Vector3 mousePos = GetMouseWorldPosition();

        for (int i = 0; i < bones.Count; i++)
        {
            var bone = bones[i];
            Vector3 boneWorldPos = transform.TransformPoint(new Vector3(bone.WorldX, bone.WorldY, 0));

            float distToMouse = Vector3.Distance(mousePos, boneWorldPos);
            float normalizedDist = Mathf.Clamp01(distToMouse / effectRadius);

            if (normalizedDist < 1.0f)
            {
                // 获取曲线定义的形变因子
                float factor = volumeCurve.Evaluate(normalizedDist);
                Vector2 finalOffset = Vector2.zero;

                // 计算径向向量（骨骼相对于球心的方向）
                Vector2 radialDir = ((Vector2)(boneWorldPos - ballCenter.position)).normalized;

                if (factor < 0)
                {
                    // 【压缩区】向球心塌陷
                    finalOffset = -radialDir * Mathf.Abs(factor) * compressStrength;
                }
                else
                {
                    // 【补偿区】
                    // 这里不仅是简单的排斥，而是沿着径向向外“溢出”
                    // 这样能模拟出体积被挤到旁边的效果
                    finalOffset = radialDir * factor * compensationStrength;
                }

                // 应用偏移（转换回本地空间）
                Vector2 localOffset = transform.InverseTransformVector(finalOffset);
                bone.X = originalLocalPositions[i].x + localOffset.x;
                bone.Y = originalLocalPositions[i].y + localOffset.y;
            }
            else
            {
                // 平滑回弹
                bone.X = Mathf.Lerp(bone.X, originalLocalPositions[i].x, Time.deltaTime * springSpeed);
                bone.Y = Mathf.Lerp(bone.Y, originalLocalPositions[i].y, Time.deltaTime * springSpeed);
            }
        }
    }

    Vector3 GetMouseWorldPosition()
    {
        Vector3 pos = Input.mousePosition;
        pos.z = -Camera.main.transform.position.z;
        return Camera.main.ScreenToWorldPoint(pos);
    }
}