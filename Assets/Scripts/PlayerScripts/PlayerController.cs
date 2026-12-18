using System;
using System.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Events;

public enum PlayerState
{
    grounded,
    dashing,
    airborne,
    walled,
    stunned
}

public class PlayerController : MonoBehaviour
{
    #region stats

    [Header("Move")]
    [SerializeField] float health = 5;
    [SerializeField] float groundedMoveSpeed = 10;
    [SerializeField] float groundedAcceleration = 400;
    [SerializeField] float aerialMoveSpeed = 9;
    [SerializeField] float aerialAcceleration = 180;

    [Header("Jump")]
    [SerializeField] float gravity = 50;
    [SerializeField] float jumpForce = 16;
    [SerializeField] float minimalJumpForce = 6;
    [SerializeField] float jumpBufferInSeconds = 0.19f;
    [SerializeField] float hangTimeInSeconds = 0.05f;
    [SerializeField] float hangTimeGravity = -4;
    [SerializeField] float roofSpeedSet = -0;
    [SerializeField] float coyoteTime = 0.1f;
    [SerializeField] float terminalVelocity = 27f;

    [Header("Dash")]
    [SerializeField] float dashSpeed = 27;
    [SerializeField] float dashDuration = 0.2f;
    [SerializeField] float dashCooldown = 0.1f;

    [Header("Wall")]
    [SerializeField] float wallSlideSpeed = 20;
    [SerializeField] float wallJumpHeight = 20;
    [SerializeField] float wallJumpSpeed = 50;
    [SerializeField] float wallGrabSpeedDecreaseMultiplier = 1;

    [Header("Chakram")]
    [SerializeField] float ChakramThrowSpeed;

    [Header("Aim")]
    [SerializeField] float AimSlowdownTargetTime = 0.1f;
    [SerializeField] float AimSlowdownAmount = 0.5f;
    [SerializeField] float AimSpeedupAmount = 0.3f;
    [SerializeField] float AimJuiceCostPerSecond = 2f;
    [SerializeField] float JuiceGainedPerSecond = 1f;

    [Header("Juice")]
    [SerializeField] float JuicePerKill = 7;
    [SerializeField] public float maxJuice = 100;
    [SerializeField] float recallCost = 50;

    [Header("Stun")]
    [SerializeField] Vector2 stunVelocity;
    [SerializeField] float stunTime;
    [SerializeField] float HitStop = 0.2f;
    [SerializeField] float invincibilityTime = 0.2f;

    [Header("References")]
    [SerializeField] Rigidbody2D _rb;
    [SerializeField] public Transform respawn;
    [SerializeField] CollisionEvent _groundCheck;
    [SerializeField] CollisionEvent _roofCheck;
    [SerializeField] CollisionEvent _leftWallCheck;
    [SerializeField] CollisionEvent _rightWallCheck;
    [SerializeField] HealthManager _healthManager;
    [SerializeField] InputHandler _inputHandler;
    [SerializeField] ChakramController chakram;
    [SerializeField] GameObject Trajectory;
    [SerializeField] GameObject arrow;

    [Header("Debug stats")]
    [SerializeField] float _juice;
    [SerializeField] Vector2 _facingDirection;
    [SerializeField] PlayerInput _input;
    float _jumpBufferTime;
    float _hangTimer;
    bool _hasJumped;
    Vector2 _dashDirection;
    float _dashCooldown;
    bool _availableDash = false;
    bool _isDashing;
    bool _isWallSliding;
    float _coyoteTimer;
    bool _isStunned = false;
    bool _holdingAimButton = false;


    //velocity
    public Vector2 velocity;
    public Vector2 AimingDirection;

    public PlayerState State
    {
        get
        {
            if (_isStunned)
            {
                return PlayerState.stunned;
            }
            else if (_isDashing)
            {
                return PlayerState.dashing;
            }
            else if (_groundCheck.IsTouching)
            {
                return PlayerState.grounded;
            }

            else if (_isWallSliding)
            {
                return PlayerState.walled;
            }
            else
            {
                return PlayerState.airborne;
            }
        }
        set { Debug.Log("cant change the player state outside the player class"); }
    }

    public float Juice
    {
        get { return _juice; }
        set { _juice += JuicePerKill; }
    }

