using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Door : MonoBehaviour
{
    
    [SerializeField] private CameraMove cam;
    [SerializeField] private bool isHori; //false if "trapdoor"
    [SerializeField] private bool isToTopRight;
    

    public bool enteredFromLeftOrDown;
   
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (isHori)
            {
                enteredFromLeftOrDown = collision.transform.position.x < transform.position.x;
            }
            else
            {
                enteredFromLeftOrDown = collision.transform.position.y < transform.position.y;
            }
        }
    }
    private void OnTriggerExit2D(Collider2D collision) //i'll clean this up later lmao
    {
        print("yay");
        if (collision.gameObject.CompareTag("Player"))
        {
            if (isHori)
            {
                if (isToTopRight)
                {
                    if ((collision.transform.position.x > transform.position.x) && enteredFromLeftOrDown)
                    {
                        LevelManager.instance.roomIndex += 1;
                        cam.MoveToNewRoom(LevelManager.instance.RoomCams[LevelManager.instance.roomIndex]);
                        LevelManager.instance.respawnIndex++;
                    }
                    else if ((collision.transform.position.x < transform.position.x) && !enteredFromLeftOrDown)
                    {
                        LevelManager.instance.roomIndex -= 1;
                        cam.MoveToNewRoom(LevelManager.instance.RoomCams[LevelManager.instance.roomIndex]);
                        LevelManager.instance.respawnIndex--;
                    }
                }
                else
                {
                    if ((collision.transform.position.x > transform.position.x) && enteredFromLeftOrDown)
                    {
                        LevelManager.instance.roomIndex -= 1;
                        cam.MoveToNewRoom(LevelManager.instance.RoomCams[LevelManager.instance.roomIndex]);
                        LevelManager.instance.respawnIndex--;
                    }
                    else if ((collision.transform.position.x < transform.position.x) && !enteredFromLeftOrDown)
                    {
                        LevelManager.instance.roomIndex += 1;
                        cam.MoveToNewRoom(LevelManager.instance.RoomCams[LevelManager.instance.roomIndex]);
                        LevelManager.instance.respawnIndex++;
                    }
                }
            }
            else
            {
                if (isToTopRight)
                {
                    if ((collision.transform.position.y > transform.position.y) && enteredFromLeftOrDown)
                    {
                        LevelManager.instance.roomIndex += 1;
                        cam.MoveToNewRoom(LevelManager.instance.RoomCams[LevelManager.instance.roomIndex]);
                        LevelManager.instance.respawnIndex++;
                    }
                    else if ((collision.transform.position.y < transform.position.y) && !enteredFromLeftOrDown)
                    {
                        LevelManager.instance.roomIndex -= 1;
                        cam.MoveToNewRoom(LevelManager.instance.RoomCams[LevelManager.instance.roomIndex]);
                        LevelManager.instance.respawnIndex--;
                    }
                }
                else
                {
                    if ((collision.transform.position.y > transform.position.y) && enteredFromLeftOrDown)
                    {
                        LevelManager.instance.roomIndex -= 1;
                        cam.MoveToNewRoom(LevelManager.instance.RoomCams[LevelManager.instance.roomIndex]);
                        LevelManager.instance.respawnIndex--;
                    }
                    else if ((collision.transform.position.y < transform.position.y) && !enteredFromLeftOrDown)
                    {
                        LevelManager.instance.roomIndex += 1;
                        cam.MoveToNewRoom(LevelManager.instance.RoomCams[LevelManager.instance.roomIndex]);
                        LevelManager.instance.respawnIndex++;
                    }
                }
            }
        }

    }

}
