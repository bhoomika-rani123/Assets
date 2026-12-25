using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    public PlayerHealth playerHealth;
    public Slider healthSlider;
    public Text healthText;

    private void Start()
    {
        if (playerHealth == null)
        {
            Debug.LogError("PlayerHealth is not assigned!");
            return;
        }

        playerHealth.OnHealthChanged += UpdateHealth;
        UpdateHealth(playerHealth.CurrentHealth);
    }

    private void UpdateHealth(float health)
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = playerHealth.maxHealth;
            healthSlider.value = health;
        }

        if (healthText != null)
        {
            healthText.text = Mathf.CeilToInt(health).ToString();
        }
    }

    private void OnDestroy()
    {
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged -= UpdateHealth;
        }
    }
}