using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TutorialScreen : MonoBehaviour
{
    public GameObject tutorialScreen;
    public bool Lvl1, Lvl2, Lvl3;
    // Start is called before the first frame update
    void Start()
    {
        tutorialScreen.SetActive(false);
    }

    void Update()
    {
        if (Lvl1 == true)
        {
            tutorialScreen.SetActive(true);
            Time.timeScale = 0;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
    public void CloseTutorialScreen()
    {
        Time.timeScale = 1;
        tutorialScreen.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
