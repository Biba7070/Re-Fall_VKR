using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShowLevelName : MonoBehaviour
{
    public GameObject LvlText;

    void Start()
    {
        LvlText.SetActive(false);
    }

    void OnTriggerEnter(Collider collider)
    {
        if (PauseMenu.pauseOpenHideOtherStuff == false)
        {
            if (collider.gameObject.tag == "Player" && PauseMenu.pauseOpenHideOtherStuff == false)
            {
                LvlText.SetActive(true);
            }
        }
    }

    void OnTriggerExit(Collider collider)
    {
        LvlText.SetActive(false);
    }
}
