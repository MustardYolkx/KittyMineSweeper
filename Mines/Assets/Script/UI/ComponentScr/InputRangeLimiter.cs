using UnityEngine;
using TMPro; // 记得引用命名空间
using UnityEngine.UI;

public class InputRangeLimiter : MonoBehaviour
{
    public TMP_InputField inputField;
    public int minValue = 1;
    public int maxValue = 100;

    public Button leftButton;
    public Button rightButton;
    void Start()
    {
        inputField = GetComponent<TMP_InputField>();
        //leftButton = UIManager.FindDeepChild(transform, "LeftButton").GetComponent<Button>();
        //rightButton = UIManager.FindDeepChild(transform, "RightButton").GetComponent<Button>();
        // 动态绑定结束编辑的事件
        inputField.onValueChanged.AddListener(ValidateInput);

        leftButton.onClick.AddListener(() =>
        {
            if(int.TryParse(inputField.text, out int value))
            {
                int currentNumber = value;
                value--;
                ValidateInput(value.ToString());
            }
            
        });

        rightButton.onClick.AddListener(() =>
        {
            if (int.TryParse(inputField.text, out int value))
            {
                int currentNumber = value;
                value++;
                ValidateInput(value.ToString());
            }

        });
    }

    void ValidateInput(string input)
    {
        if (int.TryParse(input, out int value))
        {
            // 核心逻辑：使用 Clamp 限制范围
            int clampedValue = Mathf.Clamp(value, minValue, maxValue);

            // 如果输入值超标，纠正它
            inputField.text = clampedValue.ToString();
        }
        else
        {
            // 如果输入为空或非法，重置为最小值
            inputField.text = minValue.ToString();
        }
    }
}