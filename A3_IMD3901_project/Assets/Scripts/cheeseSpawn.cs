using UnityEngine;

public class cheeseSpawn : MonoBehaviour
{
    public int cheeseWorld = 0;

    public GameObject cheese;
    GameObject cheeseCopy;

    // Update is called once per frame
    void Update()
    {
        //print(cheeseCount); 

        if (cheeseWorld < 12) {

            cheeseCopy = Instantiate(cheese);
            cheeseWorld++;

            int x = Random.Range(-28, 28);
            int z = Random.Range(-28, 27);
            cheeseCopy.transform.position = new Vector3(x, 0, z);
            cheeseCopy.SetActive(true);
        }
    }

    //private void OnCollisionEnter(Collision collision)
    //{
    //    if (collision.gameObject.tag == "Collectable")
    //    {
    //        //print("YUMYUM");
    //        cheeseWorld--;
    //    }
    //}

}
