using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LockDoor : MonoBehaviour
{
    //maybe instantiate as children instead of having them always in hierarchy

    //maybe make a system that permanently unlocks a door after a room is complete, in case the player wants to backtrack
    [SerializeField] private bool shouldPermaOpen;
    public bool permaOpen;

    public void AttemptToOpen()
    {
    
        foreach(Transform child in transform)
        {
            if (!child.gameObject.GetComponent<Key>().obtained) //what the fuck
            {
                return;
            }
        }
        //gameObject.SetActive(false);
        gameObject.GetComponent<BoxCollider2D>().isTrigger = true;
        Color doorColor = gameObject.GetComponent<SpriteRenderer>().color;
        gameObject.GetComponent<SpriteRenderer>().color = new Color(doorColor.r, doorColor.g, doorColor.b, 0.42f);



    }
    public void AttemptSetPermaOpen()
    {
        if (gameObject.GetComponent<BoxCollider2D>().isTrigger) // if the door is open
        {
            permaOpen = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && shouldPermaOpen)
        {
            AttemptSetPermaOpen();
        }
    }
}
