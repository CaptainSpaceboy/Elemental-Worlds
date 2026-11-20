using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogTrigger : MonoBehaviour
{
    public Dialog dialog;
    /*private void OnTriggerEnter2D(Collider2D collision)
    {
        TriggerDialog();
    }*/
    public void TriggerDialog()
    {
        DialogManager.instance.inDialog = true;
        DialogManager.instance.StartDialog(dialog);
        //StartCoroutine("DialogCoroutine");
    }
    IEnumerator DialogCoroutine()
    {
        yield return new WaitForSeconds(1);
        DialogManager.instance.StartDialog(dialog);
    }
}
