using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hub : MonoBehaviour
{
    public GameObject cupsPathToLvl2And3, Lvl2, Lvl3;

    void Start()
    {
        cupsPathToLvl2And3.SetActive(false);
        Lvl2.SetActive(false);
        Lvl3.SetActive(false);
    }

    void Update()
    {
        if (TeleportToHubInTheCertainPlace.Lvl1Completed == true)
        {
            cupsPathToLvl2And3.SetActive(true);
            Lvl2.SetActive(true);
            Lvl3.SetActive(true);
        }
    }

}
