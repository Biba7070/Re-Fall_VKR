using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class PlayerInventory : MonoBehaviour
{

    public int capNumber { get; private set; } //Только этот скрипт может устанавливать и менять значение
    public int livesNumber { get; private set; }

    public static bool showTopUI;
    public static bool gameOver;

    public string reloadSceneName;

    public UnityEvent<PlayerInventory> OnCapCollected;
    public UnityEvent<PlayerInventory> OnLiveCollected;

    public GameObject gameOverScreen;
    AudioManager am;

    public void Start()
    {
        am = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
        gameOverScreen.SetActive(false);
        if (PlayerPrefs.HasKey("Lives"))
        {
            livesNumber = PlayerPrefs.GetInt("Lives");
        }
        else
        {
            livesNumber = 3;
        }
        if (PlayerPrefs.HasKey("Caps"))
        {
            capNumber = PlayerPrefs.GetInt("Caps");
        }
        else
        {
            capNumber = 0;
        }
    }
    void Update()
    {
       if (FallInThePit.isFallInPit == true || EnemyAI.hitPlayer == true)
        {
            LoseLive();
            if (gameOver == true)
            {

            }
            else
            {
                ReloadScene();
            }
        }

       if (livesNumber < 0)
        {
            gameOver = true;
            am.PauseMusic();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            gameOverScreen.SetActive(true);
            Hub.needToShowCutscene = true;
        }
    }

    public void capCollected()
    {
        capNumber++;
        OnCapCollected.Invoke(this);
        showTopUI = true;
        PlayerPrefs.SetInt("Caps", capNumber);
        PlayerPrefs.Save();
        am.PlaySFX(am.CapCollected);
    }

    public void liveCollected()
    {
        livesNumber++;
        OnLiveCollected.Invoke(this);
        showTopUI = true;
        PlayerPrefs.SetInt("Lives", livesNumber);
        PlayerPrefs.Save();
    }

    public void NewGame()
    {
        capNumber = 0;
        livesNumber = 3;
        PlayerPrefs.DeleteKey("Caps");
        PlayerPrefs.DeleteKey("Lives");
        PlayerPrefs.Save();
    }

    public void LoseLive()
    {
        livesNumber--;
        PlayerPrefs.SetInt("Lives", livesNumber);
        PlayerPrefs.Save();
    }

    public void ReloadScene()
    {
        SceneManager.LoadScene(reloadSceneName);
    }
}
