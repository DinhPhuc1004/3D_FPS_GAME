using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health Settings")]
    int currentHealth;
    bool isDead = false;
    public int maxHealth = 50;

    [Header("UI")]
    public Slider slider;
    public GameObject fillArea;

    [Header("Billboard")]
    public Transform targetToLookAt; // Gán Player Transform vào đây
    [Header("Drops")]
    public GameObject healthPickupPrefab;
    public float dropChance = 0.3f;
    public System.Action OnEnemyDeath;
    void Start()
    {
        currentHealth = maxHealth;
        slider.maxValue = maxHealth;
        slider.value = currentHealth;
    }

    void Update()
    {
        if (isDead) return; 
        // Luôn quay health bar nhìn về player
        if (targetToLookAt != null)
        {
            Vector3 direction = (targetToLookAt.position - slider.transform.position).normalized;
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            slider.transform.rotation = Quaternion.Euler(0, lookRotation.eulerAngles.y, 0);
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        slider.value = currentHealth;

        if (currentHealth <= 0)
        {
            Die();
        }
    }
     void Die()
    {
         if (isDead) return;  // ✅ Chặn lần nữa phòng lỗi logic
    isDead = true;
        Debug.Log(gameObject.name + " is dead!");

        if (fillArea != null)
        {
            fillArea.SetActive(false);
        }

       
        GameManager.instance.AddKill();
          if (healthPickupPrefab != null && Random.value <= dropChance)
    {
        Instantiate(healthPickupPrefab, transform.position + Vector3.up * 1f, Quaternion.identity);
    }
        if (OnEnemyDeath != null)
        OnEnemyDeath.Invoke();

       
        Destroy(gameObject);
    }
}
