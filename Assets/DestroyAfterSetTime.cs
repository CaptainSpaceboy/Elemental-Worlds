using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyAfterSetTime : MonoBehaviour
{
    [SerializeField] private float destoryDelay;
    private void Awake()
    {
        Invoke("DestroyThis", destoryDelay);
    }
    private void DestroyThis()
    {
        Destroy(this.gameObject);
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.layer == 6 || true) //if it hits the ground tilemap
        {
            Debug.Log("Hit ground");
            Destroy(this.gameObject);
        }
    }
}
