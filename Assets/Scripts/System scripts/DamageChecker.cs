using UnityEngine;
using UnityEngine.Events;

public class DamageChecker : MonoBehaviour
{
    [SerializeField] float damage = 1;
    [SerializeField] string TagToLookFor;
    [SerializeField] public UnityEvent OnHit;

    void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag(TagToLookFor))
        {
            HealthManager båt = collision.GetComponent<HealthManager>();
            båt.TakeDamage(damage);
            OnHit.Invoke();
        }
    }
}
