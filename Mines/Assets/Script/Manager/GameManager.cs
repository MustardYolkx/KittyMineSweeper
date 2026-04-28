using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Threading.Tasks;
public interface IAsyncInit
{
    // 所有的管理器都要实现这个方法
    Task Initialize();
}
public class GameManager : MonoBehaviour
{
    #region Instance
    private static GameManager instance;
    public static GameManager Instance
    {
        get { return instance; }
    }
    #endregion
    public Action OnDifficultyChange;
    public Action OnGameReady;
    private Difficulty currentDifficulty;

    private List<IAsyncInit> _modules = new List<IAsyncInit>();
    public AssetManager AssetManager { get; private set; }
    public AudioManager Audio { get; private set; }
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        AssetManager = new AssetManager();
        _modules.Add(AssetManager);
        Audio = new AudioManager();
        StartModules();
    }


    private async void StartModules()
    {
        foreach (var module in _modules)
        {
            // 核心优势：统一调用，不管你是哪个模块
            Debug.Log($"正在初始化: {module.GetType().Name}");
            await module.Initialize();
        }
        OnGameReady?.Invoke();
        OnGameStart();
        Debug.Log("所有模块加载完毕，进入游戏！");
    }
    // Start is called before the first frame update
    void Start()
    {
        currentDifficulty = Difficulty.Easy;
    }
    public void OnGameStart()
    {
        
        UIManager.Instance.OpenUIFromAssetManager(UIPanelPathSet.MainGamePanel);
        //UIManager.Instance.OpenUIFromAssetManager(UIPanelPathSet.DifficultyPanel);
    }
    // Update is called once per frame
    void Update()
    {
        
    }

    public void SwitchDifficulty(Difficulty diff)
    {
        currentDifficulty = diff;
        OnDifficultyChange?.Invoke();
    }
    public Difficulty GetCurrentDIfficulty()
    {
        return currentDifficulty;
    }
}
