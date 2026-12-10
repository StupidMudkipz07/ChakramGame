using UnityEngine;

public class DamageChecker : MonoBehaviour
{
    [SerializeField] float damage = 1;
    [SerializeField] string TagToLookFor;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(TagToLookFor))
        {
            HealthManager båt = collision.GetComponent<HealthManager>();
            båt.TakeDamage(damage);
        }
    }
}