    public Vector2 FacingDirection
    {
        get { return _facingDirection; }
        set { Debug.Log("cant change facing direction outside the player class"); }
    }

    [Header("Player Events")]
    public UnityEvent OnJump;
    public UnityEvent OnWallJump;
    public UnityEvent OnDash;
    public UnityEvent OnEndDash;
    public UnityEvent OnThrow;
    public UnityEvent OnTouchingGround;
    public UnityEvent OnGrabbingWall;
    public UnityEvent OnLeavingWall;
    public UnityEvent OnBonkinghead;
    public UnityEvent OnStun;
    public UnityEvent OnEndStun;
    public UnityEvent OnEndSlowdown;

    [Header("Continious Events")]
    public UnityEvent ContiniousWalk;
    public UnityEvent ContiniousIdle;
    public UnityEvent ContiniousLookUp;
    public UnityEvent ContiniousCrouch;
    public UnityEvent ContinousRising;
    public UnityEvent ContiniousFalling;
    public UnityEvent ContiniousWallSlide;
    public UnityEvent ContiniousAim;
    public UnityEvent ContiniousSlowdown;

    public void Kill()
    {
        transform.position = respawn.position;
        _healthManager.currentHealth = health;
    }

    public void StunPlayer()
    {
        TimeManager.StartHitStop(HitStop);
        //Debug.Log("Hej jag träffade spelaremn");
        StartCoroutine(DuringStun(stunTime));
    }

    void Awake()
    {
        _leftWallCheck.OnTouching.AddListener(OnTouchingWall);
        _rightWallCheck.OnTouching.AddListener(OnTouchingWall);
        _leftWallCheck.OnLeaving.AddListener(OnLeavingWall.Invoke);
        _rightWallCheck.OnLeaving.AddListener(OnLeavingWall.Invoke);

        _groundCheck.OnTouching.AddListener(OnGroundTouch);
        _roofCheck.OnTouching.AddListener(OnTouchingRoof);

        _healthManager.OnTakeDamage.AddListener(StunPlayer);
        _healthManager.OnDead.AddListener(Kill);

        _healthManager.maxHealth = health;
        _healthManager.currentHealth = health;

        Juice = maxJuice;
    }

    #endregion

    // Catch input in the input update loop
    void Update()
    {
        //Debug.Log(_healthManager.currentHealth);

        _input = _inputHandler.GetPlayerInput();

        _holdingAimButton = _input.AimButton;

        if (_input.JumpPressed)
        {
            _jumpBufferTime = jumpBufferInSeconds;
        }

        if (!_isStunned)
        {
            if (_input.DashPressed && _dashCooldown <= 0 && _availableDash && !_holdingAimButton)
            {
                StartCoroutine(Dash());
                _availableDash = false;
            }

            AimCheck();

            CheckAimAndThrowRecall();
        }
    }

    //physics here
    void FixedUpdate()
    {
        UpdateValues();

        //player is actionable
        if (!_isDashing && !_isStunned)
        {
            ActionableStateCheck();
        }

        ChangeVelocity();
    }

    #region Throw

    void CheckAimAndThrowRecall()
    {
        //aiming
        if (_holdingAimButton)
        {
            AimingDirection = _input.AimDirection + _input.Move;
        }
        else if (_input.AimDirection.sqrMagnitude > 0)
        {
            AimingDirection = _input.AimDirection;
        }
        else if (_input.Move.sqrMagnitude > 0)
        {
            AimingDirection = _input.Move;
        }
        else
        {
            AimingDirection = FacingDirection;
        }

        //throwing
        if (_input.Throw && chakram.IsConnectedToTarget && !_isDashing)
        {
            chakram.Throw(AimingDirection.normalized * ChakramThrowSpeed);
            OnThrow.Invoke();
        }
        //recall
        else if (!chakram.IsConnectedToTarget && _input.RecallPressed && Juice >= recallCost)
        {
            _juice -= recallCost;
            chakram.RecallChakram();
        }
    }


    #endregion

    #region Movement

