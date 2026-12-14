using UnityEngine;

static class KättarMath
{
    public static Vector2 SnapToEightDirections(Vector2 direction)
    {
        float magnitude = direction.magnitude;

        //ok köttif edge case
        if (magnitude <= Mathf.Epsilon)
        {
            return Vector2.zero;
        }

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        if (angle < 0f)
        {
            angle += 360f;
        }

        int directionIndex = Mathf.RoundToInt(angle / 45f) % 8;

        Vector2 snappedDirection;
        switch (directionIndex)
        {
            case 0:
                snappedDirection = Vector2.right;
                break;
            case 1:
                snappedDirection = new Vector2(1f, 1f).normalized;
                break;
            case 2:
                snappedDirection = Vector2.up;
                break;
            case 3:
                snappedDirection = new Vector2(-1f, 1f).normalized;
                break;
            case 4:
                snappedDirection = Vector2.left;
                break;
            case 5:
                snappedDirection = new Vector2(-1f, -1f).normalized;
                break;
            case 6:
                snappedDirection = Vector2.down;
                break;
            default:
                snappedDirection = new Vector2(1f, -1f).normalized;
                break;
        }

        return snappedDirection * magnitude;
    }
}