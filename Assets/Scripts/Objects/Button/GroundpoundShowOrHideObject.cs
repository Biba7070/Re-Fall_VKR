using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundpoundShowOrHideObject : MonoBehaviour
{
    public GameObject objectToShowOrHide;
    public bool show, hide;

    void Start()
    {
        if (show == true)
        {
            objectToShowOrHide.SetActive(false);
        }
        if (hide == true)
        {
            objectToShowOrHide.SetActive(true);
        }
    }


    void OnTriggerEnter(Collider collider)
    {
        if (collider.CompareTag("Player") && show == true && hide == false && ActivateGrounpoundCollider.isGPColliderActive == true)
        {
            objectToShowOrHide.SetActive(true);
        }

        if (collider.CompareTag("Player") && show == false && hide == true && ActivateGrounpoundCollider.isGPColliderActive == true)
        {
            objectToShowOrHide.SetActive(false);
        }
    }
}
