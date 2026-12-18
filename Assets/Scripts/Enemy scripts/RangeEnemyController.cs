using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEditor.Experimental.GraphView;
using System;

public class RangeEnemyController : MonoBehaviour
{
    //strelzie
    [Header("Movement")]
    [SerializeField] float gravity = 20;
    [SerializeField] float cameraActivateDistance = 1;
    [SerializeField] float hitStop;
    [SerializeField] float bloodEmissision;

    [Header("Shoot")]
    [SerializeField] float shotSpeed;
    [SerializeField] float shotCooldown;
    [SerializeField] float shotSpawnDistance;
    [SerializeField] float shootDelay = 3f;

    [Header("References")]
    [SerializeField] HealthManager healthManager;
    [SerializeField] GameObject BulletObject;
    [SerializeField] Transform Target;
    [SerializeField] Rigidbody2D _rb;
    [SerializeField] CollisionChecker _groundCheck;
    [SerializeField] CollisionEvent _wallCollider;
    [SerializeField] Animator animator;
    [SerializeField] SpriteRenderer _renderer;
    AudioSource audioSource;
    [SerializeField] ParticleSystem blood;

    Camera _camera;
    public Vector2 velocity;
    float _direction = 1;
    bool activated;
    Coroutine _shootingCoroutine;
    [SerializeField] Vector2 _aimDirection;

    void Start()
    {
        healthManager.OnDead.AddListener(Kill);
        healthManager.OnTakeDamage.AddListener(OnDamage);
        _wallCollider.OnTouching.AddListener(OnTouchWall);

        audioSource = GetComponent<AudioSource>();

        _camera = Camera.main;
    }

    void Update()
    {
        // if (Keyboard.current.tKey.wasPressedThisFrame)
        // {
        //     SpawnBullet();
        // }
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
             //position: transform.position + new Vector3(_aimDirection.x, _aimDirection.y, 0) * shotSpawnDistance,
             position: transform.position + new Vector3(_direction * shotSpawnDistance, 0, 0),
             //  rotation: Quaternion.Euler(_aimDirection.x, _aimDirection.y, 0)
             rotation: Quaternion.Euler(_direction, 0, 0)
          );
        BulletController slop = Bullet.GetComponent<BulletController>();
        slop.Speed = shotSpeed;
        audioSource.Play();
    }

    void Grounded()
    {
        velocity.y = 0;

        if (Target.position.x > transform.position.x)
        {
            _direction = 1;
            _renderer.flipX = true;
        }
        else
        {
            _direction = -1;
            _renderer.flipX = false;
        }

        if (_shootingCoroutine == null)
        {
            _shootingCoroutine = StartCoroutine(StartShootingAfterDelay());
        }
    }

    void Airborne()
    {
        if (_shootingCoroutine != null)
        {
            StopCoroutine(_shootingCoroutine);
            _shootingCoroutine = null;
        }
        velocity.x *= 0.1f * Time.fixedDeltaTime;
        velocity.y -= gravity * Time.fixedDeltaTime;
    }

    IEnumerator StartShootingAfterDelay()
    {
        yield return new WaitForSeconds(shootDelay);
        animator.SetTrigger("StartShooting");
        _shootingCoroutine = null;
    }

    void Kill()
    {
        blood.Play();
        Destroy(gameObject);
    }

    void OnDamage()
    {
        blood.Play();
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