using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActivateHakkero : MonoBehaviour
{
    [SerializeField] private GameObject hakkero;
    // Start is called before the first frame update
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            hakkero.SetActive(true);
            gameObject.GetComponent<DialogTrigger>().TriggerDialog();
            MusicManager.instance.caveMusic.Play();
            PlayerController.hasHakkero = true;

            gameObject.SetActive(false);
        }
    }
    public void LoadWithHakkero()
    {
        hakkero.SetActive(true);
        //gameObject.GetComponent<DialogTrigger>().TriggerDialog();
        MusicManager.instance.caveMusic.Play();
        PlayerController.hasHakkero = true;


        gameObject.SetActive(false);
    }
}
