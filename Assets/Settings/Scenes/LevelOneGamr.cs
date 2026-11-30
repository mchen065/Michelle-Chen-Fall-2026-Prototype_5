using UnityEngine;
using TMPro;

public class LevelOneGamr : MonoBehaviour
{
    public static LevelOneGamr instance;

    public int sticksCollected = 0;
    public int sticksNeeded = 6;

    public TMP_Text stickText;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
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

    void UpdateStickText()
    {
        if (stickText != null)
        {
            stickText.text =
                sticksCollected + "/" + sticksNeeded;
        }
    }
}