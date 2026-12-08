using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class TrajectoryController : MonoBehaviour
{
    const float DirectionEpsilon = 0.0001f;
    const float SurfaceOffset = 0.001f;

    LineRenderer lineRenderer;

    [Header("Raycast")]
    [FormerlySerializedAs("raycastCheckLength")]
    [SerializeField] float totalLineLength = 1f;
    [SerializeField] int maxBounces = 2;
    [SerializeField] Vector2 inputDirection;

    List<Vector3> rayPoints = new List<Vector3>();

    void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = 2;
        lineRenderer.useWorldSpace = true;
    }

    void Start()
    {
        Debug.Log("Left ray: " + GetRaycastVector(transform.position, Vector2.left));
        Debug.Log("Up ray: " + GetRaycastVector(transform.position, Vector2.up));
        Debug.Log("Right ray: " + GetRaycastVector(transform.position, Vector2.right));
    }

    void FixedUpdate()
    {
        UpdateLineRenderer(transform.position, inputDirection);
    }

    void UpdateLineRenderer(Vector2 start, Vector2 direction)
    {
        //strunta i det om värdet är för litet
        if (direction.sqrMagnitude < DirectionEpsilon)
        {
            lineRenderer.positionCount = 0;
            return;
        }

        direction.Normalize();
        rayPoints.Clear();
        rayPoints.Add(start);

        Vector2 segmentOrigin = start;
        float traveledDistance = 0f;
        int bounceLimit = Mathf.Max(0, maxBounces);

        // There is one initial ray segment in addition to the allowed bounces.
        for (int bounceIndex = 0; bounceIndex <= bounceLimit; bounceIndex++)
        {
            float offsetFromLastPoint = Vector2.Distance(rayPoints[rayPoints.Count - 1], segmentOrigin);
            float remainingLength = totalLineLength - traveledDistance - offsetFromLastPoint;
            if (remainingLength <= 0f)
            {
                break;
            }

            RaycastHit2D hit = GetClosestRaycastHit(segmentOrigin, direction, remainingLength);
            Vector2 endPoint = hit.collider != null
                ? hit.point
                : segmentOrigin + direction * remainingLength;

            rayPoints.Add(endPoint);
            Debug.DrawRay(segmentOrigin, endPoint - segmentOrigin,
                hit.collider != null ? Color.red : Color.green, 0.1f);

            if (hit.collider == null || bounceIndex == bounceLimit)
            {
                break;
            }

            traveledDistance += Vector2.Distance(rayPoints[rayPoints.Count - 2], endPoint);
            direction = Vector2.Reflect(direction, hit.normal).normalized;

            // Start just beyond the surface to avoid immediately hitting it again.
            segmentOrigin = endPoint + direction * SurfaceOffset;
        }

        lineRenderer.positionCount = rayPoints.Count;
        for (int pointIndex = 0; pointIndex < rayPoints.Count; pointIndex++)
        {
            lineRenderer.SetPosition(pointIndex, rayPoints[pointIndex]);
        }
    }

    Vector2 GetRaycastVector(Vector2 startPosition, Vector2 direction)
    {
        if (direction.sqrMagnitude < DirectionEpsilon)
        {
            return Vector2.zero;
        }

        direction.Normalize();
        RaycastHit2D hit = GetClosestRaycastHit(startPosition, direction, totalLineLength);
        Vector2 endPoint = hit.collider != null
            ? hit.point
            : startPosition + direction * totalLineLength;
        Vector2 rayVector = endPoint - startPosition;

        Debug.DrawRay(startPosition, rayVector,
            hit.collider != null ? Color.red : Color.green, 0.1f);

        return rayVector;
    }

    RaycastHit2D GetClosestRaycastHit(Vector2 origin, Vector2 direction, float maxDistance)
    {
        RaycastHit2D closestHit = default;

        foreach (RaycastHit2D hit in Physics2D.RaycastAll(origin, direction, maxDistance))
        {
            if (hit.collider == null
                || hit.collider.transform.root == transform.root
                || hit.distance <= DirectionEpsilon)
            {
                continue;
            }

            if (closestHit.collider == null || hit.distance < closestHit.distance)
            {
                closestHit = hit;
            }
        }

        return closestHit;
    }
}
