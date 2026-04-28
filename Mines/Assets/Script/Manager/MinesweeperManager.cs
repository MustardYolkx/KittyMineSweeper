using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

public enum Difficulty 
{
    Easy,
    Normal,
    Hard,
    Expert,
    Custom,
}
public class MinesweeperManager : MonoBehaviour
{
    #region Instance
    private static MinesweeperManager instance;
    public static MinesweeperManager Instance
    {
        get { return instance; }
    }
    #endregion
    public enum GameMode
    {
        Level,
        Freedom,
    }
    [Header("游戏设置")]
    public int width = 10;
    public int height = 10;
    public int mineCount = 15;

    [Header("SO数据加载")]

    public MinesweeperLevelData mineLevelConfig;
    //public bool loadByConfig;
    public GameMode currentGameMode;
   
    [Header("美术资源主题")]
    public MinesweeperSpriteTheme spriteTheme;

    [Header("预制体和UI")]
    public GameObject cellPrefab;
    public Transform gridParent;
    public TextMeshProUGUI mineCountText;
    public TextMeshProUGUI timerText;
    public Button restartButton;
    public GameObject gameOverPanel;
    public TextMeshProUGUI gameOverText;

    [Header("格子和缩放设置")]
    [Tooltip("格子之间的间距")]
    public float spacing = 0.05f;

    [Tooltip("网格边缘留白")]
    public float gridPadding = 1f;

    [Tooltip("是否自动缩放以适应摄像机")]
    public bool autoScale = true;

    [Tooltip("手动设置格子大小（autoScale关闭时使用）")]
    public float manualCellSize = 0.8f;

    [Header("右键数字格设置")]
    public float pressedFeedbackDuration = 0.3f;

