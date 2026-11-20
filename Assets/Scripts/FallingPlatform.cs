using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FallingPlatform : MonoBehaviour
{
    public Rigidbody2D body;
    private bool alreadyTouched;
    public bool respawnWithTime;
    private void Awake()
    {
        alreadyTouched = false;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && !alreadyTouched && respawnWithTime)
        {
            PlatformManager.instance.StartCoroutine("SpawnPlatform", new Vector2(gameObject.transform.position.x, gameObject.transform.position.y));
            Invoke("FallDown", 1f);
            Destroy(gameObject, 5f);
            alreadyTouched = !alreadyTouched;
        }
    }
    void FallDown()
    {

        body.isKinematic = false;

    }
}
