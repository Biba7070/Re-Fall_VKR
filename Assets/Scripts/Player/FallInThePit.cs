using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FallInThePit : MonoBehaviour
{
    public static bool isFallInPit;

    void Start()
    {
        isFallInPit = false;
    }

    void OnTriggerEnter(Collider collider)
    {
        if (collider.CompareTag("Pit"))
        {
            isFallInPit = true;
        }
    }
}
