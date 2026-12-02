using UnityEngine;
using UnityEngine.InputSystem;

public class WendigoController : MonoBehaviour
{
    public float speed = 3.5f;
    public float chaseSpeed = 9f;

    public AudioSource screamSound;
    public AudioSource lovedOneSound;

    private Rigidbody2D rb;
    private float moveX;

    private bool finalChase = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        moveX = 0;

        if (Keyboard.current == null)
            return;

        // Player 2 movement
        if (Keyboard.current.leftArrowKey.isPressed)
        {
            moveX = -1;
        }

        if (Keyboard.current.rightArrowKey.isPressed)
        {
            moveX = 1;
        }

        // Scream
        if (Keyboard.current.upArrowKey.wasPressedThisFrame)
        {
            if (screamSound != null)
            {
                screamSound.Play();
            }
        }

        // Loved one's voice
        if (Keyboard.current.downArrowKey.wasPressedThisFrame)
        {
            if (lovedOneSound != null)
            {
                lovedOneSound.Play();
            }
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(
            moveX * speed,
            rb.linearVelocity.y
        );
    }

    // Called when player collects all 6 sticks
    public void SpeedBoost()
    {
        finalChase = true;

        speed = chaseSpeed;

        Debug.Log("WENDIGO SPEED BOOST!");
    }

    // Called when torch reaches 0
    public void BeginCatch()
    {
        finalChase = true;

        speed = chaseSpeed;

        Debug.Log("TORCH OUT - WENDIGO CHASE!");
    }

    // Wendigo touches Human
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (finalChase == false)
            return;

        HumanMovement human =
            collision.gameObject.GetComponentInParent<HumanMovement>();

        if (human != null)
        {
            human.StopPlayer();

            if (LevelOneGamr.instance != null)
            {
                LevelOneGamr.instance.LoseGame();
            }

            Debug.Log("WENDIGO CAUGHT THE PLAYER!");
        }
    }
}