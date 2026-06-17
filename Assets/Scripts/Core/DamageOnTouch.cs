using UnityEngine;

public class DamageOnTouch : MonoBehaviour
{
    // Variables
    public float DamageNum = 100.0f;
    
    // When something intersects it
    void OnTriggerEnter2D ( Collider2D other ) {
        // Find its health and controller component.
        Health OtherHealth = other.GetComponent<Health>();
        Controller OtherController = other.GetComponent<Controller>();
        // Sanity check. (We don't wanna damage uncontrolled objects!)
        if (OtherHealth != null && OtherController) {
            // Damage it.
            OtherHealth.InflictDamage(DamageNum);
        }
     }
}
