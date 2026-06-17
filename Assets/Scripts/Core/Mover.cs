using UnityEngine;

public abstract class Mover : MonoBehaviour
{
    // Variables
    public Transform tf;
    public AudioSource Source;
    public AudioClip ShotSound;
    public float MovementSpeed = 5.0f;
    public float MinXBound = -5.0f;
    public float MaxXBound = 5.0f;
    public float MinYBound = -5.0f;
    public float MaxYBound = 5.0f;
    public float FastSpeed = 2.0f;
    public float SlowSpeed = 0.5f;
    public Color spriteColor;

    // Script-specific variables.
    private SpriteRenderer theRenderer; 
    private GameManager gameManager;
   
    // On instance start.
    protected virtual void Start()
    {
        // Get our components.
        tf = GetComponent<Transform>();
        theRenderer = GetComponent<SpriteRenderer>();
        gameManager = GameObject.FindFirstObjectByType<GameManager>();

        // Ensure our sprite is visible by setting its alpha to 1.
        spriteColor.a = 1.0f;
    }

    // Function for teleporting to a random position on the board.
    public virtual void RandomPosition()
    {
        // Generate 2 random numbers for our axises.
        float randomX = Random.Range(MinXBound, MaxXBound);
        float randomY = Random.Range(MinYBound, MaxYBound);

        // Set the position of our instance to those axises.
        tf.position = new Vector3(randomX, randomY, 0.0f);

        // Generate random numbers for our RGB values.
        spriteColor.r = Random.Range(0.0f, 1.0f);
        spriteColor.g = Random.Range(0.0f, 1.0f);
        spriteColor.b = Random.Range(0.0f, 1.0f);

        // If we have a renderer.
        if (theRenderer != null)
        {   
            // Use it and set the sprite's color to those RGB values made into a color.
            theRenderer.color = spriteColor;
        }
    }

    // Our main function for moving the instance.
    public virtual void MovePawn(int verticalDirection, int horizontalDirection, bool SpeedIncrease, bool SpeedDecrease)
    {
        // Check what state we're in.
        if (SpeedDecrease)
        {
            // We are in the speed decrease mode, use our slow speed and assign our position accordingly.
            tf.position = tf.position + new Vector3(
                horizontalDirection * Time.deltaTime * MovementSpeed * SlowSpeed,
                verticalDirection * Time.deltaTime * MovementSpeed * SlowSpeed,
                0.0f);
        }
        else if (SpeedIncrease)
        {
            // We are in the speed increase mode, use our fast speed and assign our position accordingly.
            tf.position = tf.position + new Vector3(
                horizontalDirection * Time.deltaTime * MovementSpeed * FastSpeed,
                verticalDirection * Time.deltaTime * MovementSpeed * FastSpeed,
                0.0f);
        }
        else 
        {
            // We are in the normal mode, use our normal speed and assign our position accordingly.
            tf.position = tf.position + new Vector3(
                horizontalDirection * Time.deltaTime * MovementSpeed,
                verticalDirection * Time.deltaTime * MovementSpeed,
                0.0f);
        }
    }

    // Function for an instantaneous leap in position towards a specific direction.
    public virtual void ShiftPawn(int verticalDirection, int horizontalDirection)
    {
        // Take our current position and increment it directly with the supplied arguements.
        tf.position = tf.position + new Vector3(
            horizontalDirection,
            verticalDirection,
            0.0f
        );
    }

    // Function to make the instance shoot a projectile out.
    public virtual void MakeShot(int verticalDirection, int horizontalDirection)
    {
        // Basic sanity checks.
        if (tf == null){ Debug.Log("No transform found!");}
        if (gameManager == null){ Debug.Log("No gameManager found!");}
        if (Source)
        {
            // Play our shot sound in a matter that allows it to overlap.
            Source.PlayOneShot(ShotSound, 1.0f);
        }
        // Handle that shot and ensure it gets cleaned up automatically.
        // We supply the direction arguements to ensure the shot travels in the same direction as our player.
        StartCoroutine(gameManager.Shoot(new Vector3(verticalDirection, horizontalDirection, 0.0f), tf.position));
    }
}
