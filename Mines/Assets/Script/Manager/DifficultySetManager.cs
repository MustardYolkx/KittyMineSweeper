using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DifficultySetManager : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        SetInitDifficulty();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void SetInitDifficulty()
    {
        //GameManager.Instance.SwitchDifficulty(currentDifficulty);
        if (GameManager.Instance.GetCurrentDIfficulty() == Difficulty.Easy)
        {
            WidthHeightMineSet(9, 9, 10);
        }
        else if (GameManager.Instance.GetCurrentDIfficulty() == Difficulty.Normal)
        {
            WidthHeightMineSet(16, 16, 40);
        }
        else if (GameManager.Instance.GetCurrentDIfficulty() == Difficulty.Hard)
        {
            WidthHeightMineSet(30, 16, 99);
        }
        else if (GameManager.Instance.GetCurrentDIfficulty() == Difficulty.Expert)
        {

        }
    }

    void WidthHeightMineSet(int width, int height, int Mines)
    {
        MinesweeperManager.Instance.width = width;
        MinesweeperManager.Instance.height = height;
        MinesweeperManager.Instance.mineCount = Mines;
        MinesweeperManager.Instance.RestartGame();
    }
}
