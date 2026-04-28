using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UnityEngine;
using Spine;
using Spine.Unity;

public class SpineColorController : MonoBehaviour
{
    private SkeletonAnimation skeletonAnimation;

    [SpineSlot]
    public string[] targetSlotName;

    [SpineSlot]
    public string[] eyeBallSlotName;

    [SpineSlot]
    public string[] eyeFrameSlotName;
    // 在面板配置可选的随机颜色
    public Color[] randomColors = new Color[] { Color.red, Color.green, Color.blue };

    public Color eyaBallColor = new Color();

    public SpriteRenderer metaBallSprite;

    private Color pickedColor;
    void Awake()
    {
        skeletonAnimation = GetComponent<SkeletonAnimation>();
    }

    public void ApplyRandomColor()
    {
        if (skeletonAnimation == null) return;

        // 1. 随机选一个颜色
        pickedColor = randomColors[Random.Range(0, randomColors.Length)];
        
        // 2. 找到对应的 Slot (替换 "body" 为你 Spine 里的插槽名)
        //Slot bodySlot = skeletonAnimation.Skeleton.FindSlot("body");
        ChangeEyeBallColor();
        foreach (string  slotName in targetSlotName)
        {
            Slot bodySlot = skeletonAnimation.Skeleton.FindSlot(slotName);
            if (bodySlot != null)
            {
                // 3. 直接赋值颜色
                bodySlot.SetColor(pickedColor);
            }
            else
            {
                Debug.LogWarning("找不到名为 'body' 的插槽，请检查 Spine 命名。");
                // 如果想修改全身颜色，可以直接使用：
                // skeletonAnimation.Skeleton.SetColor(pickedColor);
            }
        }
        if (metaBallSprite != null) 
        {
            metaBallSprite.color = pickedColor;
        }    
        
    }
    public void ChangeEyeColorToPickedColor()
    {
        foreach (string slotName in eyeBallSlotName)
        {
            Slot eyeBallSlot = skeletonAnimation.Skeleton.FindSlot(slotName);
            if (eyeBallSlot != null)
            {
                // 3. 直接赋值颜色
                eyeBallSlot.SetColor(pickedColor);
            }
            else
            {
                Debug.LogWarning("找不到名为 eyeBall 的插槽，请检查 Spine 命名。");
                // 如果想修改全身颜色，可以直接使用：
                // skeletonAnimation.Skeleton.SetColor(pickedColor);
            }
        }
        foreach (string slotName in eyeFrameSlotName)
        {
            Slot eyeBallSlot = skeletonAnimation.Skeleton.FindSlot(slotName);
            if (eyeBallSlot != null)
            {
                // 3. 直接赋值颜色
                eyeBallSlot.SetColor(pickedColor);
            }
            else
            {
                Debug.LogWarning("找不到名为 eyeBall 的插槽，请检查 Spine 命名。");
                // 如果想修改全身颜色，可以直接使用：
                // skeletonAnimation.Skeleton.SetColor(pickedColor);
            }
        }
    }
    public void ChangeEyeBallColor()
    {

        foreach (string slotName in eyeBallSlotName)
        {
            Slot eyeBallSlot = skeletonAnimation.Skeleton.FindSlot(slotName);
            if (eyeBallSlot != null)
            {
                // 3. 直接赋值颜色
                eyeBallSlot.SetColor(eyaBallColor);
            }
            else
            {
                Debug.LogWarning("找不到名为 eyeBall 的插槽，请检查 Spine 命名。");
                // 如果想修改全身颜色，可以直接使用：
                // skeletonAnimation.Skeleton.SetColor(pickedColor);
            }
        }
    }
}