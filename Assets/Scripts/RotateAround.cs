using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class RotateAround : MonoBehaviour
{
    public GameObject player;
    public PlayerController pc;
    [SerializeField] private ParticleSystem sparkParticles;
    [SerializeField] private AudioSource sparkSound;
    public static RotateAround instance;
    void Awake()
    {
        instance = this;
        
    }

    // Update is called once per frame
    void Update()
    {

        // angle = Vector2.SignedAngle(Vector2.right, pc.mouseDir);
        //transform.RotateAround(player.transform.position, Vector3.up, angle);
        pc = player.GetComponent<PlayerController>();

        //float angle = Vector2.SignedAngle(Vector2.right, pc.mouseDir);

        Vector3 relativePos = player.transform.position - transform.position;
        //Debug.DrawRay(transform.position, relativePos, Color.yellow);
        transform.position = player.transform.position + pc.mouseDir * -1.5f;
        //transform.Translate(pc.mouseDir * -1.5f);
        transform.LookAt(player.transform);

        /*Quaternion rotation = Quaternion.LookRotation(relativePos);

        transform.localRotation = rotation;*/
        //transform.rotation = Quaternion.Euler(transform.eulerAngles.x, 0, transform.eulerAngles.z);



        //transform.LookAt(player.transform);
        
    }


    public void SparkLight()
    {
        sparkParticles.Play();
        sparkSound.Play();
    }

}
