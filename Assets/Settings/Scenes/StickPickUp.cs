using UnityEngine;

public class StickPickup : MonoBehaviour
{
    public float fuelAmount = 25f;

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Touched by: " + other.name);

        TorchSystem torch =
            other.GetComponentInParent<TorchSystem>();

        if (torch == null)
        {
            Debug.Log("NO TORCH SYSTEM FOUND");
            return;
        }

        Debug.Log("TORCH SYSTEM FOUND");

        torch.AddFuel(fuelAmount);

        if (LevelOneGamr.instance != null)
        {
            LevelOneGamr.instance.AddStick();
        }

        Debug.Log("STICK COLLECTED");

        Destroy(gameObject);
    }
}