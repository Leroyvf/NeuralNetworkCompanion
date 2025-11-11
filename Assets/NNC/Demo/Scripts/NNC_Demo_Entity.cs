using System;
using UnityEngine;


public abstract class NNC_Demo_Entity : MonoBehaviour
{
    [SerializeField] float maxHealth = 100;
    private float currentHealth;

    public float CurrentHealth => currentHealth;
    protected virtual void Start()
    {
        currentHealth = maxHealth;
    }

    public virtual void TakeDamage(float amount)
    {
        currentHealth -= amount;
        if (currentHealth <= 0)
            Death();
    }

    protected virtual void Death()
    {
        Destroy(gameObject);
    }

    public virtual float GetHealthPercentage()
    {
        return currentHealth/maxHealth;
    }
}
