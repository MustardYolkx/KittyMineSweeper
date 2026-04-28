using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using System;

/// <summary>
/// 扫雷关卡编辑器窗口
/// 菜单路径：Tools > Minesweeper Level Editor
/// </summary>
public class MinesweeperLevelEditor : EditorWindow
{
    // ───────────── 常量 ─────────────
    private const int CELL_SIZE = 28;
    private const int CELL_GAP = 2;
    private const int MAX_GRID_DIM = 30;
    private const int PANEL_WIDTH = 260;
    private const float HEADER_HEIGHT = 22f;

    // ───────────── 颜色 ─────────────
    private static readonly Color COLOR_EMPTY = new Color(0.82f, 0.82f, 0.82f);
    private static readonly Color COLOR_MINE = new Color(0.85f, 0.22f, 0.18f);
    private static readonly Color COLOR_REVEAL = new Color(0.25f, 0.72f, 0.95f);   // 触发格
    private static readonly Color COLOR_EMPTY_HOVER = new Color(0.70f, 0.90f, 0.70f);
    private static readonly Color COLOR_MINE_HOVER = new Color(1.00f, 0.50f, 0.45f);
    private static readonly Color COLOR_REVEAL_HOVER = new Color(0.55f, 0.88f, 1.00f);   // 触发格 hover
    private static readonly Color COLOR_HEADER_A = new Color(0.22f, 0.47f, 0.73f);
    private static readonly Color COLOR_HEADER_B = new Color(0.18f, 0.62f, 0.45f);
    private static readonly Color COLOR_HEADER_C = new Color(0.52f, 0.28f, 0.72f);   // 触发格面板头
    private static readonly Color COLOR_PANEL_BG = new Color(0.20f, 0.20f, 0.22f);

    // ───────────── 模式 ─────────────
    private enum EditorMode { Manual, Auto }
    private EditorMode _mode = EditorMode.Manual;

    // ───────────── 编辑子模式（左键行为）─────────────
    private enum PaintMode { Mine, PreReveal }
    private PaintMode _paintMode = PaintMode.Mine;

    // ───────────── 棋盘参数 ─────────────
    private int _width = 9;
    private int _height = 9;
    private int _mineCount = 10;   // 自动模式用

    // ───────────── 运行时状态 ─────────────
    private HashSet<int> _mines = new HashSet<int>();
    
    private HashSet<int> _preReveals = new HashSet<int>();   // 初始触发格
    private bool[] _cells;     // true = mine
    private int _hoveredIdx = -1;

    // ───────────── SO 保存 ─────────────
    private MinesweeperLevelData _targetAsset;
    private string _savePath = "Assets/Levels";
    private string _fileName = "Level_01";

    // ───────────── 滚动 ─────────────
    private Vector2 _gridScroll;
    private Vector2 _sideScroll;

    // ───────────── 菜单入口 ─────────────
    [MenuItem("Tools/Minesweeper Level Editor")]
    public static void OpenWindow()
    {
        var w = GetWindow<MinesweeperLevelEditor>("?? 扫雷编辑器");
        w.minSize = new Vector2(720, 460);
        w.InitGrid();
    }

    // ════════════════════════════════════════════════════════════════
    //  初始化
    // ════════════════════════════════════════════════════════════════
    private void InitGrid()
    {
        _cells = new bool[_width * _height];
        // 同步已有雷
        foreach (int idx in _mines)
            if (idx < _cells.Length) _cells[idx] = true;
    }

    private void RebuildGrid()
    {
        _mines.Clear();
        _preReveals.Clear();
       
        _cells = new bool[_width * _height];
    }

    // ════════════════════════════════════════════════════════════════
    //  OnGUI
    // ════════════════════════════════════════════════════════════════
    private void OnGUI()
    {
        if (_cells == null || _cells.Length != _width * _height)
            InitGrid();

        DrawBackground();

        // 左侧面板 | 右侧棋盘
        EditorGUILayout.BeginHorizontal();
        {
            DrawSidePanel();
            DrawGridArea();
        }
        EditorGUILayout.EndHorizontal();

        // 鼠标移动刷新 hover
        if (Event.current.type == EventType.MouseMove) Repaint();
    }

