using UnityEngine;
using TMPro;

public class LevelOneGamr : MonoBehaviour
{
    public static LevelOneGamr instance;

    public TMP_Text stickText;

    public GameObject winScreen;
    public GameObject loseScreen;

    public int sticksNeeded = 6;
    public int sticksCollected = 0;

    private bool gameEnded = false;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        winScreen.SetActive(false);
        loseScreen.SetActive(false);

        UpdateStickText();
    }

    public void AddStick()
    {
        sticksCollected++;

        UpdateStickText();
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

        winScreen.SetActive(true);

        Time.timeScale = 0f;

        Debug.Log("Human escaped!");
    }

    public void LoseGame()
    {
        if (gameEnded)
            return;

        gameEnded = true;

        loseScreen.SetActive(true);

        Time.timeScale = 0f;

        Debug.Log("Wendigo got the Human!");
    }

    void UpdateStickText()
    {
        if (stickText != null)
        {
            stickText.text =
                "Sticks: " +
                sticksCollected +
                "/" +
                sticksNeeded;
        }
    }
}