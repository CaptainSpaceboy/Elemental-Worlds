using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject orb;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Respawn()
    {

    }
    /*public IEnumerator Respawn()
    {
        Vector3 tempOrbPos = orb.transform.position ;
        Destroy(orb);
        yield return new WaitForSeconds(3);
        Instantiate(orb, tempOrbPos, orb.transform.rotation);
    }*/

}
