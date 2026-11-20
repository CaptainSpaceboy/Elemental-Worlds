using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
[System.Serializable]
public class SaveIndices
{
    public int roomIndex;
    public int respawnIndex;
    public int sceneIndex;
    public bool hasHakkero;
    public SaveIndices(LevelManager levelManager) //saving when in game
    {
        roomIndex = levelManager.roomIndex;
        respawnIndex = levelManager.respawnIndex;
        hasHakkero = PlayerController.hasHakkero;
        sceneIndex = SceneManager.GetActiveScene().buildIndex;
    }
    public SaveIndices(bool newGameornewScene) // true if new game, false if new Scene (going to Metal)
    {
        roomIndex = 0;
        respawnIndex = 0;
        sceneIndex = 1;
        hasHakkero = false;
        
    }
    public SaveIndices()
    {
        roomIndex = 0;
        respawnIndex = 0;
        hasHakkero = true;
    }
}
