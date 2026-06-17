using UnityEngine;

public class ScreenWrap : MonoBehaviour
{
    // Define the boundaries, we call these from the GameManager.
    public float maxX;
    public float maxY;

    private GameManager gameManager;

    // Upon the moment this instance is properly initalized.
    void Start()
    {
        // Find the Game Manager component.
        gameManager = GameObject.FindFirstObjectByType<GameManager>();
        maxX = gameManager.ScreenWrapBoundX;
        maxY = gameManager.ScreenWrapBoundY;
    }
    void Update()
    {
        ScreenWrapCheck();
    }

    void ScreenWrapCheck()
    {
        Vector3 currentPosition = transform.position;

        // Horizontal wrapping (if we exceed X bounds).
        if (currentPosition.x > maxX)
        {
            // We wrap the X bounds.
            currentPosition.x = -maxX;
        }
        // Ditto but reverse.
        else if (currentPosition.x < -maxX)
        {
            currentPosition.x = maxX;
        }

        // Ditto for vertical wrapping.
        if (currentPosition.y > maxY)
        {
            currentPosition.y = -maxY;
        }
        else if (currentPosition.y < -maxY)
        {
            currentPosition.y = maxY;
        }

        // Apply the modified position back to the object.
        transform.position = currentPosition;
    }
}
