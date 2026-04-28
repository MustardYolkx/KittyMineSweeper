using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class LevelSelectButton : MonoBehaviour
{
    public int levelIndex;
    public TextMeshProUGUI levelStr;
    public Button selectButton;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnSelectButtonInit(int id)
    {
        levelIndex = id;
        selectButton = GetComponent<Button>();
        levelStr = GetComponentInChildren<TextMeshProUGUI>();
        if(levelStr != null)
        {
            levelStr.text = id.ToString();

        }
        //if(selectButton != null)
        //{
        //    selectButton.onClick.AddListener(() => { OnSelectButtonClick(); });
        //}
    }

    public void OnSelectButtonClick()
    {
       
        
        UIManager.Instance.CloseUI(UIPanelPathSet.LevelSelectPanel);
        UIManager.Instance.CloseUI(UIPanelPathSet.Settings);
        DataManager.Instance.SetPlayerDefualtData(PlayerDefualtDataType.Level, levelIndex);
        
    }
}
