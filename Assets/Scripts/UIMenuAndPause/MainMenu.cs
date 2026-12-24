using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject OptionsMenuCanvas, QuitMenuCanvas;
    AudioManager am;
    [SerializeField] PlayerInventory playerInvent;
    public static bool newGame;
    void Awake()
    {
        newGame = false;
        Time.timeScale = 1;
        am = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
        playerInvent = GetComponent<PlayerInventory>();
        am.PlayMusic();
    }

    public void Start()
    {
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
        newGame = true;
        Hub.needToShowCutscene = true;
        playerInvent.NewGame();
        SceneManager.LoadScene(sceneName);
    }

    public void PlayButtonSFX()
    {
        am.PlaySFX(am.button);
    }
}
