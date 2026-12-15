using UnityEngine;


public class ArrowController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] PlayerController player;

    void LateUpdate()
    {
        Vector2 direction = player.AimingDirection.sqrMagnitude > 0.01f ? player.AimingDirection : player.FacingDirection;

        direction.Normalize();
        // vector2 to degrees                                                      matte sloppet
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        //float angle = Mathf.Atan2(player.velocity.y, player.velocity.x) * Mathf.Rad2Deg;

        // make the angle into quaternion
        var rotation = Quaternion.Euler(0, 0, angle);
        transform.rotation = rotation;
    }
}