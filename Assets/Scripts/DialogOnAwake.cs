using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogOnAwake : MonoBehaviour
{
    
    void Awake()
    {
        gameObject.GetComponent<DialogTrigger>().TriggerDialog();
    }

    
}
