using UnityEngine;
using Unity.Netcode;
using Unity.Multiplayer.Playmode;


public class playerID : NetworkBehaviour
{
    void Start()
    {
        //get owner id so we can tell what player it is
        if (OwnerClientId == 0)
        {
            gameObject.name = "player1";//change name to player number
        }
        if (OwnerClientId == 1)
        {
            gameObject.name = "player2";
        }
    }

}
