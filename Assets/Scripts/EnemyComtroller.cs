using UnityEngine;

public class EnemyComtroller : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] float moveSpeed = 10;
    [SerializeField] float gravity = 10;

    [Header("References")]
    [SerializeField] HealthManager healthManager;
    [SerializeField] Transform Target;
    [SerializeField] Rigidbody2D _rb;
    [SerializeField] CollisionChecker _groundCheck;
    //[SerializeField] CollisionChecker _checkForGroundCollider;

    public Vector2 velocity;

    void Start()
    {

    }

    void FixedUpdate()
    {
        StateCheck();

        ChangeVelocity();
    }

    void Grounded()
    {
        velocity = new(moveSpeed, 0);
    }

    void Airborne()
    {
        velocity.x *= 0.5f * Time.fixedDeltaTime;
        velocity.y -= gravity * Time.fixedDeltaTime;
    }

    public void Kill()
    {
        Destroy(this);
    }

    void StateCheck()
    {
        //grounded
        if (_groundCheck.IsTouching)
        {
            Grounded();
        }
        //airborne
        else
        {
            Airborne();
        }
    }

    void ChangeVelocity()
    {
        _rb.linearVelocity = velocity;
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "Chakram")
        {
            healthManager.TakeDamage(1);
            Debug.Log("hej jag heter sloppig");
        }
    }
}
