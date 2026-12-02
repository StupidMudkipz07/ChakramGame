using UnityEngine;

public class EnemyChecker : MonoBehaviour
{
    [SerializeField] float damage = 1;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            HealthManager båt = collision.GetComponent<HealthManager>();
            båt.TakeDamage(damage);
        }
    }
}
