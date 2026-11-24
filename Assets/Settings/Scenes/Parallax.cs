using UnityEngine;

public class Parallax : MonoBehaviour
{
    public Transform cameraTransform;

    public Transform[] backgroundPieces;

    public float parallaxAmount = 0.5f;

    private float lastCameraX;
    private float backgroundWidth;

    void Start()
    {
        lastCameraX = cameraTransform.position.x;

        if (backgroundPieces.Length > 0)
        {
            SpriteRenderer sprite =
                backgroundPieces[0].GetComponent<SpriteRenderer>();

            backgroundWidth =
                sprite.bounds.size.x;
        }
    }

    void LateUpdate()
    {
        if (cameraTransform == null)
            return;

        float cameraMovement =
            cameraTransform.position.x - lastCameraX;

        // Parallax movement
        transform.position +=
            Vector3.right *
            cameraMovement *
            parallaxAmount;

        lastCameraX =
            cameraTransform.position.x;

        // Infinite scrolling
        foreach (Transform piece in backgroundPieces)
        {
            float distance =
                cameraTransform.position.x -
                piece.position.x;

            if (distance > backgroundWidth * 1.5f)
            {
                piece.position +=
                    Vector3.right *
                    backgroundWidth *
                    backgroundPieces.Length;
            }

            if (distance < -backgroundWidth * 1.5f)
            {
                piece.position -=
                    Vector3.right *
                    backgroundWidth *
                    backgroundPieces.Length;
            }
        }
    }
}