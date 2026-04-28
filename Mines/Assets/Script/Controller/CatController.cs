using Spine;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public enum AnimState
{
    None,
    Idle,
    Walk,
    Jump,

}
public class CatController : MonoBehaviour
{
    private  SkeletonAnimation skeletonAnimation;

    [SpineBone(dataField: "skeletonAnimation")]
    public string boneName;
    public Camera cam;

    Bone bone;

    public float traceRange = 6f;
    public float adjustYPos = 0.3f;
    #region Animation
    // [SpineAnimation] attribute allows an Inspector dropdown of Spine animation names coming form SkeletonAnimation.

    [SpineAnimation]
    public string moveAnimationName;

    [SpineAnimation]
    public string idleAnimationName;

    [SpineAnimation]
    public string jumpAnimationName;


    public float runWalkDuration = 1.5f;
    #endregion
    private AnimState catState = AnimState.None;

    public Spine.AnimationState spineAnimationState;
    public Spine.Skeleton skeleton;
    void OnValidate()
    {
        if (skeletonAnimation == null) skeletonAnimation = GetComponent<SkeletonAnimation>();
        spineAnimationState = skeletonAnimation.AnimationState;
        skeleton = skeletonAnimation.Skeleton;

    }

    void Start()
    {
        bone = skeletonAnimation.Skeleton.FindBone(boneName);
        StartCoroutine(RandomState());

        skeletonAnimation.UpdateLocal += HandleUpdateLocal;
    }
    // 这是关键：每帧在动画计算完后调用
    void HandleUpdateLocal(ISkeletonAnimation anim)
    {
        // 3. 在这里控制骨骼
        Vector3 mousePosition = Input.mousePosition;
        Vector3 worldMousePosition = cam.ScreenToWorldPoint(mousePosition);



        if (CheckIsInRange())
        {
           
            Vector3 skeletonSpacePoint = skeletonAnimation.transform.InverseTransformPoint(worldMousePosition);
            skeletonSpacePoint.x *= skeletonAnimation.Skeleton.ScaleX;
            skeletonSpacePoint.y *= skeletonAnimation.Skeleton.ScaleY;
            bone.SetLocalPosition(skeletonSpacePoint);
        }
        else
        {
            Vector2 startPoint = bone.GetLocalPosition();
            //Debug.Log(bone.GetLocalPosition());
            Vector2 targetPoint = Vector2.zero;
            float moveSpeed = 5f;
            Vector2 currentPos = Vector2.Lerp(startPoint, targetPoint, Time.deltaTime * moveSpeed);
            bone.SetLocalPosition(currentPos);
        }


    }
    void Update()
    {
        

    }
    public void SwitchState(AnimState state)
    {
        switch (state) { 
            case AnimState.Idle:
                
            spineAnimationState.SetAnimation(0, idleAnimationName, true);
                LeanTween.cancel(transform.parent.gameObject);
            break;
            case AnimState.Walk:
                ChangeToMoveState();
                break;
        }
    }
    IEnumerator RandomState()
    {
        while (true)
        {

            if (CheckIsInRange())
            {
                if (catState != AnimState.Idle)
                {
                    catState = AnimState.Idle;
                    SwitchState(AnimState.Idle);
                }
                yield return null;
            }
            else
            {
                catState = AnimState.Walk;
                SwitchState(AnimState.Walk);
                yield return new WaitForSeconds(2f);
            }
                yield return null;
        }
    }
    public void ChangeToMoveState()
    {
        StartCoroutine(MoveAnimSequence());
    }
    IEnumerator MoveAnimSequence()
    {
        skeleton.ScaleX = -1;
        spineAnimationState.SetAnimation(0, moveAnimationName, false);
        float time = skeletonAnimation.skeleton.Data.FindAnimation(moveAnimationName).Duration;
        yield return new WaitForSeconds(0.2f);
        float moveDistance = -0.3f;
        LeanTween.moveX(transform.parent.gameObject, transform.parent.position.x + moveDistance, 0.4f);
    }
    bool CheckIsInRange()
    {
        Vector3 mousePosition = Input.mousePosition;
        Vector3 worldMousePosition = cam.ScreenToWorldPoint(mousePosition);
        Debug.Log(Vector2.Distance(worldMousePosition, transform.position + new Vector3(0, adjustYPos)));

        return (Vector2.Distance(worldMousePosition, transform.position + new Vector3(0, adjustYPos)) < traceRange);
        
            
    }
    #region GetSpineInfo
    Vector2 GetSpineSize()
    {
        // 获取 SkeletonData 资产
        var data = skeletonAnimation.SkeletonDataAsset.GetSkeletonData(true);

        float width = data.Width;
        float height = data.Height;

        return new Vector2 (width, height);
        Debug.Log($"Spine 初始宽高: {width} x {height}");
    }

    #endregion
}
