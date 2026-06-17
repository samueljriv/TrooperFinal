using UnityEngine;

public class ChaseBehavior : MonoBehaviour
{
    public float speed = 5f;

    private Transform playerTransform;

    void Start()
    {
        // Find the player object by its exact name in the Hierarchy
        GameObject playerObj = GameObject.Find("Player");

        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
        }
    }

    void Update()
    {
        if (playerTransform == null) return;

        float step = speed * Time.deltaTime;
        transform.position = Vector3.MoveTowards(transform.position, playerTransform.position, step);
    }
}
