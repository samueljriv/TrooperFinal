using UnityEngine;

public class Death : MonoBehaviour
{     
    // Variables
    private GameManager gameManager;
    
    // On game start.
    void Start()
    {
        // Find the Game Manager component.
        gameManager = GameObject.FindFirstObjectByType<GameManager>();
    }

    // On the final death cleanup event.
    public virtual void Die()
    {
        // Play our explosion sound.
        gameManager.PlayBreak(GetComponent<Transform>().position);

        // Check if we are handling an obstacle.
        if (gameObject.name == "GameObstacle" || gameObject.name == "ChaserEnemy")
        {
            // Increment the counters.
            gameManager.ObstacleCount -= 1;
            Debug.Log(gameManager.ObstacleCount.ToString());
            gameManager.AddPoints();
        }
        // We don't want to delete the player for replayability.
        if (gameObject.name == "Player")
        {
            // So instead we set it to be inactive.
            gameObject.SetActive(false);
        }
        else
        {
            // Delete it from the playing field.
            Destroy(gameObject);
        }
    }
}