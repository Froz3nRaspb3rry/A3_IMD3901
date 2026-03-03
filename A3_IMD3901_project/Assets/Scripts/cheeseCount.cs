using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

//using tutorial: https://www.youtube.com/watch?v=4w9yjktR83U
public class cheeseCount : MonoBehaviour
{
    [SerializeField] TMP_Text cheeseText;
    [SerializeField] TMP_Text recordText;

    int cheeseNum;
    int recordNum = 40;
    void Start()
    {
        UpdateHUD();
    }
    void Update()
    {
        if (cheeseNum > recordNum)
        {
            //new record
            recordNum = cheeseNum;
        }
        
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
            //UpdateHUD();
        }
    }

    private void UpdateHUD()
    {
        cheeseText.text = cheeseNum.ToString();
        recordText.text = recordNum.ToString();
    }


}
