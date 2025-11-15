using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public GameObject mainMenuPanel;
    public GameObject gameOverPanel;
    public GameObject modeSelectPanel;
    public Slider volumeSlider;
    public Button playButton;
    public Button playerVsPlayerButton;
    public Button playerVsMachineButton;
    public Button soloButton;
    public Button settingsButton;
    public Button quitButton;
    public Button retryButton;
    public Button backToMenuButton;
    public Image overflowImagePlay;
    public Image overflowImageSetting;

    private GameManager gameManager;
    private bool isSliderVisible = false;

    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
        if (gameManager != null)
        {
            gameManager.PauseGame();
        }

        if (volumeSlider != null)
        {
            volumeSlider.gameObject.SetActive(false);
            isSliderVisible = false;
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        if (modeSelectPanel != null)
        {
            modeSelectPanel.SetActive(true);
        }

        if (playButton != null)
        {
            playButton.onClick.AddListener(ShowModeSelect);
        }

        if (playerVsPlayerButton != null)
        {
            playerVsPlayerButton.onClick.AddListener(SelectPlayerVsPlayer);
        }

        if (playerVsMachineButton != null)
        {
            playerVsMachineButton.onClick.AddListener(SelectPlayerVsMachine);
        }

        if (soloButton != null)
        {
            soloButton.onClick.AddListener(SelectSolo);
        }
        overflowImagePlay.gameObject.SetActive(true);
        overflowImageSetting.gameObject.SetActive(false);

        if (settingsButton != null)
        {
            settingsButton.onClick.AddListener(ToggleVolumeSlider);
        }

        if (quitButton != null)
        {
            quitButton.onClick.AddListener(QuitGame);
        }

        if (retryButton != null)
        {
            retryButton.onClick.AddListener(RetryGame);
        }

        if (backToMenuButton != null)
        {
            backToMenuButton.onClick.AddListener(BackToMenu);
        }

        if (volumeSlider != null)
        {
            volumeSlider.value = AudioListener.volume;
            volumeSlider.onValueChanged.AddListener(SetVolume);
        }

        if (mainMenuPanel != null)
        {
            mainMenuPanel.SetActive(true);
        }
    }

    void ShowModeSelect()
    {
        if (volumeSlider != null && isSliderVisible)
        {
            volumeSlider.gameObject.SetActive(false);
            isSliderVisible = false;
        }

        if (modeSelectPanel != null)
        {
            modeSelectPanel.SetActive(true);
        }
        overflowImagePlay.gameObject.SetActive(true);
        overflowImageSetting.gameObject.SetActive(false);
    }

    void SelectPlayerVsPlayer()
    {
        StartActualGame();
        modeSelectPanel.gameObject.SetActive(false);
    }

    void SelectPlayerVsMachine()
    {
        StartActualGame();
        modeSelectPanel.gameObject.SetActive(false);
    }

    void SelectSolo()
    {
        StartActualGame();
        modeSelectPanel.gameObject.SetActive(false);
    }

    void StartActualGame()
    {
        if (modeSelectPanel != null)
        {
            modeSelectPanel.SetActive(false);
        }

        if (mainMenuPanel != null)
        {
            mainMenuPanel.SetActive(false);
        }

        if (gameManager != null)
        {
            gameManager.StartGame();
        }
        overflowImagePlay.gameObject.SetActive(false);
        overflowImageSetting.gameObject.SetActive(false);
    }

    void RetryGame()
    {
        if (gameManager != null)
        {
            gameManager.RestartGame();
        }
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }

    void BackToMenu()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        if (modeSelectPanel != null)
        {
            modeSelectPanel.SetActive(true);
        }
        playButton.gameObject.SetActive(true);
        settingsButton.gameObject.SetActive(true);
        quitButton.gameObject.SetActive(true);
        overflowImagePlay.gameObject.SetActive(true);

        if (volumeSlider != null)
        {
            volumeSlider.gameObject.SetActive(false);
            isSliderVisible = false;
        }

        if (mainMenuPanel != null)
        {
            mainMenuPanel.SetActive(true);
        }
        if (gameManager != null)
        {
            gameManager.PauseGame();
        }
    }

    void ToggleVolumeSlider()
    {
        if (modeSelectPanel != null && modeSelectPanel.activeSelf)
        {
            modeSelectPanel.SetActive(false);
        }

        if (volumeSlider != null)
        {
            isSliderVisible = !isSliderVisible;
            volumeSlider.gameObject.SetActive(isSliderVisible);
        }
        modeSelectPanel.gameObject.SetActive(false);
        overflowImagePlay.gameObject.SetActive(false);
        overflowImageSetting.gameObject.SetActive(true);
    }

    void SetVolume(float volume)
    {
        AudioListener.volume = volume;
    }

    void QuitGame()
    {
        Application.Quit();
    }
}