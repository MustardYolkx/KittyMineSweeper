using TMPro;
using UnityEngine;

/// <summary>
/// 改进版Cell脚本 - 使用字母代替表情符号，兼容性更好
/// </summary>
public class CellImproved : MonoBehaviour
{
    [Header("视觉组件")]
    public SpriteRenderer spriteRenderer;
    public TextMeshProUGUI numberText;

    [Header("颜色设置")]
    public Color coveredColor = new Color(0.7f, 0.7f, 0.7f);
    public Color revealedColor = Color.white;
    public Color mineColor = Color.red;
    public Color flagColor = Color.yellow;
    public Color hoverColor = new Color(0.8f, 0.8f, 0.8f);

    [HideInInspector] public int x;
    [HideInInspector] public int y;
    [HideInInspector] public bool isMine = false;
    [HideInInspector] public int adjacentMines = 0;
    [HideInInspector] public bool isRevealed = false;
    [HideInInspector] public bool isFlagged = false;

    private MinesweeperManager manager;
    private Color originalColor;
    private bool isHovering = false;

    private Color[] numberColors = new Color[]
    {
        new Color(0, 0, 1),           // 1 - 蓝色
        new Color(0, 0.5f, 0),        // 2 - 绿色
        new Color(1, 0, 0),           // 3 - 红色
        new Color(0, 0, 0.5f),        // 4 - 深蓝
        new Color(0.5f, 0, 0),        // 5 - 深红
        new Color(0, 0.8f, 0.8f),     // 6 - 青色
        Color.black,                   // 7 - 黑色
        new Color(0.5f, 0.5f, 0.5f)   // 8 - 灰色
    };

    void Awake()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer == null)
            {
                spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
                // 创建一个简单的方形sprite
                spriteRenderer.sprite = CreateSquareSprite();
            }
        }

        // 如果没有TextMesh组件，创建一个
        //if (numberText == null)
        //{
        //    GameObject textObj = new GameObject("NumberText");
        //    textObj.transform.SetParent(transform);
        //    textObj.transform.localPosition = new Vector3(0, 0, -0.1f);
        //    numberText = textObj.AddComponent< TextMeshProUGUI();
        //    numberText.anchor = TextAnchor.MiddleCenter;
        //    numberText.alignment = TextAlignment.Center;
        //    numberText.fontSize = 50;
        //    numberText.characterSize = 0.1f;
        //}

        numberText.text = "";
        spriteRenderer.color = coveredColor;
        originalColor = coveredColor;
    }

    // 创建一个简单的方形Sprite
    Sprite CreateSquareSprite()
    {
        Texture2D texture = new Texture2D(1, 1);
        texture.SetPixel(0, 0, Color.white);
        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1);
    }

    public void Initialize(int xPos, int yPos, MinesweeperManager gameManager)
    {
        x = xPos;
        y = yPos;
        manager = gameManager;
    }

    void OnMouseDown()
    {
        if (Input.GetMouseButtonDown(0)) // 左键点击
        {
            manager.RevealCell(x, y);
        }
    }

    void OnMouseOver()
    {
        if (!isRevealed && !isHovering)
        {
            isHovering = true;
            if (!isFlagged)
            {
                spriteRenderer.color = hoverColor;
            }
        }

        if (Input.GetMouseButtonDown(1)) // 右键点击
        {
            manager.ToggleFlag(x, y);
        }
    }

    void OnMouseExit()
    {
        if (isHovering)
        {
            isHovering = false;
            if (!isRevealed)
            {
                spriteRenderer.color = originalColor;
            }
        }
    }

    public void Reveal()
    {
        if (isRevealed) return;

        isRevealed = true;
        isFlagged = false;

        if (isMine)
        {
            spriteRenderer.color = mineColor;
            numberText.text = "M"; // M代表Mine（地雷）
            numberText.color = Color.white;
            numberText.fontSize = 60;
        }
        else
        {
            spriteRenderer.color = revealedColor;
            if (adjacentMines > 0)
            {
                numberText.text = adjacentMines.ToString();
                numberText.color = numberColors[adjacentMines - 1];
                numberText.fontSize = 50;
            }
            else
            {
                numberText.text = "";
            }
        }

        originalColor = spriteRenderer.color;
    }

    public void ToggleFlag()
    {
        isFlagged = !isFlagged;

        if (isFlagged)
        {
            numberText.text = "F"; // F代表Flag（旗帜）
            numberText.color = Color.red;
            numberText.fontSize = 55;
            spriteRenderer.color = flagColor;
            originalColor = flagColor;
        }
        else
        {
            numberText.text = "";
            spriteRenderer.color = coveredColor;
            originalColor = coveredColor;
        }
    }
}
