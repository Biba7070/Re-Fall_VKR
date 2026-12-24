using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hub : MonoBehaviour
{
    public GameObject cupsPathToLvl2And3, Lvl2, Lvl3, cutscene;
    public static bool needToShowCutscene;
    void Start()
    {
        Time.timeScale = 1;
        if (needToShowCutscene == true)
        {
            cutscene.SetActive(true);
        }
        cupsPathToLvl2And3.SetActive(false);
        Lvl2.SetActive(false);
        Lvl3.SetActive(false);
    }

    void Update()
    {
        if (MainMenu.newGame == true)
        {
            cutscene.SetActive(true);
            cupsPathToLvl2And3.SetActive(false);
        }

        if (TeleportToHubInTheCertainPlace.Lvl1Completed == true)
        {
            cupsPathToLvl2And3.SetActive(true);
            Lvl2.SetActive(true);
            Lvl3.SetActive(true);
            cutscene.SetActive(false);
            needToShowCutscene = false;
        }

        if (TeleportToHubInTheCertainPlace.exitFromArkanoid == true || TeleportToHubInTheCertainPlace.Lvl2Completed == true || TeleportToHubInTheCertainPlace.Lvl3Completed == true)
        {
            cutscene.SetActive(false);
        }
    }

}
