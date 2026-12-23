using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialScreen : MonoBehaviour
{
    public GameObject tutorialScreen;
    public bool isShown;
    // Start is called before the first frame update
    void Start()
    {

    }

    void Update()
    {

    }
    public void CloseTutorialScreen()
    {
        Time.timeScale = 1;
        tutorialScreen.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void OnTriggerEnter(Collider collider)
    {
        if (isShown == false)
        {
            isShown = true;
            tutorialScreen.SetActive(true);
            Time.timeScale = 0;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
