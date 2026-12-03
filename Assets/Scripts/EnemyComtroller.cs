using UnityEngine;
using UnityEngine.Serialization;

public class EnemyComtroller : MonoBehaviour
{
    [Header("Stats")][SerializeField] float moveSpeed = 10;
    [SerializeField] float gravity = 10;
    [SerializeField] float acceleration = 2;

    [Header("References")]
    [SerializeField]
    HealthManager healthManager;
    [SerializeField] Camera _camera;

    [SerializeField] Transform Target;
    [SerializeField] Rigidbody2D _rb;
    [SerializeField] CollisionChecker _groundCheck;
    [SerializeField] CollisionEvent _wallCollider;

    [SerializeField] public Vector2 velocity;
    float _direction = 1;
    [SerializeField] bool activated;


    void Start()
    {
        healthManager.OnDead.AddListener(Kill);
        //healthManager.
        _wallCollider.OnTouching.AddListener(OnTouchWall);

        _camera = Camera.main;
    }

    void FixedUpdate()
    {
        if (activated)
        {
            StateCheck();
            ChangeVelocity();
        }
        else
        {

        }
    }

    void OnTouchWall()
    {
        _direction *= -1f;
        ChangeVelocity();
    }

    void Grounded()
    {
        float targetDirection;

        if (Target.position.x < transform.position.x) targetDirection = -1;
        else targetDirection = 1;

        velocity.x = Mathf.MoveTowards(velocity.x, moveSpeed * targetDirection, acceleration * Time.fixedDeltaTime);

        velocity.y = 0;
    }

    void Airborne()
    {
        velocity.x *= 0.1f * Time.fixedDeltaTime;
        velocity.y -= gravity * Time.fixedDeltaTime;
    }

    public void Kill()
    {
        Destroy(gameObject);
    }

    void StateCheck()
    {
        if (_groundCheck.IsTouching)
        {
            Grounded();
        }
        else
        {
            Airborne();
        }
    }

    void ChangeVelocity()
    {
        _rb.linearVelocity = velocity;
    }

    void Check()
    {
        Vector2 screenPosition = _camera.WorldToScreenPoint(transform.position);

        if ((screenPosition.x < 0) || (screenPosition.x > _camera.pixelWidth))
        {
            
        }

        if ((screenPosition.y < 0) || (screenPosition.y > _camera.pixelHeight))
        {

        }
    }

}