    // ────────────────────────────────────────────────────────────────
    //  背景
    // ────────────────────────────────────────────────────────────────
    private void DrawBackground()
    {
        EditorGUI.DrawRect(new Rect(0, 0, position.width, position.height),
                           new Color(0.15f, 0.15f, 0.17f));
    }

    // ════════════════════════════════════════════════════════════════
    //  侧边面板
    // ════════════════════════════════════════════════════════════════
    private void DrawSidePanel()
    {
        var panelRect = new Rect(0, 0, PANEL_WIDTH, position.height);
        EditorGUI.DrawRect(panelRect, COLOR_PANEL_BG);

        GUILayout.BeginVertical(GUILayout.Width(PANEL_WIDTH));
        _sideScroll = EditorGUILayout.BeginScrollView(_sideScroll,
            GUIStyle.none, GUI.skin.verticalScrollbar,
            GUILayout.Width(PANEL_WIDTH), GUILayout.ExpandHeight(true));

        GUILayout.Space(10);

        // ── 标题 ──
        DrawSectionHeader("??  编辑器设置", COLOR_HEADER_A);
        GUILayout.Space(4);

        // ── 模式切换 ──
        GUILayout.BeginHorizontal();
        GUILayout.Label("模式", EditorStyles.boldLabel, GUILayout.Width(50));
        var newMode = (EditorMode)GUILayout.Toolbar((int)_mode,
            new[] { "手动", "自动" }, GUILayout.Height(26));
        if (newMode != _mode) { _mode = newMode; }
        GUILayout.EndHorizontal();
        GUILayout.Space(8);

        // ── 棋盘尺寸 ──
        DrawSectionHeader("??  棋盘尺寸", COLOR_HEADER_A);
        int newW = EditorGUILayout.IntSlider("宽度 (列)", _width, 2, MAX_GRID_DIM);
        int newH = EditorGUILayout.IntSlider("高度 (行)", _height, 2, MAX_GRID_DIM);
        if (newW != _width || newH != _height)
        {
            _width = newW; _height = newH;
            RebuildGrid();
        }
        GUILayout.Space(4);
        EditorGUILayout.LabelField($"总格子数：{_width * _height}",
            EditorStyles.miniLabel);

        GUILayout.Space(10);

        // ── 模式专属区 ──
        if (_mode == EditorMode.Manual)
            DrawManualPanel();
        else
            DrawAutoPanel();

        GUILayout.Space(10);

        // ── 初始触发格（自动模式下也可手动标记）──
        DrawSectionHeader("??  初始触发格", COLOR_HEADER_C);
        if (_mode == EditorMode.Auto)
        {
            EditorGUILayout.HelpBox("自动生成后，切换到「手动」笔刷的「触发格」模式来标记", MessageType.Info);
        }
        EditorGUILayout.LabelField($"已标记：{_preReveals.Count} 格", EditorStyles.boldLabel);
        if (_preReveals.Count > 0)
        {
            var sb = new System.Text.StringBuilder();
            foreach (int idx in _preReveals)
            {
                int r = idx / _width, c = idx % _width;
                sb.Append($"({r},{c}) ");
            }
            EditorGUILayout.LabelField(sb.ToString(), EditorStyles.miniLabel);
        }

        GUILayout.Space(10);
        DrawSectionHeader("??  保存为 SO", COLOR_HEADER_B);
        GUILayout.Space(4);

        _savePath = EditorGUILayout.TextField("保存路径", _savePath);
        _fileName = EditorGUILayout.TextField("文件名", _fileName);
        GUILayout.Space(4);

        _targetAsset = (MinesweeperLevelData)EditorGUILayout.ObjectField(
            "覆盖已有 SO", _targetAsset, typeof(MinesweeperLevelData), false);
        GUILayout.Space(6);

        GUI.backgroundColor = new Color(0.3f, 0.75f, 0.4f);
        if (GUILayout.Button("??  保存关卡", GUILayout.Height(34)))
            SaveLevel();
        GUI.backgroundColor = Color.white;

        GUILayout.Space(4);

        // ── 加载 ──
        DrawSectionHeader("??  加载 SO", COLOR_HEADER_B);
        GUILayout.Space(4);
        _targetAsset = (MinesweeperLevelData)EditorGUILayout.ObjectField(
            "目标 SO", _targetAsset, typeof(MinesweeperLevelData), false);
        GUI.backgroundColor = new Color(0.4f, 0.65f, 0.90f);
        if (GUILayout.Button("??  加载关卡", GUILayout.Height(30)))
            LoadFromAsset();
        GUI.backgroundColor = Color.white;

        GUILayout.Space(20);
        EditorGUILayout.EndScrollView();
        GUILayout.EndVertical();
    }

