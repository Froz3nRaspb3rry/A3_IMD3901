using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

//using tutorial: https://www.youtube.com/watch?v=4w9yjktR83U
public class cheeseCount : MonoBehaviour
{
    [SerializeField] Text cheeseText;

    int cheeseNum;
    void Start()
    {
        UpdateHUD();
    }

    public int Count
    {
        get
        {
            return cheeseNum;
        }
        set
        {
            cheeseNum = value;
            UpdateHUD();
        }
    }

    private void UpdateHUD()
    {
        cheeseText.text = cheeseNum.ToString();
    }


}
