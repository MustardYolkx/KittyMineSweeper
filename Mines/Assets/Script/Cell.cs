using UnityEngine;

/// <summary>
/// 扫雷格子 - 精简版，使用Sprite资源
/// </summary>
public class Cell : MonoBehaviour
{
    [HideInInspector] public int x;
    [HideInInspector] public int y;
    [HideInInspector] public bool isMine = false;
    [HideInInspector] public int adjacentMines = 0;
    [HideInInspector] public bool isRevealed = false;
    [HideInInspector] public bool isFlagged = false;

    private MinesweeperManager manager;
    private MinesweeperSpriteTheme theme;
    private SpriteRenderer spriteRenderer;
    private SpriteRenderer overlayRenderer;
    private BoxCollider2D boxCollider;
    private bool isPressed = false;

    void Awake()
    {
        // 获取主SpriteRenderer
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        }

        // 获取或创建BoxCollider2D
        boxCollider = GetComponent<BoxCollider2D>();
        if (boxCollider == null)
        {
            boxCollider = gameObject.AddComponent<BoxCollider2D>();
            boxCollider.size = Vector2.one;
        }

        // 创建覆盖层用于显示数字
        Transform overlayTransform = transform.Find("Overlay");
        if (overlayTransform == null)
        {
            GameObject overlayObj = new GameObject("Overlay");
            overlayObj.transform.SetParent(transform);
            overlayObj.transform.localPosition = new Vector3(0, 0, -0.1f);
            overlayObj.transform.localScale = Vector3.one;
            overlayRenderer = overlayObj.AddComponent<SpriteRenderer>();
        }
        else
        {
            overlayRenderer = overlayTransform.GetComponent<SpriteRenderer>();
        }
    }

    public void Initialize(int xPos, int yPos, MinesweeperManager gameManager, MinesweeperSpriteTheme spriteTheme)
    {
        x = xPos;
        y = yPos;
        manager = gameManager;
        theme = spriteTheme;

        // 初始化为未揭开状态
        SetCoveredState();
    }

    void Update()
    {
        // 检测鼠标点击
        if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1))
        {
            CheckMouseClick();
        }
    }

    /// <summary>
    /// 检测鼠标是否点击了这个格子
    /// </summary>
    void CheckMouseClick()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        if (boxCollider.OverlapPoint(mousePos))
        {
            if (Input.GetMouseButtonDown(0))
            {
                OnLeftClick();
            }
            else if (Input.GetMouseButtonDown(1))
            {
                OnRightClick();
            }
        }
    }

    void OnLeftClick()
    {
        if (manager != null)
        {
            manager.RevealCell(x, y);
        }
    }

    void OnRightClick()
    {
        if (manager == null) return;

        // 如果格子已揭开且是数字格
        if (isRevealed && !isMine && adjacentMines > 0)
        {
            manager.HandleNumberCellRightClick(x, y);
        }
        // 如果格子未揭开，切换旗帜
        else if (!isRevealed)
        {
            manager.ToggleFlag(x, y);
        }
    }

    /// <summary>
    /// 设置为未揭开状态
    /// </summary>
    void SetCoveredState()
    {
        if (theme != null && theme.coveredSprite != null)
        {
            spriteRenderer.sprite = theme.coveredSprite;
        }
        if (overlayRenderer != null)
        {
            overlayRenderer.sprite = null;
        }
        spriteRenderer.color = Color.white;
    }

    /// <summary>
    /// 揭开格子
    /// </summary>
    public void Reveal()
    {
        if (isRevealed) return;

        isRevealed = true;
        isFlagged = false;

        if (isMine)
        {
            // 显示地雷
            if (theme != null && theme.mineSprite != null)
            {
                spriteRenderer.sprite = theme.mineSprite;
            }
            overlayRenderer.sprite = null;
        }
        else
        {
            // 显示揭开的空白格
            if (theme != null && theme.revealedSprite != null)
            {
                spriteRenderer.sprite = theme.revealedSprite;
            }

            // 显示数字
            if (adjacentMines > 0 && theme != null && theme.numberSprites != null)
            {
                if (adjacentMines <= theme.numberSprites.Length)
                {
                    overlayRenderer.sprite = theme.numberSprites[adjacentMines - 1];
                }
            }
            else
            {
                overlayRenderer.sprite = null;
            }
        }
    }

    /// <summary>
    /// 切换旗帜状态
    /// </summary>
    public void ToggleFlag()
    {
        isFlagged = !isFlagged;

        if (isFlagged)
        {
            // 显示旗帜
            if (theme != null && theme.flagSprite != null)
            {
                spriteRenderer.sprite = theme.flagSprite;
            }
            overlayRenderer.sprite = null;
        }
        else
        {
            // 恢复未揭开状态
            SetCoveredState();
        }
    }

    /// <summary>
    /// 设置按下状态（用于右键数字格反馈）
    /// </summary>
    public void SetPressedState(bool pressed)
    {
        if (isRevealed || isFlagged) return;

        isPressed = pressed;

        if (pressed)
        {
            // 显示按下效果
            if (theme != null && theme.pressedSprite != null)
            {
                spriteRenderer.sprite = theme.pressedSprite;
            }
            else
            {
                // 如果没有按下sprite，降低亮度
                spriteRenderer.color = new Color(0.6f, 0.6f, 0.6f);
            }
        }
        else
        {
            // 恢复正常状态
            SetCoveredState();
        }
    }

    /// <summary>
    /// 显示错误的旗帜（游戏结束时）
    /// </summary>
    public void ShowWrongFlag()
    {
        if (theme != null && theme.wrongFlagSprite != null)
        {
            spriteRenderer.sprite = theme.wrongFlagSprite;
        }
    }

    /// <summary>
    /// 显示未标记的地雷（游戏结束时）
    /// </summary>
    public void ShowRevealedMine()
    {
        if (theme != null && theme.revealedMineSprite != null)
        {
            spriteRenderer.sprite = theme.revealedMineSprite;
        }
        else if (theme != null && theme.mineSprite != null)
        {
            spriteRenderer.sprite = theme.mineSprite;
        }
    }
}