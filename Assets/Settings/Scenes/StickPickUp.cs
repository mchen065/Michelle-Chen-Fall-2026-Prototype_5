using UnityEngine;

public class StickPickup : MonoBehaviour
{
    public float fuelAmount = 25f;

    private bool collected = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected)
            return;

        TorchSystem torch =
            other.GetComponentInParent<TorchSystem>();

        if (torch != null)
        {
            collected = true;

            torch.AddFuel(fuelAmount);

            LevelOneGamr.instance.AddStick();

            gameObject.SetActive(false);
        }
    }
}