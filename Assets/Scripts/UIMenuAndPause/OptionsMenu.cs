using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using TMPro;

public class OptionsMenu : MonoBehaviour
{
    public GameObject[] Tabs; //Кнопки для переключения раздела настроек


    [SerializeField] private AudioMixer musicAndSFXMixer;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider SFXSlider;
    // Start is called before the first frame update
    void Start()
    {
        
        if (PlayerPrefs.HasKey("MusicVolume") || PlayerPrefs.HasKey("SFXVolume"))
        {
            LoadVolume();
        }
        else
        {
            SetMusicVolume();
            SetSFXVolume();
        }
    }


    //_________________________________\\
    public void SwitchTabs(int TabID) //Функция смены раздела настроек
    {
        foreach (GameObject go in Tabs) //Для каждого неактивного раздела и кнопки раздела: если раздел неактивный, то кнопка раздела меняет текстуру на неактивную, а окно настроек скрывается
        {
            go.SetActive(false); //Окно настроек раздела скрывается
        }

        Tabs[TabID].SetActive(true); //Раздел становится активным
    }

    //______________________________\\

    public void SetFullScreen(bool isFullScreen)
    {
        if (isFullScreen == true)
        {
            Screen.fullScreen = Screen.fullScreen;
        }
        else
        {
            Screen.fullScreen = !Screen.fullScreen;
        }
    }
    //_____________________________\\

    public void SetMusicVolume()
    {
        float volume = musicSlider.value;
        musicAndSFXMixer.SetFloat("Music", Mathf.Log10(volume) * 20);
        PlayerPrefs.SetFloat("MusicVolume", volume);
    }

    public void SetSFXVolume()
    {
        float volume = SFXSlider.value;
        musicAndSFXMixer.SetFloat("SFX", Mathf.Log10(volume) * 20);
        PlayerPrefs.SetFloat("SFXVolume", volume);
    }

    private void LoadVolume()
    {
        musicSlider.value = PlayerPrefs.GetFloat("MusicVolume");
        SFXSlider.value = PlayerPrefs.GetFloat("SFXVolume");
    }


}
