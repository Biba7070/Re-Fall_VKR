using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundForWalkingOnDifferentSurfaces : MonoBehaviour
{
    AudioManager am;
    bool onGrassSurface, onWoodenSurface, onRockySurface;

    void Start()
    {
        am = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
    }

    public void WalkingOnSurface()
    {
        if (onGrassSurface == true)
        {
            am.PlaySFX(am.onGrass);
        }
        else if (onWoodenSurface == true)
        {
            am.PlaySFX(am.onWood);
        }
        else if (onRockySurface == true)
        {
            am.PlaySFX(am.onRocks);
        }
    }

    void OnTriggerEnter(Collider collider)
    {
        if (collider.CompareTag("Grass"))
        {
            onGrassSurface = true;
            onWoodenSurface = false;
            onRockySurface = false;
        }
        else if (collider.CompareTag("Wood"))
        {
            onGrassSurface = false;
            onWoodenSurface = true;
            onRockySurface = false;
        }
        else if (collider.CompareTag("Rocks"))
        {
            onGrassSurface = false;
            onWoodenSurface = false;
            onRockySurface = true;
        }
        else
        {
            onGrassSurface = false;
            onWoodenSurface = false;
            onRockySurface = false;
        }
    }
}
