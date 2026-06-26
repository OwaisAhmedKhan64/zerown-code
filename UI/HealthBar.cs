using UnityEngine;
using UnityEngine.UI; // Required for UI elements

public class HealthBar : MonoBehaviour
{
    private Slider slider;

    private void Awake()
    {
        slider = GetComponent<Slider>();
    }

    public void SetMaxHealth(int maxHealth)
    {
        slider.maxValue = maxHealth;
        slider.value = maxHealth; // Start full
    }

    public void SetHealth(int currentHealth)
    {
        slider.value = currentHealth;
    }
}