    private void DrawManualPanel()
    {
        DrawSectionHeader("???  手动模式", COLOR_HEADER_A);

        // ── 笔刷切换 ──
        GUILayout.BeginHorizontal();
        GUILayout.Label("笔刷", EditorStyles.boldLabel, GUILayout.Width(36));
        var newPaint = (PaintMode)GUILayout.Toolbar((int)_paintMode,
            new[] { "?? 地雷", "?? 触发格" }, GUILayout.Height(26));
        if (newPaint != _paintMode) _paintMode = newPaint;
        GUILayout.EndHorizontal();

        GUILayout.Space(4);
        if (_paintMode == PaintMode.Mine)
            EditorGUILayout.HelpBox("左键 点击放置/移除地雷", MessageType.Info);
        else
            EditorGUILayout.HelpBox("左键 点击设置/取消初始触发格（不可放在地雷上）", MessageType.Info);

        GUILayout.Space(4);
        EditorGUILayout.LabelField($"已放置雷数：{_mines.Count}", EditorStyles.boldLabel);
        EditorGUILayout.LabelField($"触发格数量：{_preReveals.Count}", EditorStyles.boldLabel);

        GUILayout.Space(6);
        GUILayout.BeginHorizontal();
        GUI.backgroundColor = new Color(0.9f, 0.35f, 0.35f);
        if (GUILayout.Button("??? 清空雷", GUILayout.Height(26)))
        {
            _mines.Clear();
           
            System.Array.Clear(_cells, 0, _cells.Length);
            // 清雷时触发格也要清（因为触发格不允许在雷上，反之不必）
        }
        GUI.backgroundColor = new Color(0.4f, 0.55f, 0.85f);
        if (GUILayout.Button("??? 清空触发格", GUILayout.Height(26)))
            _preReveals.Clear();
        GUI.backgroundColor = Color.white;
        GUILayout.EndHorizontal();
    }

    private void DrawAutoPanel()
    {
        DrawSectionHeader("??  自动模式", COLOR_HEADER_A);
        int maxMines = _width * _height - 1;
        _mineCount = EditorGUILayout.IntSlider("雷的数量", _mineCount, 1, maxMines);
        float density = (float)_mineCount / (_width * _height) * 100f;
        EditorGUILayout.LabelField($"雷密度：{density:F1}%", EditorStyles.miniLabel);

        // 难度快捷设置
        GUILayout.Space(4);
        EditorGUILayout.LabelField("快捷难度", EditorStyles.boldLabel);
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("?? 简单")) SetPreset(9, 9, 10);
        if (GUILayout.Button("?? 中等")) SetPreset(16, 16, 40);
        if (GUILayout.Button("?? 困难")) SetPreset(30, 16, 99);
        GUILayout.EndHorizontal();

