using UnityEngine;

public class cheeseDelete : MonoBehaviour
{
    public cheeseSpawn delete;
    public cheeseCount count;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            Destroy(gameObject);
            delete.cheeseWorld--;
            count.Count++;
        }
    }
}
