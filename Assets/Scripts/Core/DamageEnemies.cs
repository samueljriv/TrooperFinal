using UnityEngine;

public class DamageEnemies : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    // Variables
    public float DamageNum = 100.0f;
    
    // Whenever another object passes through this one
    void OnTriggerEnter2D ( Collider2D other ) {
        // Get its health component and controller component
        Health OtherHealth = other.GetComponent<Health>();
        Controller OtherController = other.GetComponent<Controller>();

        // Sanity check. (If something has a controller it is our player so we don't damage it.)
        if (OtherController != null) { return; }
        if (OtherHealth != null) {
            // Deal damage to it.
            OtherHealth.InflictDamage(DamageNum);
        }
     }
}
