using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TeleportToHubInTheCertainPlace : MonoBehaviour
{
    public Vector3 hubPlace;
    public string sceneName;
    public bool Lvl1, Lvl2, Lvl3, akranoid;
    public static bool Lvl1Completed, Lvl2Completed, Lvl3Completed, exitFromArkanoid;

    public void Teleport()
    {
        Time.timeScale = 1;
        ArkanoidPause.paused = false;
        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.LoadScene(sceneName);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == sceneName)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                player.transform.position = hubPlace;
            }
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    public void FromArkanoidToHub()
    {
        Teleport();
        exitFromArkanoid = true;
    }

    void OnTriggerEnter(Collider collider)
    {
        if (collider.gameObject.tag == "Player" && Lvl1 == true)
        {
            Teleport();
            Lvl1Completed = true;
        }

        if (collider.gameObject.tag == "Player" && Lvl2 == true)
        {
            Teleport();
            Lvl2Completed = true;
        }

        if (collider.gameObject.tag == "Player" && Lvl3 == true)
        {
            Teleport();
            Lvl3Completed = true;
        }
    }


}
