using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using TMPro;

public class OptionsMenu : MonoBehaviour
{
    public GameObject[] Tabs; //Кнопки для переключения раздела настроек

    //______________Для сохранения показателей слайдеров музыки и звуков_______________//
    [SerializeField] private AudioMixer musicAndSFXMixer;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider SFXSlider;
    //_____________________________//

    //________________Для изменения размеров экрана__________________\\
    public TMP_Dropdown resolutionDropdown;
    Resolution[] allResolutions;
    int selectedResolution;
    List<Resolution> selectedResolutionList = new List<Resolution>();
    public Toggle fullScreenToggle;
    bool fullScreen;
    //_____________________________//

    void Start()
    {
        fullScreen = true;
        if (PlayerPrefs.HasKey("MusicVolume") || PlayerPrefs.HasKey("SFXVolume"))
        {
            LoadVolume();
        }
        else
        {
            SetMusicVolume();
            SetSFXVolume();
        }


        allResolutions = Screen.resolutions;
        List<string> resolutionsStringList = new List<string>();
        string newResolution;
        foreach (Resolution resolution in allResolutions)
        {
            newResolution = resolution.width.ToString() + " x " + resolution.height.ToString();
            if (!resolutionsStringList.Contains(newResolution))
            {
                resolutionsStringList.Add(newResolution);
                selectedResolutionList.Add(resolution);
            }
        }
        resolutionDropdown.AddOptions(resolutionsStringList);
    }


    //_____________Функция смены раздела настроек____________________\\
    public void SwitchTabs(int TabID) 
    {
        foreach (GameObject go in Tabs)
        {
            go.SetActive(false); 
        }

        Tabs[TabID].SetActive(true); 
    }

    //______________________________\\

    public void ChangeScreenResolution()
    {
        selectedResolution = resolutionDropdown.value;
        Screen.SetResolution(selectedResolutionList[selectedResolution].width, selectedResolutionList[selectedResolution].height, fullScreen);
    }

    public void SetFullScreen() //Игра на полный экран (и в окне)
    {
        fullScreen = fullScreenToggle.isOn;
        Screen.SetResolution(selectedResolutionList[selectedResolution].width, selectedResolutionList[selectedResolution].height, fullScreen);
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
