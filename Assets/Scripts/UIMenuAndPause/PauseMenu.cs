using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject pauseMenu, optionsMenu, quitToMainMenu, quitGameMenu, levels;
    AudioManager am;
    [SerializeField] private Image UIscreenshot;
    public static bool pauseOpenHideOtherStuff;

    void Start()
    {
        pauseOpenHideOtherStuff = false;
        pauseMenu.SetActive(false);
        optionsMenu.SetActive(false);
        quitToMainMenu.SetActive(false);
        quitGameMenu.SetActive(false);
        am = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !pauseMenu.activeInHierarchy && Cutscene.cutsceneIsPlaying == false)
        {
            am.PauseMusic();
            StartCoroutine(TakeScreenshot());
            StartCoroutine(ShowPauseUI());
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Time.timeScale = 0;
        }
        else if (Input.GetKeyDown(KeyCode.Escape) && pauseMenu.activeInHierarchy)
        {
            BackToGame();
            am.PlayMusic();
        }
    }

    public void BackToGame()
    {
        am.PlayMusic();
        pauseMenu.SetActive(false);
        quitGameMenu.SetActive(false);
        quitToMainMenu.SetActive(false);
        optionsMenu.SetActive(false);
        Time.timeScale = 1;
        Cursor.lockState = CursorLockMode.Locked;
        pauseOpenHideOtherStuff = false;
        Cursor.visible = false;
    }

    public void CloseAllShowPauseMenu()
    {
        quitGameMenu.SetActive(false);
        quitToMainMenu.SetActive(false);
        optionsMenu.SetActive(false);
        levels.SetActive(false);
    }

    public void OpenOptionsMenu()
    {
        optionsMenu.SetActive(true);
    }

    public void OpenQuitToMainMenu()
    {
        quitToMainMenu.SetActive(true);
    }

    public void OpenQuitMenu()
    {
        quitGameMenu.SetActive(true);
    }

    public void QuitToMainMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(0);
    }

    public void CloseGame() 
    {
        Application.Quit();
    }

    public void PlayButtonSFX()
    {
        am.PlaySFX(am.button);
    }

    private IEnumerator TakeScreenshot()
    {
        yield return new WaitForEndOfFrame();
        Texture2D screenshot = ScreenCapture.CaptureScreenshotAsTexture();
        Texture2D newScreenshot = new Texture2D(screenshot.width, screenshot.height, TextureFormat.RGB24, false);
        newScreenshot.SetPixels(screenshot.GetPixels());
        newScreenshot.Apply();
        Destroy(screenshot);

        Sprite screenshotSprite = Sprite.Create(newScreenshot, new Rect(0, 0, newScreenshot.width, newScreenshot.height), new Vector2(0.5f, 0.5f));
        UIscreenshot.enabled = true;
        UIscreenshot.sprite = screenshotSprite;
    }

    private IEnumerator ShowPauseUI()
    {
        yield return new WaitForEndOfFrame();
        pauseOpenHideOtherStuff = true;
        pauseMenu.SetActive(true);
    }
}
