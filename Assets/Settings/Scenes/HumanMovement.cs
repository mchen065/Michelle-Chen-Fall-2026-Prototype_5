using UnityEngine;
using UnityEngine.InputSystem;

public class HumanMovement : MonoBehaviour
{
    public float speed = 5f;

    private Rigidbody2D rb;
    private float moveX;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        moveX = 0;

        if (Keyboard.current == null)
            return;

        if (Keyboard.current.aKey.isPressed)
        {
            moveX = -1;
        }

        if (Keyboard.current.dKey.isPressed)
        {
            moveX = 1;
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(
            moveX * speed,
            rb.linearVelocity.y
        );
    }

    public void StopPlayer()
    {
        moveX = 0;

        rb.linearVelocity = Vector2.zero;

        enabled = false;
    }
}