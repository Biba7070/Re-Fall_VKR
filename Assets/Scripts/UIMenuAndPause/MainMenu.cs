using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; //Для смены сцен

public class MainMenu : MonoBehaviour
{
    public GameObject OptionsMenuCanvas, QuitMenuCanvas;
    AudioManager am;
    [SerializeField] PlayerInventory playerInvent;
    void Awake()
    {
        am = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
        playerInvent = GetComponent<PlayerInventory>();
    }

    public void Start()
    {
        am.PlayMusic();
        Time.timeScale = 1;
        ShowMainMenuCanvas(); //Все окна меню, кроме главного, деактивируются 
    }

    public void ShowMainMenuCanvas() //Скрывает все окна, кроме главного
    {
        OptionsMenuCanvas.SetActive(false);
        QuitMenuCanvas.SetActive(false);
    }

    public void ShowOptionsMenuCanvas() //Показывает меню "Настройки"
    {
        OptionsMenuCanvas.SetActive(true);
    }

    public void ShowQuitMenuCanvas() //Показывает окно выхода из игры
    {
        QuitMenuCanvas.SetActive(true);
    }

    public void CloseGame() //Функция, с помощью которой игра закрывается
    {
        Application.Quit();
    }

    public void ChangeScene(string sceneName)
    {
        playerInvent.NewGame();
        SceneManager.LoadScene(sceneName);
    }

    public void PlayButtonSFX()
    {
        am.PlaySFX(am.button);
    }
}
