using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Key : MonoBehaviour
{
    //maybe make a system that permanently unlocks a door after a room is complete, in case the player wants to backtrack
    public bool obtained;
    private LockDoor door;

    private void Awake()
    {
        obtained = false;
        door = this.GetComponentInParent<LockDoor>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") || collision.gameObject.CompareTag("Bullet"))
        {
            obtained = true;
            door.AttemptToOpen();
            this.gameObject.SetActive(false);
        }
        
    }

}
