using UnityEngine;
using UnityEngine.Serialization;

public class EnemyComtroller : MonoBehaviour
{
    [Header("Stats")] [SerializeField] float moveSpeed = 10;
    [SerializeField] float gravity = 10;

    [Header("References")] [SerializeField]
    HealthManager healthManager;

    [SerializeField] Transform Target;
    [SerializeField] Rigidbody2D _rb;
    [SerializeField] CollisionChecker _groundCheck;
    [SerializeField] CollisionEvent _wallCollider;

    [SerializeField]public Vector2 velocity;
    float _direction = 1;

    void Start()
    {
        healthManager.OnDead.AddListener(Kill);
        //healthManager.
        _wallCollider.OnTouching.AddListener(OnTouchWall);
    }

    void FixedUpdate()
    {
        StateCheck();


        ChangeVelocity();
    }

    void OnTouchWall()
    {
        _direction*= -1f;
        ChangeVelocity();
    }

    void Grounded()
    {
        velocity = new(moveSpeed * _direction, 0);
    }

    void Airborne()
    {
        velocity.x *= 0.5f * Time.fixedDeltaTime;
        velocity.y -= gravity * Time.fixedDeltaTime;
    }

    public void Kill()
    {
        Destroy(gameObject);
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
}