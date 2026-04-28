using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 扫雷关卡数据 ScriptableObject
/// 保存棋盘尺寸和雷的位置
/// </summary>
[CreateAssetMenu(fileName = "NewMinesweeperLevel", menuName = "Minesweeper/Level Data")]
public class MinesweeperLevelData : ScriptableObject
{
    [Header("棋盘设置")]
    [Tooltip("棋盘宽度（列数）")]
    [Min(2)] public int width = 9;

    [Tooltip("棋盘高度（行数）")]
    [Min(2)] public int height = 9;

    [Header("雷的数据")]
    [Tooltip("所有雷的位置列表（格子索引 = row * width + col）")]
    public List<int> minePositions = new List<int>();

    public List<int[]> minePositionsArray = new List<int[]>();
    [Header("初始触发格")]
    [Tooltip("关卡生成后自动翻开的格子索引列表（不能是地雷格）")]
    public List<int> preRevealPositions = new List<int>();

    /// <summary>总格子数</summary>
    public int TotalCells => width * height;

    /// <summary>雷的总数</summary>
    public int MineCount => minePositions.Count;

    /// <summary>判断某格是否有雷</summary>
    public bool HasMineAt(int index) => minePositions.Contains(index);

    /// <summary>判断某格是否有雷（行列版）</summary>
    public bool HasMineAt(int row, int col) => HasMineAt(row * width + col);

    /// <summary>将行列转为索引</summary>
    public int ToIndex(int row, int col) => row * width + col;

    /// <summary>将索引转为行列</summary>
    public Vector2Int ToRowCol(int index) => new Vector2Int(index / width, index % width);

    /// <summary>数据验证：去除越界的雷位置，以及越界/落在地雷上的触发格</summary>
    public void Validate()
    {
        minePositions.RemoveAll(i => i < 0 || i >= TotalCells);
        // 去重
        var mineSet = new HashSet<int>(minePositions);
        minePositions = new List<int>(mineSet);

        // 触发格：去除越界 & 落在地雷上的索引
        preRevealPositions.RemoveAll(i => i < 0 || i >= TotalCells || mineSet.Contains(i));
        var revealSet = new HashSet<int>(preRevealPositions);
        preRevealPositions = new List<int>(revealSet);
    }

    /// <summary>判断某格是否为初始触发格</summary>
    public bool IsPreReveal(int index) => preRevealPositions.Contains(index);

    /// <summary>判断某格是否为初始触发格（行列版）</summary>
    public bool IsPreReveal(int row, int col) => IsPreReveal(row * width + col);

    /// <summary>计算某格周围的雷数量</summary>
    public int GetAdjacentMineCount(int row, int col)
    {
        int count = 0;
        for (int dr = -1; dr <= 1; dr++)
            for (int dc = -1; dc <= 1; dc++)
            {
                if (dr == 0 && dc == 0) continue;
                int nr = row + dr, nc = col + dc;
                if (nr >= 0 && nr < height && nc >= 0 && nc < width)
                    if (HasMineAt(nr, nc)) count++;
            }
        return count;
    }

    public void SwitchMinesPosToArray()
    {
        int row = 0;
        int col = 0;
        
        foreach (int i in minePositions) 
        {
            int[] pos =new int[2];
            col = i % width;
            row = Mathf.CeilToInt(i % width);
            pos[0] = col;
            pos[1] = row;
            minePositionsArray.Add(pos);
        }
    }
}