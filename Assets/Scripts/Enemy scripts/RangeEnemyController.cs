using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

public class RangeEnemy : MonoBehaviour
{
    //strelzie
    [Header("Movement")][SerializeField] float moveSpeed = 10;
    [SerializeField] float gravity = 20;
    [SerializeField] float acceleration = 2;
    [SerializeField] float cameraActivateDistance = 1;

    [Header("Movement")] 
    [SerializeField]  float ShootCooldown;
    [SerializeField]  float shotSpeed;
    [SerializeField]  float shotCooldown;
    
    [Header("References")]
    [SerializeField] HealthManager healthManager;

    [SerializeField] Transform Target;
    [SerializeField] Rigidbody2D _rb;
    [SerializeField] CollisionChecker _groundCheck;
    [SerializeField] CollisionEvent _wallCollider;

    Camera _camera;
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

    IEnumerator WaitThenShoot()
    {
        yield return new WaitForSeconds(shotCooldown);
        //
        //Instantiate()
        
        yield return new WaitForSeconds(1);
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