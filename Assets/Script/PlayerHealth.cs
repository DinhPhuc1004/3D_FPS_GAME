using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 24;
    private int currentHealth;

    [Header("UI")]
    public Slider healthSlider;
    public GameObject fillArea;
    public TMP_Text currentHealthText;   // TMP_Text
    public GameObject gameOverPanel;
    public TMP_Text killCountText;
    public TMP_Text scoreText;
    void Start()
    {
        currentHealth = maxHealth;

        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }

        UpdateHealthUI();
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
        }

        UpdateHealthUI();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void UpdateHealthUI()
    {
        if (currentHealthText != null)
        {
            string[] parts = currentHealthText.text.Split('/');
            if (parts.Length == 2)
            {
                int displayedHealth = Mathf.Max(currentHealth, 0);
                currentHealthText.text = displayedHealth + "/" + parts[1];
            }
        }
    }

    void Die()
    {
        if (GameManager.instance.isGameOver) return;
        Debug.Log("Player is dead!");

        if (fillArea != null)
        {
            fillArea.SetActive(false);
        }
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            if (killCountText != null)
            {
                killCountText.text = "Kills: " + GameManager.instance.killCount;
            }
            
        if (scoreText != null)
        {
            scoreText.text = "Score: " + GameManager.instance.score;
        }
        }
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        GameManager.instance.isGameOver = true;
         GameManager.instance.ResetCombo(); 
        // TODO: Death logic
        Time.timeScale = 0f;
    }
    public void Heal(int healAmount)
    {
        currentHealth += healAmount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
        }

        UpdateHealthUI();
    }
}
