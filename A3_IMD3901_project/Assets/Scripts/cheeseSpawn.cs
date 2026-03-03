using UnityEngine;

//spawn in cheese
public class cheeseSpawn : MonoBehaviour
{
    public int cheeseWorld = 0;
    [SerializeField] buttonCollab cheeseOn;

    public GameObject cheese;
    GameObject cheeseCopy;

    void Update()
    {
        //if in a game
        if (cheeseOn.timerOn == true)
        { 
            if (cheeseWorld < 12)//makes sure there is always at least 12 cheeses in world
            { 
                cheeseCopy = Instantiate(cheese);
                cheeseWorld++;

                //random place to put cheese instance
                int x = Random.Range(-28, 28);
                int z = Random.Range(-28, 27);
                cheeseCopy.transform.position = new Vector3(x, 0, z);
                cheeseCopy.SetActive(true);
            }
        }
    }
}
