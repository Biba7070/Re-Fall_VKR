using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveWithPlatform : MonoBehaviour
{
    [SerializeField] private Transform playerGroup;
    [SerializeField] private Transform Platform;

    void OnTriggerEnter(Collider collider)
    {
        if (collider.CompareTag("Player"))
        {
            collider.gameObject.transform.SetParent(Platform);
        }
    }

    void OnTriggerExit(Collider collider)
    {
        collider.gameObject.transform.SetParent(playerGroup);
    }
}
