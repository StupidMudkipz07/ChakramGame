using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

public class HuskController : MonoBehaviour
{
    [Header("Stats")] [SerializeField] float moveSpeed = 10;
    [SerializeField] float gravity = 10;
    [SerializeField] float acceleration = 2;
    [SerializeField] float cameraActivateDistance = 1;
    [SerializeField] float HitStop = 0.07f;
    [SerializeField] float Health = 1;

    [Header("References")] [SerializeField]
    HealthManager healthManager;

    [SerializeField] Transform Target;
    [SerializeField] Rigidbody2D _rb;
    [SerializeField] CollisionChecker _groundCheck;
    [SerializeField] CollisionEvent _wallCollider;
    [SerializeField] SpriteRenderer _renderer;

    Camera _camera;
    public Vector2 velocity;
    float _direction = 1;
    bool activated;

    void Awake()
    {
        healthManager.maxHealth = Health;
    }

    void Start()
    {
        healthManager.OnDead.AddListener(Kill);
        healthManager.OnTakeDamage.AddListener(OnTakeDamage);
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
            Check();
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
       
        
        if (velocity.x > 0) _renderer.flipX = true;
        else _renderer.flipX = false;
        
        velocity.y = 0;
    }

    void Airborne()
    {
        velocity.x *= 0.1f * Time.fixedDeltaTime;
        velocity.y -= gravity * Time.fixedDeltaTime;
    }

    void Kill()
    {
        TimeManager.StartHitStop(HitStop);
        Destroy(gameObject);
    }

    void OnTakeDamage()
    {
        TimeManager.StartHitStop(HitStop);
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

        if ((screenPosition.x < 0 + cameraActivateDistance) ||
            (screenPosition.x > _camera.pixelWidth - cameraActivateDistance) ||
            (screenPosition.y < 0 + cameraActivateDistance) ||
            (screenPosition.y > _camera.pixelHeight - cameraActivateDistance))
        {
            //Debug.Log("utanför skärmen");
        }
        else activated = true;
    }
}