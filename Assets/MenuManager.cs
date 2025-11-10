using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public GameObject mainMenuPanel;
    public GameObject gameOverPanel;  // Panel game over
    public Slider volumeSlider;
    public Button playButton;
    public Button settingsButton;
    public Button quitButton;
    public Button retryButton;  
    public Button backToMenuButton;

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
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        if (playButton != null)
        {
            playButton.onClick.AddListener(StartGame);
        }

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

    void StartGame()
    {
        if (gameManager != null)
        {
            gameManager.StartGame();
        }
        if (mainMenuPanel != null)
        {
            mainMenuPanel.SetActive(false);
        }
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
        if (volumeSlider != null)
        {
            isSliderVisible = !isSliderVisible;
            volumeSlider.gameObject.SetActive(isSliderVisible);
        }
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