        GUILayout.Space(6);
        GUI.backgroundColor = new Color(0.95f, 0.75f, 0.2f);
        if (GUILayout.Button("??  随机生成", GUILayout.Height(34)))
            AutoGenerate();
        GUI.backgroundColor = Color.white;
    }

    private void SetPreset(int w, int h, int mines)
    {
        _width = w; _height = h; _mineCount = mines;
        RebuildGrid();
    }

    // ════════════════════════════════════════════════════════════════
    //  棋盘区域
    // ════════════════════════════════════════════════════════════════
    private void DrawGridArea()
    {
        GUILayout.BeginVertical();

        // 顶部信息栏
        var infoStyle = new GUIStyle(EditorStyles.boldLabel)
        { normal = { textColor = new Color(0.85f, 0.85f, 0.85f) }, fontSize = 12 };
        GUILayout.Space(6);
        GUILayout.BeginHorizontal();
        GUILayout.Space(10);
        GUILayout.Label($"棋盘：{_width} × {_height}    ?? {_mines.Count} 颗雷    ?? {_preReveals.Count} 触发格", infoStyle);
        GUILayout.EndHorizontal();
        GUILayout.Space(6);

        // 棋盘滚动区
        _gridScroll = EditorGUILayout.BeginScrollView(_gridScroll);

        int stride = CELL_SIZE + CELL_GAP;
        float gridW = _width * stride + CELL_GAP;
        float gridH = _height * stride + CELL_GAP;

        // 为 GUILayout 占位
        Rect gridRect = GUILayoutUtility.GetRect(gridW + 10, gridH + 10);
        float ox = gridRect.x + 5;
        float oy = gridRect.y + 5;

        for (int row = 0; row < _height; row++)
            for (int col = 0; col < _width; col++)
            {
                int idx = row * _width + col;
                bool mine = _cells[idx];
                bool reveal = _preReveals.Contains(idx);

                var cellRect = new Rect(ox + col * stride, oy + row * stride,
                                        CELL_SIZE, CELL_SIZE);

                bool hovered = cellRect.Contains(Event.current.mousePosition);
                if (hovered) _hoveredIdx = idx;

                // ── 颜色决策（优先级：mine > preReveal > empty）──
                Color bg;
                if (mine)
                    bg = hovered ? COLOR_MINE_HOVER : COLOR_MINE;
                else if (reveal)
                    bg = hovered ? COLOR_REVEAL_HOVER : COLOR_REVEAL;
                else
                    bg = hovered ? COLOR_EMPTY_HOVER : COLOR_EMPTY;

                EditorGUI.DrawRect(cellRect, bg);

                // ── 顶部高光线 ──
                var topLine = new Rect(cellRect.x, cellRect.y, cellRect.width, 2);
                EditorGUI.DrawRect(topLine, new Color(1, 1, 1, 0.18f));

                // ── 图标 ──
                if (mine)
                {
                    var iconStyle = new GUIStyle(GUI.skin.label)
                    { alignment = TextAnchor.MiddleCenter, fontSize = 14 };
                    GUI.Label(cellRect, "??", iconStyle);
                }
                else
                {
                    // 触发格标记（角标旗帜）
                    if (reveal)
                    {
                        var flagStyle = new GUIStyle(GUI.skin.label)
                        { alignment = TextAnchor.UpperRight, fontSize = 9 };
                        GUI.Label(cellRect, "??", flagStyle);
                    }

                    // 显示周围雷数
                    int adjCount = CountAdjacentMines(row, col);
                    if (adjCount > 0)
                    {
                        var numStyle = new GUIStyle(GUI.skin.label)
                        {
                            alignment = TextAnchor.MiddleCenter,
                            fontSize = 11,
                            fontStyle = FontStyle.Bold,
                            normal = { textColor = GetNumberColor(adjCount) }
                        };
                        GUI.Label(cellRect, adjCount.ToString(), numStyle);
                    }
                }

                // ── 左键点击（手动模式）──
                if (Event.current.type == EventType.MouseDown
                    && Event.current.button == 0
                    && hovered)
                {
                    if (_mode == EditorMode.Manual && _paintMode == PaintMode.Mine)
                    {
                        // 放置/移除地雷；若该格是触发格则同时移除触发格
                        _cells[idx] = !_cells[idx];
                        if (_cells[idx]) { _mines.Add(idx); _preReveals.Remove(idx); }
                        else { _mines.Remove(idx); }
                    }
                    else if (_paintMode == PaintMode.PreReveal && !mine)
                    {
                        // 放置/移除触发格（不允许在地雷上）
                        if (_preReveals.Contains(idx)) _preReveals.Remove(idx);
                        else _preReveals.Add(idx);
                    }
                    Event.current.Use();
                    Repaint();
                }
            }

        EditorGUILayout.EndScrollView();
        GUILayout.EndVertical();
    }

    // ════════════════════════════════════════════════════════════════
    //  辅助
    // ════════════════════════════════════════════════════════════════
    private int CountAdjacentMines(int row, int col)
    {
        int count = 0;
        for (int dr = -1; dr <= 1; dr++)
            for (int dc = -1; dc <= 1; dc++)
            {
                if (dr == 0 && dc == 0) continue;
                int nr = row + dr, nc = col + dc;
                if (nr >= 0 && nr < _height && nc >= 0 && nc < _width)
                    if (_cells[nr * _width + nc]) count++;
            }
        return count;
    }

    private static Color GetNumberColor(int n) => n switch
    {
        1 => new Color(0.10f, 0.30f, 0.90f),
        2 => new Color(0.10f, 0.60f, 0.20f),
        3 => new Color(0.85f, 0.15f, 0.15f),
        4 => new Color(0.10f, 0.10f, 0.55f),
        5 => new Color(0.55f, 0.08f, 0.08f),
        6 => new Color(0.08f, 0.55f, 0.55f),
        _ => new Color(0.10f, 0.10f, 0.10f),
    };

    private void DrawSectionHeader(string label, Color color)
    {
        var r = GUILayoutUtility.GetRect(1, HEADER_HEIGHT, GUILayout.ExpandWidth(true));
        EditorGUI.DrawRect(r, color);
        var s = new GUIStyle(EditorStyles.boldLabel)
        {
            normal = { textColor = Color.white },
            alignment = TextAnchor.MiddleLeft,
            fontSize = 11
        };
        EditorGUI.LabelField(new Rect(r.x + 6, r.y, r.width, r.height), label, s);
        GUILayout.Space(4);
    }

    // ════════════════════════════════════════════════════════════════
    //  自动生成
    // ════════════════════════════════════════════════════════════════
    private void AutoGenerate()
    {
        RebuildGrid();
        int total = _width * _height;
        int toPlace = Mathf.Min(_mineCount, total - 1);
        var indices = new List<int>(total);
        for (int i = 0; i < total; i++) indices.Add(i);

        // Fisher-Yates shuffle 取前 toPlace 个
        for (int i = 0; i < toPlace; i++)
        {
            int j = UnityEngine.Random.Range(i, indices.Count);
            (indices[i], indices[j]) = (indices[j], indices[i]);
            _cells[indices[i]] = true;
            _mines.Add(indices[i]);

        }
        Repaint();
    }

    // ════════════════════════════════════════════════════════════════
    //  保存
    // ════════════════════════════════════════════════════════════════
    private void SaveLevel()
    {
        // 创建目录
        if (!System.IO.Directory.Exists(_savePath))
            System.IO.Directory.CreateDirectory(_savePath);

        MinesweeperLevelData asset;
        string fullPath = $"{_savePath}/{_fileName}.asset";

        if (_targetAsset != null)
        {
            asset = _targetAsset;
        }
        else
        {
            // 若路径已存在则复用
            asset = AssetDatabase.LoadAssetAtPath<MinesweeperLevelData>(fullPath);
            if (asset == null)
            {
                asset = CreateInstance<MinesweeperLevelData>();
                AssetDatabase.CreateAsset(asset, fullPath);
            }
        }

        asset.width = _width;
        asset.height = _height;
        asset.minePositions = new List<int>(_mines);
        asset.SwitchMinesPosToArray();
        asset.preRevealPositions = new List<int>(_preReveals);
        asset.Validate();

        EditorUtility.SetDirty(asset);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        _targetAsset = asset;
        EditorUtility.FocusProjectWindow();
        Selection.activeObject = asset;

        Debug.Log($"[扫雷编辑器] 关卡已保存：{fullPath}  ({_mines.Count} 颗雷, {_preReveals.Count} 触发格)");
        EditorUtility.DisplayDialog("保存成功",
            $"关卡已保存至\n{fullPath}\n\n棋盘：{_width}×{_height}   雷数：{_mines.Count}   触发格：{_preReveals.Count}", "OK");
    }

    // ════════════════════════════════════════════════════════════════
    //  加载
    // ════════════════════════════════════════════════════════════════
    private void LoadFromAsset()
    {
        if (_targetAsset == null)
        {
            EditorUtility.DisplayDialog("提示", "请先在「目标 SO」字段选择一个关卡文件。", "OK");
            return;
        }

        _width = _targetAsset.width;
        _height = _targetAsset.height;
        _mines = new HashSet<int>(_targetAsset.minePositions);
        _preReveals = new HashSet<int>(_targetAsset.preRevealPositions);
        _cells = new bool[_width * _height];
        foreach (int idx in _mines)
            if (idx < _cells.Length) _cells[idx] = true;

        _fileName = _targetAsset.name;
        Repaint();
        Debug.Log($"[扫雷编辑器] 已加载：{_targetAsset.name}  ({_mines.Count} 颗雷, {_preReveals.Count} 触发格)");
    }
}