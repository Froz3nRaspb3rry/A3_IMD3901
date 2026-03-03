using UnityEngine;

public class cheeseDelete : MonoBehaviour
{
    public cheeseSpawn delete;
    public cheeseCount count;

    [SerializeField] buttonCollab stopTime;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            if (stopTime.timerOn == true)
            {

                Destroy(gameObject);
                delete.cheeseWorld--;
                count.Count++;
            }
        }
    }
}
