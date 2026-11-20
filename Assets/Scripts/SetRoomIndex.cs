using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetRoomIndex : MonoBehaviour
{
    [SerializeField] private int targetIndex;
    [SerializeField] private CameraMove cam;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            LevelManager.instance.roomIndex = targetIndex;
            cam.MoveToNewRoom(LevelManager.instance.RoomCams[LevelManager.instance.roomIndex]);
        }
    }
}
