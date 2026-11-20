using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMove : MonoBehaviour
{
    public static CameraMove instance;
    public bool currentlySparking;
    //public bool followPlayer;
    public bool roomCamMode; //false if in follow player mode
    //Room Cam
    [SerializeField] private float speed;
    private float currentPosX;
    private float currentPosY;
    private Vector3 velocity = Vector3.zero;
    
 

    //Player Cam
    public Transform player;

    [SerializeField] private float aheadDist;
    [SerializeField] private float followSpeed;
    private float lookAheadx;
    private float lookAheady;
    private float ySign;
    private void Awake()
    {
        instance = this;
        currentlySparking = false;
        roomCamMode = true;
        //currentPosX = 10.21f;
        //currentPosY = 5f;
    }
    void Update()
    {
        if (!currentlySparking)
        {
            if (roomCamMode)
            {
                transform.position = Vector3.SmoothDamp(transform.position, new Vector3(currentPosX, currentPosY, -10), ref velocity, speed);
                
            }
            
        }
        if (!roomCamMode)
        {
            //ySign = Mathf.Sign(player.gameObject.GetComponent<Rigidbody2D>().velocity.y);
            transform.position = new Vector3(player.position.x + lookAheadx, player.position.y, -10);
            lookAheadx = Mathf.Lerp(lookAheadx, (aheadDist * player.localScale.x), Time.deltaTime * followSpeed);
        }
    }
    public void MoveToNewRoom(Transform _newRoom)
    {
        currentPosX = _newRoom.position.x;
        currentPosY = _newRoom.position.y;
    }
}