    void MoveHorizontally(float moveSpeed, float acceleration)
    {
        float direction;

        float angle = Mathf.Atan2(_input.Move.y, _input.Move.x) * Mathf.Rad2Deg;

        if (_input.Move.sqrMagnitude < 0.01f) direction = 0;
        else if (angle <= 70 && angle >= -70) direction = 1;
        else if (angle >= 110 || angle <= -110) direction = -1;
        else direction = 0;

        if (_holdingAimButton)
        {
            //Maintains momentum in the air
            if (!_groundCheck.IsTouching && !_isWallSliding && math.abs(velocity.x) > 0) direction = FacingDirection.x;
            else direction = 0;
        }

        velocity.x = Mathf.MoveTowards(velocity.x, direction * moveSpeed, acceleration * Time.fixedDeltaTime);
    }

    void Grounded()
    {
        MoveHorizontally(groundedMoveSpeed, groundedAcceleration);

        velocity.y = 0;
        _coyoteTimer = coyoteTime;
        _availableDash = true;

        if (Math.Abs(velocity.x) > 0)
        {
            ContiniousWalk.Invoke();
            _facingDirection = velocity.normalized;
        }

        /*else if (_input.Move.y > 0)
        {
            ContiniousLookUp.Invoke();
        }
        else if (_input.Move.y < 0)
        {
            ContiniousCrouch.Invoke();
        }*/
        else
        {
            ContiniousIdle.Invoke();
        }

        JumpCheck();
    }

    void WallSlide()
    {
        //Horiztonal velocity
        MoveHorizontally(aerialMoveSpeed, aerialAcceleration);
        ContiniousWallSlide.Invoke();
        _facingDirection = -GetWallDirection();
        _availableDash = true;

        WallSlideCheck();

        //if the player is moving up normal gravity is applied, otherwise apply wallgravity
        var actualGravity = velocity.y > 0 ? gravity : wallSlideSpeed;
        velocity.y -= actualGravity * Time.fixedDeltaTime;

        WallJumpCheck();
    }

    void Airborne()
    {
        //for all airborne states
        {
            MoveHorizontally(aerialMoveSpeed, aerialAcceleration);

            if (Math.Abs(_input.Move.x) > 0)
            {
                _facingDirection = new(velocity.normalized.x, 0);
            }

            //gör coyote time möjligt
            if (_coyoteTimer > 0)
            {
                JumpCheck();
            }

            WallSlideCheck();
        }

        //rising state
        if (_rb.linearVelocity.y > 0)
        {
            ContinousRising.Invoke();
            //allows you to cut your jump short if you realease the jumpbutton
            if (!_input.JumpHeld)
            {
                velocity.y = MathF.Min(minimalJumpForce, velocity.y);
                //cuts the hangtime so that the player starts falling immedieatly
                _hasJumped = false;
            }
        }
        //falling state
        //the player is at the peak of its jump or is falling
        else
        {
            ContiniousFalling.Invoke();
            if (_hasJumped)
            {
                StartHangTime();
            }
        }

        //applies gravity applies gravity if you havent reached the terminalvelocity
        if (velocity.y > -terminalVelocity)
        {
            var actualGravity = _hangTimer <= 0 ? gravity : hangTimeGravity;
            velocity.y -= actualGravity * Time.fixedDeltaTime;
        }
    }

    void OnGroundTouch()
    {
        //okkkkkk köttig
        _hasJumped = false;
        OnTouchingGround.Invoke();
    }

    void ExecuteJump()
    {
        _jumpBufferTime = 0;
        velocity.y = jumpForce;
        _hasJumped = true;
        _coyoteTimer = 0;

        OnJump.Invoke();
    }

    void ExecuteWallJump()
    {
        _jumpBufferTime = 0;
        velocity.y = wallJumpHeight;
        _hasJumped = true;
        //launches you out of the wall
        velocity.x = wallJumpSpeed * -GetWallDirection().x;

        //_facingDirection.x = velocity.x;

        OnWallJump.Invoke();
    }

    void JumpCheck()
    {
        //jump if there is buffertime left
        if (_jumpBufferTime > 0)
        {
            ExecuteJump();
        }
    }

    void WallJumpCheck()
    {
        //jump if there is buffertime left
        if (_jumpBufferTime > 0)
        {
            ExecuteWallJump();
        }
    }

    void StartHangTime()
    {
        //Debug.Log("hangtime");
        _hangTimer = hangTimeInSeconds;
        _hasJumped = false;
    }

    void OnTouchingRoof()
    {
        velocity.y = roofSpeedSet;
        OnBonkinghead.Invoke();
    }

