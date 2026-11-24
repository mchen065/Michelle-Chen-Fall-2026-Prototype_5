using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering.Universal;
using TMPro;
using System.Collections;

public class TorchSystem : MonoBehaviour
{
    public float maxFuel = 100f;
    public float currentFuel;

    public float burnRate = 1.25f;

    public Slider torchSlider;
    public TMP_Text torchText;

    public Light2D torchLight;

    public float brightLight = 1.2f;
    public float dimLight = 0.2f;

    public HumanMovement human;
    public WendigoController wendigo;

    private bool torchOut = false;

    public bool IsLit
    {
        get
        {
            return currentFuel > 0;
        }
    }

    void Start()
    {
        currentFuel = maxFuel;

        if (torchSlider != null)
        {
            torchSlider.maxValue = maxFuel;
            torchSlider.value = currentFuel;
        }

        UpdateTorch();
    }

    void Update()
    {
        if (torchOut)
            return;

        currentFuel -=
            burnRate * Time.deltaTime;

        currentFuel = Mathf.Clamp(
            currentFuel,
            0,
            maxFuel
        );

        UpdateTorch();

        if (currentFuel <= 0)
        {
            StartCoroutine(TorchOut());
        }
    }

    public void AddFuel(float amount)
    {
        if (torchOut)
            return;

        currentFuel += amount;

        currentFuel = Mathf.Clamp(
            currentFuel,
            0,
            maxFuel
        );

        UpdateTorch();
    }

    void UpdateTorch()
    {
        float percent =
            currentFuel / maxFuel;

        if (torchSlider != null)
        {
            torchSlider.value = currentFuel;
        }

        float secondsLeft =
            currentFuel / burnRate;

        if (torchText != null)
        {
            torchText.text =
                "LIGHT: " +
                Mathf.CeilToInt(percent * 100) +
                "%\nTIME: " +
                Mathf.CeilToInt(secondsLeft) +
                "s";
        }

        if (currentFuel <= 0)
        {
            torchLight.enabled = false;
        }
        else
        {
            torchLight.enabled = true;

            torchLight.intensity =
                Mathf.Lerp(
                    dimLight,
                    brightLight,
                    percent
                );
        }
    }

    IEnumerator TorchOut()
    {
        torchOut = true;

        human.StopPlayer();

        wendigo.BeginCatch();

        yield return new WaitForSeconds(3f);

        LevelOneGamr.instance.LoseGame();
    }
}