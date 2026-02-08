using UnityEngine;

public class Player : MonoBehaviour
{
    public GameObject destructionFX;

    public static Player instance;

    public int maxHP = 3;
    private int currentHP;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    void Start()
    {
        currentHP = maxHP;
    }

    // Nhận sát thương
    public void GetDamage(int damage)
    {
        if (currentHP <= 0) return;

        currentHP -= damage;

        Debug.Log("Player HP: " + currentHP);

        if (currentHP <= 0)
        {
            Destruction();
        }
    }

    // Khi chết
    void Destruction()
    {
        if (destructionFX != null)
        {
            Instantiate(
                destructionFX,
                transform.position,
                Quaternion.identity
            );
        }

        Destroy(gameObject);
    }
}