    private Cell[,] grid;
    private bool isGameOver = false;
    private int remainingCells;
    private int flaggedMines = 0;
    private float gameTime = 0f;
    private bool isGameStarted = false;
    private bool isMinesPlaced = false;
    private List<Cell> currentPressedCells = new List<Cell>();
    private float pressedTimer = 0f;
    private float calculatedCellSize; // 计算出的格子大小
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;            
        }
        else
        {
            Destroy(gameObject);
        }
    }
    void Start()
    {
        // 验证Sprite主题
        if (spriteTheme == null)
        {
            Debug.LogError("未设置Sprite主题！请在Inspector中设置MinesweeperSpriteTheme");
            return;
        }

        if (!spriteTheme.IsValid())
        {
            Debug.LogError("Sprite主题配置不完整！");
            return;
        }

        if (currentGameMode == GameMode.Level)
        {
            InitializeGameByConfig();
        }

        else
        {
             InitializeGame();
        }

        if (restartButton != null)
        {
            restartButton.onClick.AddListener(RestartGame);
        }
    }

    void Update()
    {
        // 更新计时器
        if (isGameStarted && !isGameOver)
        {
            gameTime += Time.deltaTime;
            if (timerText != null)
            {
                timerText.text = "Time: " + Mathf.FloorToInt(gameTime).ToString();
            }
        }

        // 处理按下状态的自动恢复
        if (currentPressedCells.Count > 0)
        {
            pressedTimer -= Time.deltaTime;
            if (pressedTimer <= 0)
            {
                ReleasePressedCells();
            }
        }
    }

    void InitializeGame()
    {
        // 清除旧的网格
        if (gridParent != null)
        {
            foreach (Transform child in gridParent)
            {
                Destroy(child.gameObject);
            }
        }

        // 重置游戏状态
        isGameOver = false;
        isGameStarted = false;
        isMinesPlaced = false;
        gameTime = 0f;
        flaggedMines = 0;
        remainingCells = width * height - mineCount;
        currentPressedCells.Clear();

        // 计算格子大小
        CalculateCellSize();

        // 创建网格数组
        grid = new Cell[width, height];

        // 创建格子
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3 position = CalculateCellPosition(x, y);

                GameObject cellObj = Instantiate(cellPrefab, position, Quaternion.identity, gridParent);

                // 设置格子缩放
                cellObj.transform.localScale = Vector3.one * calculatedCellSize;

                Cell cell = cellObj.GetComponent<Cell>();
                cell.Initialize(x, y, this, spriteTheme);
                grid[x, y] = cell;
            }
        }

        // 更新UI
        UpdateMineCountText();
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }
    void InitializeGameByConfig()
    {
        width = mineLevelConfig.width;
        height = mineLevelConfig.height;
        mineCount = mineLevelConfig.MineCount;
        // 清除旧的网格
        if (gridParent != null)
        {
            foreach (Transform child in gridParent)
            {
                Destroy(child.gameObject);
            }
        }

        // 重置游戏状态
        isGameOver = false;
        isGameStarted = false;
        isMinesPlaced = false;
        gameTime = 0f;
        flaggedMines = 0;
        remainingCells = width * height - mineCount;
        currentPressedCells.Clear();

        // 计算格子大小
        CalculateCellSize();

        // 创建网格数组
        grid = new Cell[width, height];

        // 创建格子
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3 position = CalculateCellPosition(x, y);

                GameObject cellObj = Instantiate(cellPrefab, position, Quaternion.identity, gridParent);

                // 设置格子缩放
                cellObj.transform.localScale = Vector3.one * calculatedCellSize;

                Cell cell = cellObj.GetComponent<Cell>();
                cell.Initialize(x, y, this, spriteTheme);
                grid[x, y] = cell;
            }
        }
        PlaceMinesByConfig();
        // 更新UI
        UpdateMineCountText();
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }
    /// <summary>
    /// 计算格子大小以适应摄像机视野
    /// </summary>
    void CalculateCellSize()
    {
        if (!autoScale)
        {
            calculatedCellSize = manualCellSize;
            return;
        }

        Camera mainCamera = Camera.main;
        if (mainCamera == null)
        {
            Debug.LogWarning("找不到主摄像机，使用默认格子大小");
            calculatedCellSize = 0.8f;
            return;
        }

        // 获取摄像机的可视范围
        float cameraHeight = mainCamera.orthographicSize * 2f;
        float cameraWidth = cameraHeight * mainCamera.aspect;

        // 减去边缘留白
        float availableWidth = cameraWidth - gridPadding * 2f;
        float availableHeight = cameraHeight - gridPadding * 2f;

        // 计算包含间距的总尺寸
        float totalGridWidth = width + (width - 1) * spacing;
        float totalGridHeight = height + (height - 1) * spacing;

        // 计算两个方向的缩放比例，取较小值以确保完全可见
        float scaleX = availableWidth / totalGridWidth;
        float scaleY = availableHeight / totalGridHeight;

        calculatedCellSize = Mathf.Min(scaleX, scaleY);

        // 限制最小和最大值
        calculatedCellSize = Mathf.Clamp(calculatedCellSize, 0.1f, 1.4f);

        Debug.Log($"自动计算格子大小: {calculatedCellSize:F2} (网格: {width}x{height})");
    }

    /// <summary>
    /// 计算格子的世界坐标位置
    /// </summary>
    Vector3 CalculateCellPosition(int x, int y)
    {
        // 计算单个格子的总尺寸（包含间距）
        float cellWithSpacing = calculatedCellSize * (1f + spacing);

        // 计算整个网格的总尺寸
        float totalWidth = width * cellWithSpacing - calculatedCellSize * spacing;
        float totalHeight = height * cellWithSpacing - calculatedCellSize * spacing;

        // 计算位置，使网格居中
        float posX = x * cellWithSpacing - totalWidth / 2f + calculatedCellSize / 2f;
        float posY = y * cellWithSpacing - totalHeight / 2f + calculatedCellSize / 2f;

        return new Vector3(posX, posY, 0);
    }

    /// <summary>
    /// 放置地雷，避开指定位置及其周围
    /// </summary>
    void PlaceMines(int safeX, int safeY)
    {
        int minesPlaced = 0;
        int maxAttempts = width * height * 10;
        int attempts = 0;

        while (minesPlaced < mineCount && attempts < maxAttempts)
        {
            attempts++;
            int x = Random.Range(0, width);
            int y = Random.Range(0, height);

            // 检查是否是安全区域（点击位置及其周围8格）
            bool isSafeZone = false;
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    if (x == safeX + dx && y == safeY + dy)
                    {
                        isSafeZone = true;
                        break;
                    }
                }
                if (isSafeZone) break;
            }

            // 如果不是安全区域且还没有地雷，则放置地雷
            if (!isSafeZone && !grid[x, y].isMine)
            {
                grid[x, y].isMine = true;
                minesPlaced++;
            }
        }

        if (attempts >= maxAttempts)
        {
            Debug.LogWarning("放置地雷达到最大尝试次数，可能地雷数量过多");
        }
    }
    void PlaceMinesByConfig()
    {
        int minesPlaced = 0;
        int maxAttempts = width * height * 10;
        int attempts = 0;
        mineLevelConfig.SwitchMinesPosToArray();
        foreach (int[]gridPos in mineLevelConfig.minePositionsArray)
        {
            int x = gridPos[0];
            int y = gridPos[1];
            grid[x, y].isMine = true;
            minesPlaced++;
        }
        CalculateAdjacentMines();
        isMinesPlaced = true;
        isGameStarted = true;

    }
    void CalculateAdjacentMines()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (!grid[x, y].isMine)
                {
                    grid[x, y].adjacentMines = CountAdjacentMines(x, y);
                }
            }
        }
    }

    int CountAdjacentMines(int x, int y)
    {
        int count = 0;
        for (int dx = -1; dx <= 1; dx++)
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                if (dx == 0 && dy == 0) continue;

                int nx = x + dx;
                int ny = y + dy;

                if (IsInBounds(nx, ny) && grid[nx, ny].isMine)
                {
                    count++;
                }
            }
        }
        return count;
    }

    public void RevealCell(int x, int y)
    {
        if (isGameOver || !IsInBounds(x, y)) return;

        Cell cell = grid[x, y];
        if (cell.isRevealed || cell.isFlagged) return;

        // 第一次点击时才放置地雷
        if (!isMinesPlaced)
        {
            PlaceMines(x, y);
            CalculateAdjacentMines();
            isMinesPlaced = true;
            isGameStarted = true;
        }

        cell.Reveal();

        if (cell.isMine)
        {
            GameOver(false);
            return;
        }

        remainingCells--;

        // 如果周围没有地雷，自动揭开周围的格子
        if (cell.adjacentMines == 0)
        {
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    if (dx == 0 && dy == 0) continue;
                    RevealCell(x + dx, y + dy);
                }
            }
        }

        // 检查胜利条件
        if (remainingCells == 0)
        {
            GameOver(true);
        }
    }

    public void HandleNumberCellRightClick(int x, int y)
    {
        if (isGameOver || !IsInBounds(x, y)) return;

        Cell cell = grid[x, y];
        if (!cell.isRevealed || cell.adjacentMines == 0) return;

        int flagCount = CountAdjacentFlags(x, y);

        if (flagCount >= cell.adjacentMines)
        {
            RevealAdjacentCells(x, y);
        }
        else
        {
            ShowPressedFeedback(x, y);
        }
    }

    int CountAdjacentFlags(int x, int y)
    {
        int count = 0;
        for (int dx = -1; dx <= 1; dx++)
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                if (dx == 0 && dy == 0) continue;
                int nx = x + dx;
                int ny = y + dy;
                if (IsInBounds(nx, ny) && grid[nx, ny].isFlagged)
                {
                    count++;
                }
            }
        }
        return count;
    }

    void RevealAdjacentCells(int x, int y)
    {
        for (int dx = -1; dx <= 1; dx++)
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                if (dx == 0 && dy == 0) continue;
                int nx = x + dx;
                int ny = y + dy;
                if (IsInBounds(nx, ny))
                {
                    Cell adjCell = grid[nx, ny];
                    if (!adjCell.isFlagged && !adjCell.isRevealed)
                    {
                        RevealCell(nx, ny);
                    }
                }
            }
        }
    }

    void ShowPressedFeedback(int x, int y)
    {
        ReleasePressedCells();

        for (int dx = -1; dx <= 1; dx++)
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                if (dx == 0 && dy == 0) continue;
                int nx = x + dx;
                int ny = y + dy;
                if (IsInBounds(nx, ny))
                {
                    Cell adjCell = grid[nx, ny];
                    if (!adjCell.isRevealed && !adjCell.isFlagged)
                    {
                        adjCell.SetPressedState(true);
                        currentPressedCells.Add(adjCell);
                    }
                }
            }
        }

        pressedTimer = pressedFeedbackDuration;
    }

    void ReleasePressedCells()
    {
        foreach (Cell cell in currentPressedCells)
        {
            if (cell != null)
            {
                cell.SetPressedState(false);
            }
        }
        currentPressedCells.Clear();
    }

    public void ToggleFlag(int x, int y)
    {
        if (isGameOver || !IsInBounds(x, y)) return;

        Cell cell = grid[x, y];
        if (cell.isRevealed) return;

        cell.ToggleFlag();
        flaggedMines += cell.isFlagged ? 1 : -1;
        UpdateMineCountText();
    }

    void UpdateMineCountText()
    {
        if (mineCountText != null)
        {
            mineCountText.text = "Mines: " + (mineCount - flaggedMines).ToString();
        }
    }

    void GameOver(bool won)
    {
        isGameOver = true;
        ReleasePressedCells();

        // 揭示所有地雷和错误的旗帜
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Cell cell = grid[x, y];

                if (cell.isMine && !cell.isFlagged)
                {
                    // 显示未标记的地雷
                    cell.ShowRevealedMine();
                }
                else if (!cell.isMine && cell.isFlagged)
                {
                    // 显示错误的旗帜
                    cell.ShowWrongFlag();
                }
            }
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            if (gameOverText != null)
            {
                gameOverText.text = won ? "你赢了！" : "游戏结束！";
            }
        }
    }

    public void RestartGame()
    {
        if (currentGameMode == GameMode.Level)
        {
            InitializeGameByConfig();
        }
        else
        {
            InitializeGame();
        }
    }

    bool IsInBounds(int x, int y)
    {
        return x >= 0 && x < width && y >= 0 && y < height;
    }

    /// <summary>
    /// 运行时调整网格大小（编辑器测试用）
    /// </summary>
    [ContextMenu("重新计算并应用缩放")]
    void RecalculateScale()
    {
        if (grid != null)
        {
            CalculateCellSize();
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    if (grid[x, y] != null)
                    {
                        grid[x, y].transform.position = CalculateCellPosition(x, y);
                        grid[x, y].transform.localScale = Vector3.one * calculatedCellSize;
                    }
                }
            }
        }
    }
}