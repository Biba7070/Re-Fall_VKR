using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] AudioSource musicSource, SFXSource;
    public AudioClip background, button, jumpPlatform, arkanoidBrickBreaking, arkanoidSpring, buttonPressedInLevel, CapCollected;
    [Header("Sound on different surfaces")]
    public AudioClip onGrass, onWood, onRocks;

    void Start()
    {
        musicSource.clip = background;
        musicSource.Play();
    }

    public void PauseMusic()
    {
        musicSource.Pause();
    }
    public void PlayMusic()
    {
        musicSource.Play();
    }

    public void PlaySFX(AudioClip clip)
    {
        SFXSource.PlayOneShot(clip);
    }
}
