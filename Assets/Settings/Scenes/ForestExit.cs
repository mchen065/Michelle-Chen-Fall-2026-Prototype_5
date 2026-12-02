using UnityEngine;

public class ForestExit : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        HumanMovement human =
            other.GetComponentInParent<HumanMovement>();

        if (human == null)
            return;

        if (LevelOneGamr.instance.HasEnoughSticks())
        {
            LevelOneGamr.instance.WinGame();

            Debug.Log("PLAYER ESCAPED!");
        }
        else
        {
            Debug.Log("NOT ENOUGH STICKS!");
        }
    }
}