using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cutscene : MonoBehaviour
{
    public WalkForPlayer wfp;
    public GameObject uiBorders, cutsceneCam, capsToLvl2and3, cutscene, skipCutscene, skipButton;
    public static bool cutsceneIsPlaying;
    // Start is called before the first frame update
    void Start()
    {
        skipButton.SetActive(false);
        uiBorders.SetActive(false);
        cutsceneCam.SetActive(false);
        capsToLvl2and3.SetActive(false);
        Cursor.lockState = CursorLockMode.None;
    }



    public void StartCutscene()
    {
        skipButton.SetActive(true);
        skipCutscene.SetActive(false);
        wfp.enabled = false;
        uiBorders.SetActive(true);
        cutsceneCam.SetActive(true);
        cutsceneIsPlaying = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void EndCutscene()
    {
        skipButton.SetActive(false);
        wfp.enabled = true;
        uiBorders.SetActive(false);
        cutsceneCam.SetActive(false);
        cutsceneIsPlaying = false;
        cutscene.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        skipCutscene.SetActive(false);
    }

    public void ShowSkipCutscene()
    {
        cutscene.SetActive(false);
        skipCutscene.SetActive(true);
    }
}
