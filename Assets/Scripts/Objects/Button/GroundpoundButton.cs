using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundpoundButton : MonoBehaviour
{
    public GameObject platformToShow;

    // Start is called before the first frame update
    void Start()
    {
        platformToShow.SetActive(false);
    }

    void OnTriggerEnter(Collider collider)
    {
        if (collider.CompareTag("Player") && ActivateGrounpoundCollider.isGPColliderActive == true)
        {
            platformToShow.SetActive(true);
        }
    }
}
