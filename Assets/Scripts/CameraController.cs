using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] Transform _target;
    [SerializeField] Vector3 _offset;
    [SerializeField, Min(0)] float _smoothing;

    [SerializeField] float AimLengthDifference;
    [SerializeField, Min(0)] float AimSmooting;


    [Header("References")]
    [SerializeField] InputHandler _inputHandler;

    PlayerInput _input;

    void Update()
    {
        _input = _inputHandler.GetPlayerInput();



    }

    //görs i lateUpdate så att alla objekt hinner röra på sig
    void LateUpdate()
    {
        Vector2 KÖTTIGASTEiNPUTEN = _input.AimDirection; //kanske ta bort normalized
        //Debug.Log(KÖTTIGASTEiNPUTEN);
        Vector3 TargetPositionBasedonKöttigInput = new(KÖTTIGASTEiNPUTEN.x * AimLengthDifference, KÖTTIGASTEiNPUTEN.y * AimLengthDifference, 0);
        Vector3 LerpedKöttigInput = Vector3.Lerp(transform.position, transform.position + TargetPositionBasedonKöttigInput, AimSmooting * Time.deltaTime);

        Vector3 targetPosition = _target.position;
        Vector3 newPosition = Vector3.Lerp(transform.position, targetPosition + _offset, _smoothing * Time.deltaTime);

        transform.position = newPosition ;
    }
}
