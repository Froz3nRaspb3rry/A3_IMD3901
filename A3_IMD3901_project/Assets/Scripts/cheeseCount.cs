using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

//counts cheeses collected and gives value to the UI
//started using tutorial: https://www.youtube.com/watch?v=4w9yjktR83U
public class cheeseCount : MonoBehaviour
{
    //text mesh pro
    [SerializeField] TMP_Text cheeseText;
    [SerializeField] TMP_Text recordText;
    [SerializeField] TMP_Text player1Text;
    [SerializeField] TMP_Text player2Text;

    //ints
    int cheeseNum;
    int recordNum = 40;
    int player1Num;
    int player2Num;

    void Start()
    {
        UpdateHUD();
    }
    void Update()
    {
        if (cheeseNum > recordNum)//if record is surpassed
        {
            //set new record
            recordNum = cheeseNum;
        }
        
        UpdateHUD();
    }

    //for collab mode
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

    //for compete mode
    public int p1Count 
    {
        get
        {
            return player1Num;
        }
        set
        {
            player1Num = value;
        }
    }
    public int p2Count 
    {
        get
        {
            return player2Num;
        }
        set
        {
            player2Num = value;
        }
    }

    //update ui
    private void UpdateHUD()
    {
        cheeseText.text = cheeseNum.ToString();
        recordText.text = recordNum.ToString();
        player1Text.text = player1Num.ToString();
        player2Text.text = player2Num.ToString();
    }


}
