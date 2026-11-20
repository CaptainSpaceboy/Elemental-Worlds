using UnityEngine;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

public static class SaveSystem
{
    public static void SaveStuff(LevelManager levelManager)
    {
        BinaryFormatter formatter = new BinaryFormatter();
        string path = Application.persistentDataPath + "/indices.marisa";
        using (FileStream stream = new FileStream(path, FileMode.Create))
        {

            SaveIndices indices = new SaveIndices(levelManager);

            formatter.Serialize(stream, indices);
        }
    }
    public static void SaveStuff() //call without levelManager = create new game
    {
        BinaryFormatter formatter = new BinaryFormatter();
        string path = Application.persistentDataPath + "/indices.marisa";
        using (FileStream stream = new FileStream(path, FileMode.Create))
        {

            SaveIndices indices = new SaveIndices(true);
            formatter.Serialize(stream, indices);
        }
    }
    public static void SaveStuff(int sceneIndex) // call with int = save with next scene
    {
        BinaryFormatter formatter = new BinaryFormatter();
        string path = Application.persistentDataPath + "/indices.marisa";
        using (FileStream stream = new FileStream(path, FileMode.Create))
        {

            SaveIndices indices = new SaveIndices();
            formatter.Serialize(stream, indices);
        }
    }
    public static SaveIndices LoadSave()
    { 
        string path = Application.persistentDataPath + "/indices.marisa";
        if (!File.Exists(path))
        {
            Debug.Log("No save found!");
            return null;
        }
        using(FileStream stream = new FileStream(path, FileMode.Open))
        {
            BinaryFormatter formatter = new BinaryFormatter();
            SaveIndices indices = formatter.Deserialize(stream) as SaveIndices;
            Debug.Log(indices.sceneIndex);
            return indices;
            
        }

    }
}
