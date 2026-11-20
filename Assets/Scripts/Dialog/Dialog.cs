using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Dialog
{
    //names length must equal sentences length, matching each name to each sentence
    public string[] names;
    [TextArea(3, 10)]
    public string[] sentences;
    
    
}
