using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class Health : MonoBehaviour
{
    // Initiliaze variables
    private Death Death;
    private GameManager gameManager;

    // Public variables we can edit in Unity.
    public float CurrentHealth = 100;
    public float MaxHealth = 100;
    public bool Main = false;

    // Upon starting the game.
    void Start()
    {
        // Find our components.
        Death = GetComponent<Death>();
        gameManager = GameObject.FindFirstObjectByType<GameManager>();
    }

    // For any sanity checks regarding if the target is alive.
    public virtual bool IsAlive()
    {
        // Returns true or false from the comparison. (Can be called to quickly check logic.)
        return CurrentHealth > 0.0f;
    }

    // Full death logic
    public virtual void doDeath()
    {
        // If our target is the player and the player has lives.
        if (gameObject.name == "Player" && gameManager.Lives > 0)
        {
            // Do our respawn logic.
            gameManager.RemoveLife();
            CurrentHealth = MaxHealth;
            // Reposition to the center.
            gameObject.GetComponent<Transform>().position = new Vector3(0f, 0f, 0f);
        }
        // If the "Death" variable has not errored.
        else if (Death != null)
        {
            // Use it to properly clean up something after death.
            Death.Die();
        }
    }

    // For events that we want to damage the target properly.
    public virtual void InflictDamage(float Damage)
    {
        // Subtract health from the target.
        CurrentHealth -= Damage;

        // Prevent negative overflow.
        if (CurrentHealth < 0.0f)
        {
            // Set it to its minimum in the event that it goes negative.
            CurrentHealth = 0.0f;
        }
    
        // Do death logic when something dies. NOTE: 0.0f is what we set it to even if the number goes below 0.0f
        if (CurrentHealth == 0.0f) { doDeath(); }
    }

    // In the event that we want to healt the target.
    public virtual void InflictHeal(float Heal)
    {
        // Add health to target.
        CurrentHealth += Heal;
        // Prevent overflow.
        if (CurrentHealth > MaxHealth)
        {
            // Set to max health if we overflowed too much.
            CurrentHealth = MaxHealth;
        }
    }


}
