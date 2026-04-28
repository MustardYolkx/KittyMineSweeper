using UnityEngine;
using Spine.Unity;

public class SpineMeshSoftBody : MonoBehaviour
{
    public SkeletonAnimation skeletonAnimation;
    [SpineSlot] public string targetSlot;

    [Header("形变控制")]
    public float effectRadius = 4.0f;       // 影响半径
    public float compressLimit = 0.9f;     // 纵向压缩限制
    public float volumeFlowStrength = 1.5f; // 侧向排开（体积补偿）的强度

    [Header("停止判定")]
    [Tooltip("当鼠标距离球心小于此数值时，停止形变效果")]
    public float stopThreshold = 0.2f;     // 停止触发的距离
    public float fadeSpeed = 5f;           // 进入/离开停止区的平滑速度

    [Header("调试")]
    public bool showGizmos = true;

    private float[] originalVertices;
    private float[] workingVertices;
    private float[] originalRadii;
    private float currentDeformIntensity = 1f; // 用于平滑停止的内部系数

    void Start()
    {
        if (skeletonAnimation == null) skeletonAnimation = GetComponent<SkeletonAnimation>();

        var slot = skeletonAnimation.Skeleton.FindSlot(targetSlot);
        var attachment = slot.Attachment as Spine.MeshAttachment;
        if (attachment != null)
        {
            originalVertices = (float[])attachment.Vertices.Clone();
            workingVertices = new float[originalVertices.Length];
            originalRadii = new float[originalVertices.Length / 2];

            for (int i = 0; i < originalRadii.Length; i++)
            {
                originalRadii[i] = new Vector2(originalVertices[i * 2], originalVertices[i * 2 + 1]).magnitude;
            }
        }
    }

    void LateUpdate()
    {
        var slot = skeletonAnimation.Skeleton.FindSlot(targetSlot);
        var meshAttachment = slot.Attachment as Spine.MeshAttachment;
        if (meshAttachment == null || originalVertices == null) return;

        Vector3 mouseWorldPos = GetMouseWorldPosition();
        Vector2 localMouse = (Vector2)transform.InverseTransformPoint(mouseWorldPos);
        float mouseMag = localMouse.magnitude;
        Vector2 mouseDir = localMouse.normalized;

        // --- 核心改动：停止判定逻辑 ---
        // 如果鼠标太靠近中心，将强度系数降为 0
        float targetIntensity = (mouseMag < stopThreshold) ? 0f : 1f;
        currentDeformIntensity = Mathf.Lerp(currentDeformIntensity, targetIntensity, Time.deltaTime * fadeSpeed);

        // 每帧重置顶点
        System.Array.Copy(originalVertices, workingVertices, originalVertices.Length);

        // 如果强度系数几乎为 0 且鼠标已经不在挤压范围内，可以提前跳过计算提升性能
        if (currentDeformIntensity < 0.001f && mouseMag > effectRadius) return;

        for (int i = 0; i < originalRadii.Length; i++)
        {
            int x = i * 2; int y = i * 2 + 1;
            Vector2 vPos = new Vector2(originalVertices[x], originalVertices[y]);
            float distToMouse = Vector2.Distance(vPos, localMouse);

            if (distToMouse < effectRadius)
            {
                float weight = Mathf.Pow(1f - (distToMouse / effectRadius), 2);

                // 结合 mouseMag 判定挤压深度，并乘以当前的强度系数
                float delta = Mathf.Max(0, originalRadii[i] - mouseMag) * currentDeformIntensity;

                if (delta <= 0) continue;

                Vector2 pushDir = mouseDir;
                Vector2 radialDir = vPos.magnitude > 0.001f ? vPos.normalized : mouseDir;

                // 纵向压缩
                float radialMove = delta * weight * compressLimit;

                // 侧向排开
                Vector2 tangentDir = Vector2.Perpendicular(pushDir);
                float side = Vector2.Dot(Vector2.Perpendicular(mouseDir), radialDir) > 0 ? 1 : -1;
                float tangentMove = delta * (1f - weight) * weight * volumeFlowStrength;

                workingVertices[x] -= (pushDir.x * radialMove) - (tangentDir.x * tangentMove * side);
                workingVertices[y] -= (pushDir.y * radialMove) - (tangentDir.y * tangentMove * side);
            }
        }

        meshAttachment.Vertices = workingVertices;
    }

    Vector3 GetMouseWorldPosition()
    {
        Vector3 pos = Input.mousePosition;
        pos.z = -Camera.main.transform.position.z;
        return Camera.main.ScreenToWorldPoint(pos);
    }

    private void OnDrawGizmos()
    {
        if (!showGizmos || Camera.main == null) return;

        // 绘制停止区（红色）
        Gizmos.color = new Color(1, 0, 0, 0.5f);
        Gizmos.DrawWireSphere(transform.position, stopThreshold);

        // 绘制影响区（洋红色）
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(GetMouseWorldPosition(), effectRadius);
    }
}