using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeCameraMode : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        CameraMove.instance.roomCamMode = !CameraMove.instance.roomCamMode;
    }
}
