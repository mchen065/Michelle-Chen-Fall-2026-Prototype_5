using UnityEngine;
using TMPro;

public class LevelOneGamr : MonoBehaviour
{
    public static LevelOneGamr instance;

    public int sticksCollected = 0;
    public int sticksNeeded = 6;

    public TMP_Text stickText;

    public WendigoController wendigo;

    public GameObject winScreen;
    public GameObject loseScreen;

    private bool chaseStarted = false;
    private bool gameEnded = false;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        if (winScreen != null)
            winScreen.SetActive(false);

        if (loseScreen != null)
            loseScreen.SetActive(false);

        UpdateStickText();
    }

    public void AddStick()
    {
        sticksCollected++;

        if (sticksCollected > sticksNeeded)
            sticksCollected = sticksNeeded;

        UpdateStickText();

        // Start final chase at 6/6
        if (sticksCollected >= sticksNeeded &&
            chaseStarted == false)
        {
            chaseStarted = true;

            if (wendigo != null)
                wendigo.SpeedBoost();
        }
    }

    public bool HasEnoughSticks()
    {
        return sticksCollected >= sticksNeeded;
    }

    public void WinGame()
    {
        if (gameEnded)
            return;

        gameEnded = true;

        if (winScreen != null)
            winScreen.SetActive(true);

        Time.timeScale = 0f;
    }

    public void LoseGame()
    {
        if (gameEnded)
            return;

        gameEnded = true;

        if (loseScreen != null)
            loseScreen.SetActive(true);

        Time.timeScale = 0f;
    }

    void UpdateStickText()
    {
        if (stickText != null)
        {
            stickText.text =
                sticksCollected + "/" + sticksNeeded;
        }
    }
}