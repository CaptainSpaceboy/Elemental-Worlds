using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OrbReset : MonoBehaviour
{
    public static GameObject player;
    //public GameObject spawner;
    public PlayerController pc;
    //public SpawnManager sm;
    
    void OnTriggerEnter2D(Collider2D collision)
    {
        //pc = player.GetComponent<PlayerController>();
        pc = PlayerController.instance;
        pc.canSpark = true;
        /*sm = spawner.GetComponent<SpawnManager>();
        sm.orb = gameObject;
        sm.Respawn();*/
        gameObject.SetActive(false);
        Invoke("SetActive", 3f);


    }
    
    //i dont think this is used but keeping it anyway
    public IEnumerator Respawn(float respawnTime)
    {
        gameObject.SetActive(false);
        yield return new WaitForSeconds(respawnTime);
        gameObject.SetActive(true);
    }
    void SetActive()
    {
        gameObject.SetActive(true);
    }
}
