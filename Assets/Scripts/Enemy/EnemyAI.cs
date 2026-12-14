using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class EnemyAI : MonoBehaviour
{
    PlayerInventory PI;
    public string reloadSceneName;
    // Start is called before the first frame update
    void Start()
    {
        PI = GetComponent<PlayerInventory>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter(Collider collider)
    {
        if (collider.CompareTag("Player"))
        {
            PlayerInventory.howManyLives--;
            SceneManager.LoadScene(reloadSceneName);
        }
    }
}
