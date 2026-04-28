using UnityEngine;

/// <summary>
/// 扫雷游戏Sprite资源配置
/// 创建方法：Assets右键 → Create → Minesweeper → Sprite Theme
/// </summary>
[CreateAssetMenu(fileName = "New Minesweeper Theme", menuName = "Minesweeper/Sprite Theme")]
public class MinesweeperSpriteTheme : ScriptableObject
{
    [Header("基础格子Sprite")]
    [Tooltip("未揭开的格子")]
    public Sprite coveredSprite;

    [Tooltip("揭开的空白格子")]
    public Sprite revealedSprite;

    [Tooltip("插旗状态")]
    public Sprite flagSprite;

    [Tooltip("地雷显示")]
    public Sprite mineSprite;

    [Tooltip("按下状态（右键数字格反馈）")]
    public Sprite pressedSprite;

    [Header("数字Sprite (1-8)")]
    [Tooltip("数字1-8的sprite，必须按顺序")]
    public Sprite[] numberSprites = new Sprite[8];

    [Header("可选：错误标记")]
    [Tooltip("游戏结束时，插错位置的旗帜显示")]
    public Sprite wrongFlagSprite;

    [Tooltip("游戏结束时，未插旗的地雷显示")]
    public Sprite revealedMineSprite;

    /// <summary>
    /// 验证配置是否完整
    /// </summary>
    public bool IsValid()
    {
        if (coveredSprite == null || revealedSprite == null ||
            flagSprite == null || mineSprite == null)
        {
            Debug.LogError("基础Sprite配置不完整！");
            return false;
        }

        if (numberSprites == null || numberSprites.Length != 8)
        {
            Debug.LogError("数字Sprite必须配置8个（1-8）！");
            return false;
        }

        for (int i = 0; i < numberSprites.Length; i++)
        {
            if (numberSprites[i] == null)
            {
                Debug.LogError($"数字Sprite [{i + 1}] 未配置！");
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// 在Inspector中显示验证按钮
    /// </summary>
    [ContextMenu("验证配置")]
    void ValidateInEditor()
    {
        if (IsValid())
        {
            Debug.Log("? Sprite主题配置完整！");
        }
    }
}