using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CutsceneDialogues : MonoBehaviour
{
    public GameObject dialogueBox;

    public void Start()
    {
        dialogueBox.SetActive(false);
    }

    public void ShowDialogueBox()
    {
        dialogueBox.SetActive(true);
    }

    public void HideDialogueBox()
    {
        dialogueBox.SetActive(false);
    }
}
