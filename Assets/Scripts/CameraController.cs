using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] Transform _target;
    [SerializeField] Vector3 _offset;
    [SerializeField] float _smoothing;
    [SerializeField] float AimLengthDifference;

    [Header("References")]
    [SerializeField] InputHandler _inputHandler;

    PlayerInput _input;

    void Update()
    {
        _input = _inputHandler.GetPlayerInput();
    }

    void FixedUpdate()
    {
        Vector2 KÖTTIGASTEiNPUTEN = _input.AimDirection; //kanske ta bort normalized
        Vector3 KöttigInput = new(KÖTTIGASTEiNPUTEN.x * AimLengthDifference,KÖTTIGASTEiNPUTEN.y * AimLengthDifference, 0);

        Vector3 targetPosition = _target.position + KöttigInput;
        Vector3 newPosition = Vector3.Lerp(transform.position, targetPosition + _offset, _smoothing * Time.deltaTime);
        transform.position = newPosition;
    }
}
