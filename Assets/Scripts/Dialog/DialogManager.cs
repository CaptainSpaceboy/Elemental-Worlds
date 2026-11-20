using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class DialogManager : MonoBehaviour
{
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI dialogText;
    public Animator dialogAnimator;
    public Animator nameAnimator;
    public static DialogManager instance;
    private Queue<string> sentences;
    private Queue<string> names;
    public bool inDialog;
    // Start is called before the first frame update
    void Start()
    {
        instance = this;
        sentences = new Queue<string>();
        names = new Queue<string>();
        inDialog = false;
    }
    private void Update()
    {
        if (inDialog)
        {
            if(Input.GetButtonDown("Jump") || Input.GetButtonDown("Fire1"))
            {
                DisplayNextSentence();
            }
        }
    }
    public void StartDialog(Dialog dialog)
    {
        dialogAnimator.SetBool("inDialog", true);
        nameAnimator.SetBool("showName", true);
        Debug.Log("Starting dialog with" + dialog.names[0]);
        PlayerController.instance.canMove = false;
        sentences.Clear();
        foreach (string sentence in dialog.sentences)
        {
            sentences.Enqueue(sentence);
        }
        foreach (string name in dialog.names)
        {
            names.Enqueue(name);
        }
        DisplayNextSentence();
    }
    public void DisplayNextSentence()
    {
        
        if(sentences.Count == 0)
        {
            EndDialog();
            return;
        }
        string sentence = sentences.Dequeue();
        nameText.text = names.Dequeue();
        StopAllCoroutines();
        StartCoroutine(TypeSentence(sentence));
        Debug.Log(sentence);

    }
    void EndDialog()
    {
        Debug.Log("Ending Dialog");
        inDialog = false;
        nameAnimator.SetBool("showName", false);
        dialogAnimator.SetBool("inDialog", false);
        PlayerController.instance.canMove = true;
    }
    IEnumerator TypeSentence(string sentence)
    {
        dialogText.text = "";
        foreach(char letter in sentence.ToCharArray())
        {
            dialogText.text += letter;
            yield return null;
        }
    }
}
