using UnityEngine;
using UnityEngine.UI;

public class PlayerUI : MonoBehaviour
{
    public PlayerStats playerStats;
    public Slider healthSlider;
    public Slider staminaSlider;

    void Update()
    {
        if (playerStats == null) return;

        if (healthSlider != null)
            healthSlider.value = playerStats.currentHealth / playerStats.maxHealth;

        if (staminaSlider != null)
            staminaSlider.value = playerStats.currentStamina / playerStats.maxStamina;
    }
}