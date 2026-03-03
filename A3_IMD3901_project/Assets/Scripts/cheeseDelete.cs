using UnityEngine;

//cheese delete 
public class cheeseDelete : MonoBehaviour
{
    public cheeseSpawn delete;
    public cheeseCount count;
    public AudioSource munch;

    [SerializeField] buttonCollab stopTime;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Player") //collide with a player
        {
            if (stopTime.timerOn == true) //if currently in a gamemode
            {
                Destroy(gameObject);//delete instance
                delete.cheeseWorld--; //remove 1 from world counter
                munch.Play(); //play sound

                // for collab mode
                if(stopTime.gameMode == true)
                {
                    count.Count++;
                }

                //for compete mode
                if(stopTime.gameMode == false)
                {
                    //check what the collided player's name is
                    //add to that player's counter
                    if (collision.gameObject.name == "player1") 
                    {
                        count.p1Count++;
                    }
                    if (collision.gameObject.name == "player2")
                    {
                        count.p2Count++;
                    }

                }

            }
        }
    }
}
