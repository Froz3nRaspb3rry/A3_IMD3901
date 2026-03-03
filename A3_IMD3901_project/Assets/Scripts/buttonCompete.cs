using UnityEngine;

// for compete game mode
public class buttonCompete : MonoBehaviour
{
    [SerializeField] cheeseCount cheeseReset;
    [SerializeField] timer Timer;

    [SerializeField] buttonCollab button; //true is collab, false is compete
    public GameObject collabUI;
    public GameObject competeUI;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Player") //collide with a player
        {
            Timer.resetTime = true; //reset timer
            button.timerOn = true; //start timer
            cheeseReset.p1Count = 0; //reset scores
            cheeseReset.p2Count = 0;
            button.gameMode = false; //set game mode
        }
    }

    void Update()
    {
        if (button.gameMode == false) //change to competetion ui
        {
            collabUI.SetActive(false);
            competeUI.SetActive(true);
        }
    }
}
