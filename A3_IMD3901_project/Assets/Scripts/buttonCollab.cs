using UnityEngine;

public class buttonCollab : MonoBehaviour
{
    public bool timerOn = false;
    [SerializeField] cheeseCount cheeseReset;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            timerOn = true;
            cheeseReset.Count = 0;


        }
    }
}
