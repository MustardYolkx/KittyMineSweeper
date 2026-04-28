using Spine.Unity.Editor;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DifficultyButton : MonoBehaviour
{

    public Difficulty currentDifficulty;
    private Button btn;
    private TextMeshProUGUI buttonText;
    // Start is called before the first frame update
    void Start()
    {
       
    }

    void OnDifficultyButtonClick()
    {
        
        if (currentDifficulty == Difficulty.Easy)
        {
            WidthHeightMineSet(9, 9, 10);
        }
        else if (currentDifficulty == Difficulty.Normal)
        {
            WidthHeightMineSet(16, 16, 40);
        }
        else if (currentDifficulty == Difficulty.Hard)
        {
            WidthHeightMineSet(30, 16, 99);
        }
        else if (currentDifficulty == Difficulty.Expert) 
        {
            WidthHeightMineSet(40, 20, 150);
        }
        GameManager.Instance.SwitchDifficulty(currentDifficulty);
    }
    void WidthHeightMineSet(int width, int height,int Mines)
    {
        MinesweeperManager.Instance.width = width;
        MinesweeperManager.Instance.height = height;
        MinesweeperManager.Instance.mineCount = Mines;
        MinesweeperManager.Instance.RestartGame();
    }
    public void OnInit(Difficulty diff)
    {
        SetDifficulty(diff);
        btn = GetComponentInParent<Button>();

        btn.onClick.AddListener(() =>
        {
            OnDifficultyButtonClick();
        });
        GameManager.Instance.OnDifficultyChange += SwitchState;
        buttonText = GetComponentInChildren<TextMeshProUGUI>();
        buttonText.text = diff.ToString();
        if(currentDifficulty == GameManager.Instance.GetCurrentDIfficulty())
        {
            GameManager.Instance.SwitchDifficulty(currentDifficulty);
        }
    }
    
    void SetDifficulty(Difficulty diff)
    {
        currentDifficulty = diff;

    }

    #region State
    void SwitchState()
    {
        if(GameManager.Instance.GetCurrentDIfficulty() == currentDifficulty)
        {
            SameDifficulty();
        }
        else
        {
            NotSameDifficulty();
        }
    }
    void SameDifficulty()
    {
        btn.interactable = false;
        GetComponent<Image>().color = Color.grey;
    }

    void NotSameDifficulty()
    {
        btn.interactable = true;
        GetComponent<Image>().color = Color.white;
    }
    #endregion
}
