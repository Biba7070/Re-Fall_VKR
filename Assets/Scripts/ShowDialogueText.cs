using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShowDialogueText : MonoBehaviour
{

    public GameObject dialogueButton, dialogueText;
    bool inTrigger;
    // Start is called before the first frame update
    void Start()
    {
        dialogueButton.SetActive(false);
        dialogueText.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.T) && inTrigger == true)
        {
            dialogueText.SetActive(true);
            dialogueButton.SetActive(false);
        }
    }

    void OnTriggerEnter(Collider collider)
    {
        if (collider.gameObject.tag == "Player")
        {
            dialogueButton.SetActive(true);
            inTrigger = true;
        }
    }

    void OnTriggerExit(Collider collider)
    {
        dialogueButton.SetActive(false);
        inTrigger = false;
        dialogueText.SetActive(false);
    }
}
