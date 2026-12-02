using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering.Universal;

public class TorchSystem : MonoBehaviour
{
    public float maxFuel = 100f;
    public float fuel = 100f;
    public float burnRate = 1.25f;

    public Slider fuelSlider;
    public Light2D torchLight;

    public HumanMovement human;
    public WendigoController wendigo;

    private bool torchDead = false;

    public bool IsLit
    {
        get { return fuel > 0; }
    }

    void Start()
    {
        fuel = maxFuel;

        if (fuelSlider != null)
        {
            fuelSlider.maxValue = maxFuel;
            fuelSlider.value = fuel;
        }

        if (torchLight != null)
        {
            torchLight.intensity = 1f;
        }
    }

    void Update()
    {
        if (torchDead)
            return;

        // Lose fuel over time
        fuel -= burnRate * Time.deltaTime;

        if (fuel < 0)
            fuel = 0;

        // Update slider
        if (fuelSlider != null)
        {
            fuelSlider.value = fuel;
        }

        // Make light dimmer
        if (torchLight != null)
        {
            torchLight.intensity = fuel / maxFuel;
        }

        // Torch completely dies
        if (fuel <= 0)
        {
            TorchOut();
        }
    }

    public void AddFuel(float amount)
    {
        fuel += amount;

        if (fuel > maxFuel)
            fuel = maxFuel;
    }

    void TorchOut()
    {
        torchDead = true;

        if (torchLight != null)
        {
            torchLight.enabled = false;
        }

        if (human != null)
        {
            human.StopPlayer();
        }

        if (wendigo != null)
        {
            wendigo.BeginCatch();
        }
    }

}