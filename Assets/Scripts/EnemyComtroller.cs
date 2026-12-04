using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

public class EnemyComtroller : MonoBehaviour
{
    [Header("Stats")][SerializeField] float moveSpeed = 10;
    [SerializeField] float gravity = 10;
    [SerializeField] float acceleration = 2;
    [SerializeField] float cameraActivateDistance = 1;

    [Header("References")]
    [SerializeField]
    HealthManager healthManager;
    [SerializeField] Camera _camera;
    [SerializeField] AudioSource slop;

    [SerializeField] Transform Target;
    [SerializeField] Rigidbody2D _rb;
    [SerializeField] CollisionChecker _groundCheck;
    [SerializeField] CollisionEvent _wallCollider;

    public Vector2 velocity;
    float _direction = 1;
    bool activated;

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

        velocity.y = 0;
    }

    void Airborne()
    {
        velocity.x *= 0.1f * Time.fixedDeltaTime;
        velocity.y -= gravity * Time.fixedDeltaTime;
    }

   void Kill()
    {
        HejJagHeterStatisk.PlaySlop.Invoke();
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

        if ((screenPosition.x < 0 + cameraActivateDistance) || (screenPosition.x > _camera.pixelWidth - cameraActivateDistance) || (screenPosition.y < 0 + cameraActivateDistance) || (screenPosition.y > _camera.pixelHeight - cameraActivateDistance))
        {
            //Debug.Log("utanför skärmen");
        }
        else activated = true;
    }

}