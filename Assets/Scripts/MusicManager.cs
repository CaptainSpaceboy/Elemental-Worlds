using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager instance;
    public AudioSource caveMusic;
    public AudioSource levelComplete;
    void Awake()
    {
        instance = this;
        Debug.Log(Application.persistentDataPath);
    }

}
