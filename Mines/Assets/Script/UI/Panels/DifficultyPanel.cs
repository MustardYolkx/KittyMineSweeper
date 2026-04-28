using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;
using static UnityEngine.Rendering.VirtualTexturing.Debugging;

public class DifficultyPanel : BasePanel
{
    public GameObject difficultyButtonPrefab;
    public Transform difficultyButtonContainer;

    public List<GameObject> adjustInputfield = new List<GameObject>();
    public List<TextMeshProUGUI> sizeInfoText = new List<TextMeshProUGUI>();

    public TextMeshProUGUI modeContent;
    public Button confirmButton;
    private new CanvasGroup canvasGroup;
    private Vector2 targetPos;
    public override void OnInit(AsyncOperationHandle handle)
    {
        base.OnInit(handle);
        //GenerateDifficultyButton();
        
        Init();
        
    }
    public override void OnInit()
    {
        base.OnInit();
        Init();
    }
    public void Init()
    {
        GameManager.Instance.OnDifficultyChange += OnDifficultyChange;
        GenerateDifficultyButton();
        targetPos = GetComponent<RectTransform>().anchoredPosition;
        confirmButton.onClick.AddListener(() =>
        {
            MinesweeperManager.Instance.width = int.Parse(adjustInputfield[0].GetComponentInChildren<TMP_InputField>().text);
            MinesweeperManager.Instance.height = int.Parse(adjustInputfield[1].GetComponentInChildren<TMP_InputField>().text);
            MinesweeperManager.Instance.mineCount = int.Parse(adjustInputfield[2].GetComponentInChildren<TMP_InputField>().text);
            MinesweeperManager.Instance.RestartGame();
        });

    }
    private void OnDifficultyChange()
    {
        foreach(GameObject obj in adjustInputfield)
        {
            if(GameManager.Instance.GetCurrentDIfficulty() == Difficulty.Custom)
            {
                obj.SetActive(true);
                confirmButton.gameObject.SetActive(true);
            }
            else
            {
                obj.SetActive(false);
                confirmButton.gameObject.SetActive(false);
            }
        }
        modeContent.text = GameManager.Instance.GetCurrentDIfficulty().ToString();
        SetSizeInfo();
    }
    private void SetSizeInfo()
    {
        sizeInfoText[0].text = MinesweeperManager.Instance.width.ToString();
        adjustInputfield[0].GetComponentInChildren<TMP_InputField>().text = sizeInfoText[0].text;

        sizeInfoText[1].text = MinesweeperManager.Instance.width.ToString();
        adjustInputfield[1].GetComponentInChildren<TMP_InputField>().text = sizeInfoText[1].text;

        sizeInfoText[2].text = MinesweeperManager.Instance.width.ToString();
        adjustInputfield[2].GetComponentInChildren<TMP_InputField>().text = sizeInfoText[2].text;
    }
    //private void Start()
    //{
    //    //GenerateDifficultyButton();
    //}
    public override void OnOpen(params object[] args)
    {
        base.OnOpen(args);
        GetComponent<CanvasGroup>().interactable = true;
        OpenAnim();
        //canvasGroup.blocksRaycasts = true;
        
    }
    void GenerateDifficultyButton()
    {
        if (difficultyButtonPrefab != null)
        {
            if (difficultyButtonContainer.childCount > 0)
            {
                foreach (Transform child in difficultyButtonContainer)
                {
                    Destroy(child.gameObject);
                }
            }
        }
        foreach (Difficulty state in System.Enum.GetValues(typeof(Difficulty)))
        {
            GameObject buttonObj = Instantiate(difficultyButtonPrefab, difficultyButtonContainer);
            buttonObj.GetComponent<DifficultyButton>().OnInit(state);
        }
    }

    void OpenAnim()
    {
        Vector2 startPos = targetPos + new Vector2(GetComponent<RectTransform>().sizeDelta.x, 0);
        GetComponent<RectTransform>().anchoredPosition = startPos;
        float animTime = 0.2f;
        LeanTween.move(GetComponent<RectTransform>(), targetPos, animTime).setEaseOutSine();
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
        StartCoroutine(CloseAnimSequence());
    }
    IEnumerator CloseAnimSequence()
    {
        GetComponent<CanvasGroup>().interactable = false;
        Vector2 startPos = targetPos + new Vector2(GetComponent<RectTransform>().sizeDelta.x, 0);
        //GetComponent<RectTransform>().anchoredPosition = startPos;
        float animTime = 0.2f;
        LeanTween.move(GetComponent<RectTransform>(), startPos, animTime).setEaseOutSine();
        yield return new WaitForSeconds(animTime);
        base.OnClose();
    }
    public override void OnDestroy()
    {
        base.OnDestroy();
    }

}
