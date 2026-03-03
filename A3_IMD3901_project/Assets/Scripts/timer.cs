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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentTime = startTime;
    }

    // Update is called once per frame
    void Update()
    {
        if (timerBool.timerOn == true)
        {
            currentTime = currentTime - Time.deltaTime; 
            if (currentTime <= 0)
            {
                timerBool.timerOn = false;
                currentTime = startTime;
            }
        }
        TimeSpan time = TimeSpan.FromSeconds(currentTime);
        textHUD.text = time.Minutes.ToString() + ":" + time.Seconds.ToString();

    }
}
