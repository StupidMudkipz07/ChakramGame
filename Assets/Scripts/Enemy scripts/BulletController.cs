using UnityEngine;

public class BulletController : MonoBehaviour
{
    public float Speed;
    void Start()
    {
        GetComponent<Rigidbody2D>().AddForce(new Vector2(transform.rotation.x, transform.rotation.y) * Speed);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        Destroy(gameObject);
    }
}
