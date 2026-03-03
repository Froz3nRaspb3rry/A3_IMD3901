using UnityEngine;

//for collaboration mode
public class buttonCollab : MonoBehaviour
{
    public bool timerOn = false;
    [SerializeField] cheeseCount cheeseReset;
    [SerializeField] timer Timer;

    public bool gameMode; //true is collab, false is compete
    public GameObject collabUI;
    public GameObject competeUI;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Player") //when colliding with a player
        {
            Timer.resetTime = true; //reset timer
            timerOn = true; //start timer
            cheeseReset.Count = 0; //reset cheese counter
            gameMode = true; //set game mode
        }
    }

    void Start()
    {
        gameMode = true;
    }

    void Update()
    {
        if (gameMode == true) //change ui for collab mode
        { 
            collabUI.SetActive(true);
            competeUI.SetActive(false);                  
        }
    }

}
