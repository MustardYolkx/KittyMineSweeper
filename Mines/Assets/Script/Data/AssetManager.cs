using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class AssetManager : IAsyncInit
{
    public static AssetManager Instance { get; private set; }

    //public bool uiPanelComplete = false;
    //public bool farmBackgroundAssetLoadComplete = false;
    //public bool questDataLoadComplete = false;


    //农场相关数据
    public Dictionary<string,GameObject> ui_panels = new Dictionary<string,GameObject>();
    public Dictionary<string,GameObject> assets_FarmBackground = new Dictionary<string,GameObject>();

    public Action UIPanelComplete;
    public Action<AssetManager> OnAssetLoadComplete;
    //private void Awake()
    //{
    //    if (Instance != null && Instance != this)
    //    {
    //        Destroy(this.gameObject);
    //        return;
    //    }
    //    Instance = this;
    //    DontDestroyOnLoad(this.gameObject);
        

    //}

    public async Task Initialize()
    {

       await GenerateUIPanelAwaitAsync();
    }
        // Start is called before the first frame update
    //    void Start()
    //{
    //    //StartCoroutine(AssetLoadSequence());
    //    GenerateInFarmAniamDictAsync();
    //    GenerateFarmBackgroundDict();

    //}


    #region uiPanels

    public async Task GenerateUIPanelAwaitAsync()
    {
        ui_panels.Clear();

        Debug.Log("开始批量加载资源...");

        // 1. 通过 Label 加载所有 GameObject 类型的资源
        // 参数说明：标签名, 每加载完一个资源的回调, 如果加载失败是否抛出异常
        AsyncOperationHandle<IList<GameObject>> handle =
            Addressables.LoadAssetsAsync<GameObject>("UIPanels", (asset) =>
            {
                // 2. 每加载好一个，就存入字典
                // asset.name 通常是你的资源名，也可以用内部索引
                if (!ui_panels.ContainsKey(asset.name))
                {
                    ui_panels.Add(asset.name, asset);
                    Debug.Log($"已缓存资源: {asset.name}");
                }
            });

        // 3. 等待整个操作完成
        await handle.Task;

        if (handle.Status == AsyncOperationStatus.Succeeded)
        {
            Debug.Log($"所有资源加载完毕，共加载: {ui_panels.Count} 个");
            //_isReady.SetResult(true);
        }
        else
        {
            Debug.LogError("资源加载失败");
            //_isReady.SetResult(false);
        }

        //await handle.Task;
        //foreach (GameObject obj in handle.Result)
        //{
        //    ui_panels.Add(obj.name, obj);
        //}
    }
    public void GenerateUIPanelAsync()
    {
        ui_panels.Clear();

       
        
        AsyncOperationHandle<IList<GameObject>> handle = AssetLoader.GenerateTargetList<GameObject>("UIPanels");

        handle.Completed += (op) =>
        {
            foreach (GameObject obj in handle.Result)
            {
                ui_panels.Add(obj.name, obj);
            }
            UIPanelComplete.Invoke();
        };
    }

    public GameObject GetUIPanels(string panelName)
    {
        GameObject panelObj = ui_panels[panelName];
        return panelObj;
    }
    #endregion
   



}
