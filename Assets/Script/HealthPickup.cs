using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    public int healAmount = 5;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.Heal(healAmount);
            }

            Destroy(gameObject);  // ✅ Biến mất sau khi nhặt
        }
    }
}
