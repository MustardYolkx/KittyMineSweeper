using Spine;
using Spine.Unity;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameWinPanel : BasePanel
{
    public GameObject perfectIcon;
    public SkeletonGraphic perfectSpineAnim;

    public GameObject contentPanel;
    Vector2 originPerfectIconPosition;
    private TextMeshProUGUI levelIndexText;
    [HideInInspector]public Button nextLevel;

    [HideInInspector] public Button restartLevel;
    private Button backHomeButton;
    private Button confirmButton;
    [HideInInspector] public SkeletonGraphic skeletonGraphic;

    private bool isOpen;
    private string panelPath;

    public GameObject coinClaimPanelPrefab;
    // 滑动条相关属性
    [Header("Gold Reward Settings")]
    public GameObject coinClaimPanel;
    public MultiplierSlider multiplierSlider;
    public Button adCollectButton;
    public Button normalCollectButton;
    public TextMeshProUGUI adRewardText; // 显示“领取 X2500”
    public TextMeshProUGUI normalCollectText;

    [Header("Gold Reward No Ad")]
    public GameObject coinClaimPanel_NoAD;
    public Button normalCollectButton_NoAD;
    public TextMeshProUGUI normalCollectText_NoAD;

    [Header("广告加载等待")]
    public GameObject adLoadingPanel;
    public TextMeshProUGUI adLoadingText;
    public Button adLoadingCancelButton;
    public Coroutine loadingTextCoroutine;

    [Header("Animations")]
    public SkeletonGraphic victoryAnim_spine;
    private int baseLevelGold = 100; // 假设本关基础奖励

    private Coroutine _adRetryCoroutine; // 用于记录正在运行的广告重试协程
    public override void OnInit(AsyncOperationHandle handle)
    {
        base.OnInit(handle);
        string gameWinPanelPath = UIPanelPathSet.GameWinPanel;
        //string gameWinPanelPath = $"{defaultPath}GameWinPanel_{LevelManager.Instance.levelName}.prefab";

        panelPath = gameWinPanelPath;

        nextLevel = UIManager.FindDeepChild(transform, "NextLevelButton").gameObject.GetComponent<Button>();
        restartLevel = UIManager.FindDeepChild(transform, "RestartButton").gameObject.GetComponent<Button>();
        confirmButton = UIManager.FindDeepChild(transform, "ConfirmButton").gameObject.GetComponent<Button>();
        //backHomeButton = UIManager.FindDeepChild(transform, "BackHomeButton").gameObject.GetComponent<Button>();
        if(UIManager.FindDeepChild(transform, "LevelIndex") != null)
        {

            levelIndexText = UIManager.FindDeepChild(transform, "LevelIndex").gameObject.GetComponent<TextMeshProUGUI>();
        }
        //skeletonGraphic = UIManager.FindDeepChild(transform, "HamburgerSpineAnim").gameObject.GetComponent<SkeletonGraphic>();
        //originPerfectIconPosition = perfectIcon.GetComponent<RectTransform>().anchoredPosition;
        nextLevel.onClick.AddListener(() =>
        {

            //MahjongGameManager2D.Instance.StopAllCoroutines();
            //GameManager.Instance.AddLevel(1);
            //UIManager.Instance.CloseUI(panelPath);
            //MahjongGameManager2D.Instance.ResetLevel();
            //AdManager.Instance.OnLevelCompleted();


        });
        restartLevel.onClick.AddListener(() =>
        {
            //GameManager.Instance.AddLevel(-1);
            
            //MahjongGameManager2D.Instance.ResetLevel();
            UIManager.Instance.CloseUI(panelPath);
        });
        confirmButton.onClick.AddListener(() =>
        {
            //DataManager.Instance.SetPlayerDefualtData(PlayerDefualtDataType.Level, 1);
            //DataManager.Instance.SetPlayerDefualtData(PlayerDefualtDataType.LevelConfigPath, 0);
            //DataManager.Instance.ResetAllLevelData();
            //GameManager.Instance.ChangeLevel(1);
            //UIManager.Instance.CloseAllPanel();
            //SceneLoader.Instance.LoadScene("InitialScene");
            //MahjongGameManager2D.Instance.ResetLevel();
        });


        //backHomeButton.onClick.AddListener(() =>
        //{
        //    MahjongGameManager2D.Instance.StopAllCoroutines();
        //    UIManager.Instance.CloseUI(UIPanelPathSet.PauseButtonPanel);
        //    UIManager.Instance.CloseAllPanel();
        //    SceneLoader.Instance.LoadScene("MainScene");
        //});


    }
    IEnumerator ButtonOnPressedAnim()
    {
        float appearTime = 0.2f;
        Vector2 originScale = transform.localScale;
        Vector2 targetScale = transform.localScale*1.1f;
        //transform.localScale = Vector2.zero;
        LeanTween.scale(gameObject, targetScale, appearTime).setEaseInOutElastic().setIgnoreTimeScale(true);
        yield return new WaitForSecondsRealtime(appearTime);
        
    }
    public void BreathVFX(GameObject obj)
    {
        Vector2 originScale = obj.transform.localScale;
        Vector2 targetScale = originScale * 1.2f;
        float animTime = 1f;
        LeanTween.scale(obj, targetScale, animTime).setLoopPingPong().setIgnoreTimeScale(true);
    }
    IEnumerator CheckIsEmergeAnimComplete()
    {
        perfectIcon.gameObject.SetActive(false);
        perfectSpineAnim.gameObject.SetActive(false);
        //if (LevelManager.Instance.isPerfect)
        //{
        //    perfectIcon.gameObject.SetActive(true);
        //    StartCoroutine(PerfectIconAnim());
        //}
        //else
        //{
        //    perfectSpineAnim.gameObject.SetActive(true);
        //    perfectSpineAnim.AnimationState.SetAnimation(0, "idle", false);
        //}
        //if (GameManager.Instance.levelIndex >= GameManager.Instance.AllLevelNumberCount())
        //{
        //    nextLevel.gameObject.SetActive(false);
        //}
        //else
        //{
        //    nextLevel.gameObject.SetActive(true);
        //}
            Spine.Animation emerge = skeletonGraphic.Skeleton.Data.FindAnimation("emerge");
        TrackEntry track_Emerge = skeletonGraphic.AnimationState.SetAnimation(0, emerge, false);
        //skeletonGraphic.AnimationState.GetCurrent(0);
        Spine.Animation idle= skeletonGraphic.Skeleton.Data.FindAnimation("idle");
        while (!track_Emerge.IsComplete)
        {
            yield return null;
        }
        skeletonGraphic.AnimationState.SetAnimation(0, idle, true);
        


        yield return null;
        //if (GameManager.Instance.levelIndex >= GameManager.Instance.AllLevelNumberCount())
        //{
            
        //    yield return new WaitForSecondsRealtime(1f);
        //    UIManager.FindDeepChild(transform, "ThankYouForPlaying").gameObject.SetActive(true);
        //}
    }
    IEnumerator PerfectIconAnim()
    {
        float animTime = 0.2f;
        perfectIcon.GetComponent<RectTransform>().anchoredPosition = originPerfectIconPosition;
        Vector2 pos = perfectIcon.GetComponent<RectTransform>().anchoredPosition;
        Vector2 targetPos = pos + new Vector2(0, 50);
        Vector2 targetScale = new Vector2(3f, 3f);
        Color originColor = perfectIcon.GetComponent<Image>().color;
        perfectIcon.transform.localScale = Vector2.zero;
        yield return new WaitForSecondsRealtime(0.5f);

        perfectIcon.GetComponent<Image>().color = new Color(originColor.r, originColor.g, originColor.b, 0.5f);
        LeanTween.move(perfectIcon.GetComponent<RectTransform>(), targetPos, animTime).setEaseOutQuad().setIgnoreTimeScale(true);
        LeanTween.scale(perfectIcon, targetScale,animTime).setEaseOutQuad().setIgnoreTimeScale(true);
        yield return new WaitForSecondsRealtime(animTime);
        yield return new WaitForSecondsRealtime(0.15f);
        CameraShakeManager.Shake(0.1f, 1, 1);
        LeanTween.alpha(perfectIcon.GetComponent<RectTransform>(), 1f, 0.1f).setIgnoreTimeScale(true);
            
        LeanTween.scale(perfectIcon, Vector2.one, 0.1f).setEaseInQuart().setIgnoreTimeScale(true);
    }
    public override void OnOpen(params object[] args)
    {
        base.OnOpen(args);
        
        normalCollectButton.interactable = true;
        adCollectButton.interactable = true;
        normalCollectButton_NoAD.interactable = true;
        //restartLevel.gameObject.SetActive(false);
        UIManager.FindDeepChild(transform, "ThankYouForPlaying").gameObject.SetActive(false);
        //levelIndexText.text =$"Level {GameManager.Instance.levelIndex}" ;

        
        //    StartCoroutine(CheckIsEmergeAnimComplete());
        StartCoroutine(AppearAnim());
        //if (GameManager.Instance.levelIndex >= GameManager.Instance.AllLevelNumberCount())
        //{
        //    nextLevel.gameObject.SetActive(false);
        //}
        //else
        //{
        //    nextLevel.gameObject.SetActive(true);
        //    StartCoroutine(NextButtonAnim());
        //}
        SetBreathObjs();
        //UIManager.Instance.CloseUI(UIPanelPathSet.PauseButtonPanel);

    }
    private void SetBreathObjs()
    {
        LeanTween.cancel(adRewardText.gameObject);
        
        LeanTween.cancel(normalCollectText_NoAD.gameObject);
        adRewardText.transform.localScale = Vector3.one;
        normalCollectText_NoAD.transform.localScale = Vector3.one;
        BreathVFX(adRewardText.gameObject);
        BreathVFX(normalCollectText_NoAD.gameObject);
    }
    //private void SetMutiplierPanelShow()
    //{
    //    if (GameManager.Instance.levelIndex >= 10)
    //    {
    //        coinClaimPanel.SetActive(true);
    //        coinClaimPanel_NoAD.SetActive(false);
    //    }
    //    else
    //    {
    //        coinClaimPanel.SetActive(false);
    //        coinClaimPanel_NoAD.SetActive(true);
    //    }
    //}
    //private void SetCoinAmount()
    //{
    //    if (GameManager.Instance.GetCurrentLevelConfig().levelName == "Special Level")
    //    {
    //        baseLevelGold = 200;

    //    }
    //    else
    //    {
    //        baseLevelGold = 100;
            
    //    }
    //    normalCollectText.text = $"+{baseLevelGold}";
    //    normalCollectText_NoAD.text = $"+{baseLevelGold}";
    //    if (multiplierSlider != null)
    //    {
    //        multiplierSlider.SetupTiers(baseLevelGold);
    //    }
    //}
    IEnumerator NextButtonAnim()
    {
        Vector2 targetScale = new Vector2(1.2f, 1.2f);
        nextLevel.transform.localScale = Vector2.one;
        float animTime = 0.8f;
        LeanTween.scale(nextLevel.gameObject, targetScale, animTime).setEaseInOutQuad().setIgnoreTimeScale(true);
        yield return new WaitForSecondsRealtime(animTime);
        LeanTween.scale(nextLevel.gameObject, Vector2.one, animTime).setEaseInOutQuad().setIgnoreTimeScale(true);
        yield return new WaitForSecondsRealtime(animTime);
        StartCoroutine(NextButtonAnim());
    }
    IEnumerator AppearAnim()
    {
        if (victoryAnim_spine != null)
        {
            victoryAnim_spine.gameObject.SetActive(false);
        }

            float appearTime = 0.7f;
        Vector2 targetScale = contentPanel.transform.localScale;
        contentPanel.transform.localScale = Vector2.zero;
        LeanTween.scale(contentPanel, targetScale, appearTime).setEaseInOutElastic().setIgnoreTimeScale(true);

        
        if( victoryAnim_spine!=null)
        {
            victoryAnim_spine.gameObject.SetActive(true);
            victoryAnim_spine.AnimationState.SetAnimation(0, "animation", false);
            victoryAnim_spine.AnimationState.AddAnimation(0, "title_loop", true, 0);
        }
        yield return new WaitForSecondsRealtime(appearTime / 2);
        yield return new WaitForSecondsRealtime(1.5f);
        //if (GameManager.Instance.levelIndex >= GameManager.Instance.AllLevelNumberCount())
        //{

        //    yield return new WaitForSecondsRealtime(1f);
            
        //    UIManager.FindDeepChild(transform, "ThankYouForPlaying").gameObject.SetActive(true);
        //}
        //StartCoroutine(CheckIsEmergeAnimComplete());
    }

   
    void Update()
    {
        if (multiplierSlider != null && adRewardText != null)
        {
            int targetMaxGold = multiplierSlider.GetCurrentMaxGold();
            float multiplier = (float)targetMaxGold / baseLevelGold;
            //adRewardText.text = $"Collect x{multiplier:F1}"; // 例如显示 "Collect x5.0"
            adRewardText.text = $"+{targetMaxGold}"; // 例如显示 "Collect x5.0"
        }
    }
    
    public override void OnPause()
    {
        base.OnPause();
    }

    public override void OnResume()
    {
        base.OnResume();
        
    }

    public override void OnClose()
    {
        base.OnClose();
        
        StopAllCoroutines();
    }

    public override void OnDestroy()
    {
        base.OnDestroy();
    }
    #region Animation
    //public int BreathVFX(GameObject obj)
    //{
    //    Vector2 originScale = obj.transform.localScale;
    //    Vector2 targetScale = originScale * 1.2f;
    //    float animTime = 1f;
    //    return LeanTween.scale(obj, targetScale, animTime).setLoopPingPong().setIgnoreTimeScale(true).id;
    //}

    #endregion
    
    
}
