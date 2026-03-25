using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [Header("Health")]
    public float maxHealth = 100f;
    public float currentHealth;

    [Header("Stamina")]
    public float maxStamina = 100f;
    public float currentStamina;
    public float staminaDrainPerSecond = 25f;
    public float staminaRecoveryPerSecond = 20f;

    void Awake()
    {
        currentHealth = maxHealth;
        currentStamina = maxStamina;
    }

    public bool HasStamina()
    {
        return currentStamina > 0f;
    }

    public void DrainStamina(float deltaTime)
    {
        currentStamina -= staminaDrainPerSecond * deltaTime;
        if (currentStamina < 0f)
            currentStamina = 0f;
    }

    public void RecoverStamina(float deltaTime)
    {
        currentStamina += staminaRecoveryPerSecond * deltaTime;
        if (currentStamina > maxStamina)
            currentStamina = maxStamina;
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        if (currentHealth < 0f)
            currentHealth = 0f;

        Debug.Log("HP: " + currentHealth + "/" + maxHealth);

        if (currentHealth <= 0f)
        {
            Debug.Log("Игрок погиб");
        }
    }
}