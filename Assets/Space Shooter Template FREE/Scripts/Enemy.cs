using System.Collections;
using UnityEngine;

/// <summary>
/// Enemy health and shooting behavior
/// </summary>
public class Enemy : MonoBehaviour
{
    #region FIELDS

    [Header("Health")]
    [Tooltip("Health points")]
    public int health = 3;

    [Header("Shooting")]
    [Tooltip("Enemy projectile prefab")]
    public GameObject projectile;

    [Tooltip("Chance to shoot (0 - 100)")]
    [Range(0, 100)]
    public int shotChance = 100;

    [Tooltip("Min time between shots")]
    public float shotTimeMin = 2f;

    [Tooltip("Max time between shots")]
    public float shotTimeMax = 3f;

    [Header("VFX")]
    [Tooltip("VFX prefab generating after destruction")]
    public GameObject destructionVFX;

    public GameObject hitEffect;

    #endregion


    private void Start()
    {
        // Bắt đầu vòng lặp bắn
        StartCoroutine(ShootingLoop());
    }


    // Loop bắn liên tục
    IEnumerator ShootingLoop()
    {
        yield return new WaitForSeconds(Random.Range(0.5f, 1.5f)); // Delay lúc spawn

        while (true)
        {
            TryShoot();

            // Chờ random time rồi bắn tiếp
            float delay = Random.Range(shotTimeMin, shotTimeMax);
            yield return new WaitForSeconds(delay);
        }
    }


    // Thử bắn theo tỉ lệ %
    void TryShoot()
    {
        if (projectile == null) return;

        float chance = Random.Range(0f, 100f);

        if (chance <= shotChance)
        {
            Instantiate(
                projectile,
                transform.position,
                Quaternion.identity
            );
        }
    }


    // Nhận sát thương
    public void GetDamage(int damage)
    {
        health -= damage;

        if (health <= 0)
        {
            Destruction();
        }
        else
        {
            PlayHitEffect();
        }
    }


    void PlayHitEffect()
    {
        if (hitEffect != null)
        {
            Instantiate(
                hitEffect,
                transform.position,
                Quaternion.identity
            );
        }
    }


    // Va chạm Player
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        if (projectile != null &&
            projectile.GetComponent<Projectile>() != null)
        {
            Player.instance.GetDamage(
                projectile.GetComponent<Projectile>().damage
            );
        }
        else
        {
            Player.instance.GetDamage(1);
        }
    }


    // Khi chết
    void Destruction()
    {
        if (destructionVFX != null)
        {
            Instantiate(
                destructionVFX,
                transform.position,
                Quaternion.identity
            );
        }

        Destroy(gameObject);
    }
}
