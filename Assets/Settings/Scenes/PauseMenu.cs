using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    public GameObject mainMenuPanel;
    public GameObject pauseMenuPanel;
    public GameObject gameUI;

    public Slider volumeSlider;
    public Toggle muteToggle;

    private bool gameStarted = false;
    private bool paused = false;

    void Start()
    {
        mainMenuPanel.SetActive(true);
        pauseMenuPanel.SetActive(false);

        if (gameUI != null)
        {
            gameUI.SetActive(false);
        }

        Time.timeScale = 0f;

        // Starting volume
        AudioListener.volume = 1f;

        if (volumeSlider != null)
        {
            volumeSlider.minValue = 0f;
            volumeSlider.maxValue = 1f;
            volumeSlider.value = 1f;
        }

        if (muteToggle != null)
        {
            muteToggle.isOn = false;
        }
    }

    void Update()
    {
        if (Keyboard.current == null)
            return;

        if (gameStarted &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            TogglePause();
        }
    }

    public void StartGame()
    {
        mainMenuPanel.SetActive(false);
        pauseMenuPanel.SetActive(false);

        if (gameUI != null)
        {
            gameUI.SetActive(true);
        }

        gameStarted = true;
        paused = false;

        Time.timeScale = 1f;
    }

    public void TogglePause()
    {
        if (paused == false)
        {
            PauseGame();
        }
        else
        {
            ResumeGame();
        }
    }

    public void PauseGame()
    {
        if (gameStarted == false)
            return;

        paused = true;

        pauseMenuPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        paused = false;

        pauseMenuPanel.SetActive(false);

        Time.timeScale = 1f;
    }

    public void MainMenu()
    {
        paused = false;
        gameStarted = false;

        pauseMenuPanel.SetActive(false);

        if (gameUI != null)
        {
            gameUI.SetActive(false);
        }

        mainMenuPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void ChangeVolume(float volume)
    {
        // Do not change volume while muted
        if (muteToggle != null && muteToggle.isOn)
            return;

        AudioListener.volume = volume;
    }

    public void MuteSound(bool muted)
    {
        if (muted == true)
        {
            AudioListener.volume = 0f;
        }
        else
        {
            if (volumeSlider != null)
            {
                AudioListener.volume = volumeSlider.value;
            }
            else
            {
                AudioListener.volume = 1f;
            }
        }
    }
}