    IEnumerator Dash()
    {
        //before dash
        if (_input.Move == Vector2.zero) _dashDirection = FacingDirection;
        else _dashDirection = KättarMath.SnapToEightDirections(_input.Move);

        velocity = _dashDirection.normalized * dashSpeed;
        _isDashing = true;
        _dashCooldown = dashCooldown + dashDuration;
        _hasJumped = false; //stänger av hangtime, kanske kan vara true

        OnDash.Invoke();

        _facingDirection = velocity.normalized;

        yield return new WaitForSeconds(dashDuration);

        //after dash
        velocity = Vector2.zero;
        _isDashing = false;

        StartHangTime();
        OnEndDash.Invoke();
    }

    IEnumerator DuringStun(float duration)
    {
        _isStunned = true;
        OnStun.Invoke();
        _healthManager.Invincible = true;

        //calculate stun velocity
        velocity = stunVelocity * new Vector2(FacingDirection.x, 1f);
        yield return new WaitForSeconds(duration);

        StartCoroutine(InvincibilityTime());
        OnEndStun.Invoke();
        _isStunned = false;
        _availableDash = true;
    }

    IEnumerator InvincibilityTime()
    {
        yield return new WaitForSeconds(invincibilityTime);

        _healthManager.Invincible = false;
    }

    Vector2 GetWallDirection()
    {
        //maybe fix edge case where to you collide with both colliders at the same time
        if (_leftWallCheck.IsTouching)
        {
            //Debug.Log("touching left wall");
            return Vector2.left;
        }
        else if (_rightWallCheck.IsTouching)
        {
            //Debug.Log("touching right wall");
            return Vector2.right;
        }

        return Vector2.zero;
    }

    void WallSlideCheck()
    {
        //player is in the air and touching a wall
        if (GetWallDirection().x != 0)
        {
            _isWallSliding = true;
        }
        else
        {
            _isWallSliding = false;
        }
    }

    void OnTouchingWall()
    {
        //moving down and not dashing
        if (velocity.y < 0 && !_isDashing)
        {
            //negates one tick of grtavity times the multiplier
            velocity.y = wallSlideSpeed * Time.fixedDeltaTime * wallGrabSpeedDecreaseMultiplier;

            //_dashCooldown = 0;
            OnGrabbingWall.Invoke();
        }
    }

    void AimCheck()
    {
        //this function should only be called when the player is actionable
        if (_holdingAimButton && Juice > 0)
        {
            Trajectory.gameObject.SetActive(true);
            TimeManager.LerpTimeScale(targetSlowdown: AimSlowdownTargetTime, lerpAmount: AimSlowdownAmount);
            arrow.gameObject.SetActive(false);
            _juice -= AimJuiceCostPerSecond * Time.fixedDeltaTime;
            ContiniousSlowdown.Invoke();
        }
        else
        {
            OnEndSlowdown.Invoke();
        }
        if (_holdingAimButton)
        {
            Trajectory.gameObject.SetActive(true);
            arrow.gameObject.SetActive(false);
            TimeManager.LerpTimeScale(targetSlowdown: 1, lerpAmount: AimSpeedupAmount);
            ContiniousAim.Invoke();
        }
        else
        {
            Trajectory.gameObject.SetActive(false);
            TimeManager.LerpTimeScale(targetSlowdown: 1, lerpAmount: AimSpeedupAmount);
            arrow.gameObject.SetActive(true);
            if (_juice < 100) _juice += JuiceGainedPerSecond * Time.fixedDeltaTime;
        }
    }

    void ActionableStateCheck()
    {
        //grounded
        if (_groundCheck.IsTouching)
        {
            Grounded();
        }
        //wall Sliding
        else if (_isWallSliding)
        {
            WallSlide();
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

    void UpdateValues()
    {
        _jumpBufferTime = MathF.Max(_jumpBufferTime - Time.fixedDeltaTime, 0);
        _hangTimer = MathF.Max(_hangTimer - Time.fixedDeltaTime, 0);
        _dashCooldown = MathF.Max(_dashCooldown - Time.fixedDeltaTime, 0);
        _coyoteTimer = MathF.Max(_coyoteTimer - Time.fixedDeltaTime, 0);
    }

    #endregion
}