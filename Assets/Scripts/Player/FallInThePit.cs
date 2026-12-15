using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FallInThePit : MonoBehaviour
{
    public string reloadSceneName;

    void OnTriggerEnter(Collider collider)
    {
        if (collider.CompareTag("Pit"))
        {
            PlayerInventory.howManyLives--;
            SceneManager.LoadScene(reloadSceneName);
        }
    }
}
