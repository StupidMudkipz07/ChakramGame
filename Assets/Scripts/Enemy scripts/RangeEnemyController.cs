using UnityEngine;
using UnityEngine.InputSystem;

public class RangeEnemy : MonoBehaviour
{
    //strelzie
    [Header("Movement")]
    [SerializeField] float moveSpeed = 10;
    [SerializeField] float gravity = 20;
    [SerializeField] float acceleration = 2;
    [SerializeField] float cameraActivateDistance = 1;

    [Header("Shoot")]
    [SerializeField] float ShootCooldown;
    [SerializeField] float shotSpeed;
    [SerializeField] float shotCooldown;
    [SerializeField] float shotSpawnDistance;

    [Header("References")]
    [SerializeField] HealthManager healthManager;
    [SerializeField] GameObject BulletObject;
    [SerializeField] Transform Target;
    [SerializeField] Rigidbody2D _rb;
    [SerializeField] CollisionChecker _groundCheck;
    [SerializeField] CollisionEvent _wallCollider;
    [SerializeField] Animator animator;

    Camera _camera;
    public Vector2 velocity;
    float _direction = 1;
    bool activated;
    [SerializeField] Vector2 _aimDirection;

    void Start()
    {
        healthManager.OnDead.AddListener(Kill);
        //healthManager.
        _wallCollider.OnTouching.AddListener(OnTouchWall);

        _camera = Camera.main;
    }
    void Update()
    {
        if (Keyboard.current.tKey.wasPressedThisFrame)
        {
            SpawnBullet();
        }
    }

    void FixedUpdate()
    {


        if (activated)
        {
            StateCheck();
            ChangeVelocity();
            _aimDirection = ((Vector2)Target.position - (Vector2)transform.position).normalized;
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

    public void SpawnBullet()
    {
        var Bullet = Instantiate(
             original: BulletObject,
             position: transform.position + new Vector3(_aimDirection.x, _aimDirection.y, 0) * shotSpawnDistance,
             rotation: Quaternion.Euler(_aimDirection.x, _aimDirection.y, 0)
          );
        BulletController slop = Bullet.GetComponent<BulletController>();
        slop.Speed = shotSpeed;
    }

    void Grounded()
    {
        velocity.y = 0;
    }

    void Airborne()
    {
        velocity.x *= 0.1f * Time.fixedDeltaTime;
        velocity.y -= gravity * Time.fixedDeltaTime;
    }

    void Kill()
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

        if ((screenPosition.x < 0 + cameraActivateDistance) || (screenPosition.x > _camera.pixelWidth - cameraActivateDistance) || (screenPosition.y < 0 + cameraActivateDistance) || (screenPosition.y > _camera.pixelHeight - cameraActivateDistance))
        {
            //Debug.Log("utanför skärmen");
        }
        else activated = true;
    }

}