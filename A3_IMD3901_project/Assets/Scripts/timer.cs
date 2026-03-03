using UnityEngine;
using TMPro;
using System;

// from https://medium.com/@eveciana21/creating-a-stopwatch-timer-in-unity-f4dff748030d
public class timer : MonoBehaviour
{
    [SerializeField] buttonCollab timerBool;
    float currentTime;
    [SerializeField] int startTime; //minute
    [SerializeField] TMP_Text textHUD;
    public bool resetTime = false;

    void Start()
    {
        Reset();
    }

    void Update()
    {
        if (timerBool.timerOn == true) //checking if timer has been switched on
        {
            currentTime = currentTime - Time.deltaTime; 
            if (currentTime <= 0) //if time has reached 0, stop so it doesnt go in to negatives and reset
            {
                timerBool.timerOn = false;
                Reset();
            }
            if (resetTime == true) //for when buttons are hit, resset time
            {
                Reset();
                resetTime = false;
            }
        }
        TimeSpan time = TimeSpan.FromSeconds(currentTime);
        textHUD.text = time.Minutes.ToString() + ":" + time.Seconds.ToString();

    }

    public void Reset()
    {
        currentTime = startTime;
    }
}
