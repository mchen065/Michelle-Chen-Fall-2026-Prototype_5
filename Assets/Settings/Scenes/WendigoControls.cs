using UnityEngine;
using UnityEngine.InputSystem;

public class WendigoController : MonoBehaviour
{
    public float speed = 3.5f;
    public float catchSpeed = 8f;

    public Transform human;

    public TorchSystem torch;

    public float fireDistance = 4f;
    public float warningDistance = 12f;

    public AudioSource screamSound;
    public AudioSource lovedOneSound;
    public AudioSource growlSound;

    public CanvasGroup darkScreen;

    public ParticleSystem blackFog;

    private Rigidbody2D rb;

    private float moveX;

    private bool catching = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        if (darkScreen != null)
            darkScreen.alpha = 0;

        if (blackFog != null)
            blackFog.Stop();

        if (growlSound != null)
        {
            growlSound.loop = true;
            growlSound.volume = 0;
            growlSound.Play();
        }
    }

    void Update()
    {
        if (human == null)
            return;

        float distance =
            Mathf.Abs(
                transform.position.x -
                human.position.x
            );

        UpdateScaryEffects(distance);

        if (catching)
            return;

        moveX = 0;

        if (Keyboard.current == null)
            return;

        if (Keyboard.current.leftArrowKey.isPressed)
            moveX = -1;

        if (Keyboard.current.rightArrowKey.isPressed)
            moveX = 1;

        if (Keyboard.current.upArrowKey.wasPressedThisFrame)
        {
            if (screamSound != null)
                screamSound.Play();
        }

        if (Keyboard.current.downArrowKey.wasPressedThisFrame)
        {
            if (lovedOneSound != null)
                lovedOneSound.Play();
        }
    }

    void FixedUpdate()
    {
        if (human == null)
            return;

        if (catching)
        {
            float direction =
                Mathf.Sign(
                    human.position.x -
                    transform.position.x
                );

            rb.linearVelocity =
                new Vector2(
                    direction * catchSpeed,
                    rb.linearVelocity.y
                );

            return;
        }

        float distance =
            Mathf.Abs(
                human.position.x -
                transform.position.x
            );

        // Torch keeps Wendigo away
        if (torch != null &&
            torch.IsLit &&
            distance <= fireDistance)
        {
            float away =
                Mathf.Sign(
                    transform.position.x -
                    human.position.x
                );

            if (away == 0)
                away = 1;

            rb.linearVelocity =
                new Vector2(
                    away * 6f,
                    rb.linearVelocity.y
                );

            return;
        }

        rb.linearVelocity =
            new Vector2(
                moveX * speed,
                rb.linearVelocity.y
            );
    }

    void UpdateScaryEffects(float distance)
    {
        float danger =
            1f -
            Mathf.InverseLerp(
                2f,
                warningDistance,
                distance
            );

        danger = Mathf.Clamp01(danger);

        if (catching)
            return;

        if (darkScreen != null)
        {
            darkScreen.alpha =
                danger * 0.45f;
        }

        if (growlSound != null)
        {
            growlSound.volume =
                danger;
        }

        if (blackFog != null)
        {
            var emission =
                blackFog.emission;

            emission.rateOverTime =
                danger * 20f;

            if (danger > 0.1f)
            {
                if (!blackFog.isPlaying)
                    blackFog.Play();
            }
            else
            {
                blackFog.Stop();
            }
        }
    }

    public void BeginCatch()
    {
        catching = true;

        if (darkScreen != null)
        {
            darkScreen.alpha = 0.85f;
        }

        if (growlSound != null)
        {
            growlSound.volume = 1f;
        }

        if (blackFog != null)
        {
            var emission =
                blackFog.emission;

            emission.rateOverTime = 150f;

            blackFog.Play();
        }
    }
}