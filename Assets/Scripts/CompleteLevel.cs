using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class CompleteLevel : MonoBehaviour
{
    [SerializeField] private AudioSource completeMusic;
    public static bool levelComplete;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            LevelComplete();
        }
    }
    private void LevelComplete()
    {
        print("LevelComplete!");
        levelComplete = true;
        MusicManager.instance.caveMusic.Stop();
        MusicManager.instance.levelComplete.Play();
        SaveSystem.SaveStuff(2); //save with scene
        Invoke("LoadNextScene", 2.8f);
    }
    private void LoadNextScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        levelComplete = false;
    }
}
