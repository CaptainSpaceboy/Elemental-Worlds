using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager instance;
    public Transform[] respawnPoints;
    public int respawnIndex;
    public Transform[] RoomCams;
    public int roomIndex;

    public GameObject playerPrefab;
    public GameObject hakkero;
    public GameObject newPlayer;
    [SerializeField] private GameObject mouseTracker;
    [SerializeField] private LockDoor[] allLockDoors;
    [SerializeField] private CameraMove cam;
    [SerializeField] private GameObject hakkeroPickup;
    public PlayerController pc;
    public RotateAround hakkeroScript;

    private void Awake()
    {
        instance = this;
        respawnIndex = 0;
        roomIndex = 0;

        cam.transform.position = RoomCams[roomIndex].transform.position;
        Load();
        cam.transform.position = RoomCams[roomIndex].transform.position;
        cam.MoveToNewRoom(RoomCams[roomIndex]);
        newPlayer = Instantiate(playerPrefab, respawnPoints[respawnIndex].position, Quaternion.identity);

        hakkeroScript = hakkero.GetComponent<RotateAround>();
        pc = newPlayer.GetComponent<PlayerController>();
        pc.mouseTracker = mouseTracker;
        hakkeroScript.player = newPlayer;
        //hakkeroScript = newPlayer.GetComponent<PlayerController>();
        OrbReset.player = newPlayer;
        Cursor.visible = false;

    }
    public void MoveCamInitial()
    {



    }
    public void Respawn()
    {
        newPlayer = Instantiate(playerPrefab, respawnPoints[respawnIndex].position, Quaternion.identity);

        hakkeroScript = hakkero.GetComponent<RotateAround>();
        pc = newPlayer.GetComponent<PlayerController>();
        pc.mouseTracker = mouseTracker;
        hakkeroScript.player = newPlayer;
        //hakkeroScript = newPlayer.GetComponent<PlayerController>();
        OrbReset.player = newPlayer;
        foreach (LockDoor lockDoor in allLockDoors)
        {
            if (!lockDoor.permaOpen)
            {
                lockDoor.gameObject.SetActive(true);
                lockDoor.gameObject.GetComponent<BoxCollider2D>().isTrigger = false;
                Color doorColor = lockDoor.gameObject.GetComponent<SpriteRenderer>().color;
                lockDoor.gameObject.GetComponent<SpriteRenderer>().color = new Color(doorColor.r, doorColor.g, doorColor.b, 1f);
                foreach (Transform child in lockDoor.transform)
                {
                    child.gameObject.GetComponent<Key>().obtained = false;
                    child.gameObject.SetActive(true);
                }
            }
        }
        cam.MoveToNewRoom(RoomCams[roomIndex]);

    }
    public void Save()
    {
        SaveSystem.SaveStuff(this);
    }
    public void NewGame()
    {

    }
    public void Load()
    {

        SaveIndices indices = SaveSystem.LoadSave();
        roomIndex = indices.roomIndex;
        respawnIndex = indices.respawnIndex;
        if (indices.hasHakkero || SceneManager.GetActiveScene().buildIndex >= 2)
        {
            PlayerController.hasHakkero = true;
            //hakkeroPickup.GetComponent<ActivateHakkero>().LoadWithHakkero();
            hakkero.SetActive(true);
            //gameObject.GetComponent<DialogTrigger>().TriggerDialog();
            MusicManager.instance.caveMusic.Play();
            //PlayerController.hasHakkero = true;

            hakkeroPickup.SetActive(false);
        }
        else
        {
            PlayerController.hasHakkero = false;
            //hakkeroPickup.GetComponent<ActivateHakkero>().LoadWithHakkero();
            hakkero.SetActive(false);
        }


    }
    public void LoadWithHakkero()
    {
        SaveIndices indices = SaveSystem.LoadSave();
        roomIndex = indices.roomIndex;
        respawnIndex = indices.respawnIndex;


        PlayerController.hasHakkero = true;
        //hakkeroPickup.GetComponent<ActivateHakkero>().LoadWithHakkero();
        hakkero.SetActive(true);
        //gameObject.GetComponent<DialogTrigger>().TriggerDialog();
        MusicManager.instance.caveMusic.Play();
        PlayerController.hasHakkero = true;

        hakkeroPickup.SetActive(false);

    }
}
