using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatformManager : MonoBehaviour
{
    public static PlatformManager instance;
    [SerializeField] GameObject platformPrefab;
    void Awake()
    {
        instance = this;
        Instantiate(platformPrefab, new Vector2(146, 9), platformPrefab.transform.rotation);
        //Instantiate(platformPrefab, new Vector2(228, 22), platformPrefab.transform.rotation);
    }

    public IEnumerator SpawnPlatform(Vector2 spawnPos)
    {
        yield return new WaitForSeconds(4f);
        GameObject platform = Instantiate(platformPrefab, spawnPos, platformPrefab.transform.rotation);
        platform.GetComponent<FallingPlatform>().respawnWithTime = true;
        //maybe improve this by changing what prefab based on width
    }
    public void SpawnPlatformOnDeath(Vector2 spawnPos)
    {
        Instantiate(platformPrefab, spawnPos, platformPrefab.transform.rotation); ;
    }
    
}
