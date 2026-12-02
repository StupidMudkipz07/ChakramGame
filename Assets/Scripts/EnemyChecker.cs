using UnityEngine;

public class EnemyChecker : MonoBehaviour
{
    [SerializeField] float damage = 1;

    void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log(collision.gameObject.tag);
        if (collision.gameObject.tag == "Enemy")
        {
            HealthManager båt = collision.GetComponent<HealthManager>();
            båt.TakeDamage(damage);
            Debug.Log("damgage: " + damage);
        }
    }
}
