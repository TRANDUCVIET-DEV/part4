using UnityEngine;

public class Health : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 3;

    private int currentHealth;

    [Header("Death Effect")]
    public GameObject explosionPrefab;

    void Start()
    {
        currentHealth = maxHealth;
    }

    // Hàm nhận sát thương (Enemy & Player đều dùng)
    public void TakeDamage(int damage)
    {
        if (currentHealth <= 0) return;

        currentHealth -= damage;

        Debug.Log(gameObject.name + " HP: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // Khi chết
    protected virtual void Die()
    {
        if (explosionPrefab != null)
        {
            GameObject exp = Instantiate(
                explosionPrefab,
                transform.position,
                Quaternion.identity
            );

            Destroy(exp, 1f);
        }

        Destroy(gameObject);
    }

    // (Tuỳ chọn) Lấy máu hiện tại để hiển thị UI sau này
    public int GetCurrentHealth()
    {
        return currentHealth;
    }
}
