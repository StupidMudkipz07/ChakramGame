using System.Collections.Generic;
using UnityEngine;

public class TrajectoryController : MonoBehaviour
{
    const float DirectionEpsilon = 0.0001f;
    const float SurfaceOffset = 0.001f;

    LineRenderer lineRenderer;
    [SerializeField] InputHandler _inputHandler;
    PlayerInput _input;

    [SerializeField] float totalLineLength = 1f;
    [SerializeField] int maxBounces = 2;

    [SerializeField] Vector2 inputDirection;

    //doesnt work
    [SerializeField] LayerMask surfaceBounceLayer;

    List<Vector3> rayPoints = new List<Vector3>();

    void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.useWorldSpace = true;
    }

    void Start()
    {
        
    }

    void Update()
    {
        _input = _inputHandler.GetPlayerInput();
    }

    void FixedUpdate()
    {
        UpdateLineRenderer(transform.position, _input.AimDirection.normalized);
    }

    void UpdateLineRenderer(Vector2 start, Vector2 direction)
    {
        if (direction.sqrMagnitude < DirectionEpsilon)
        {
            lineRenderer.positionCount = 0;
            return;
        }

        BuildRayPath(start, direction.normalized);
        ApplyRayPathToLineRenderer();
    }

    void BuildRayPath(Vector2 start, Vector2 direction)
    {
        rayPoints.Clear();
        rayPoints.Add(start);

        Vector2 segmentOrigin = start;
        float traveledDistance = 0f;
        int bounceLimit = Mathf.Max(0, maxBounces);

        // There is one initial ray segment in addition to the allowed bounces.
        for (int i = 0; i <= bounceLimit; i++)
        {
            float offsetFromLastPoint = Vector2.Distance(rayPoints[rayPoints.Count - 1], segmentOrigin);
            float remainingLength = totalLineLength - traveledDistance - offsetFromLastPoint;
            if (remainingLength <= 0f)
            {
                break;
            }

            RaycastHit2D hit = GetClosestRaycastHit(origin: segmentOrigin, direction: direction,
                maxDistance: remainingLength);
            Vector2 endPoint = hit.collider != null
                ? hit.point
                : segmentOrigin + direction * remainingLength;

            rayPoints.Add(endPoint);
            Debug.DrawRay(segmentOrigin, endPoint - segmentOrigin,
                hit.collider != null ? Color.red : Color.green, 0.1f);

            if (hit.collider == null || i == bounceLimit)
            {
                break;
            }

            traveledDistance += Vector2.Distance(rayPoints[rayPoints.Count - 2], endPoint);
            direction = Vector2.Reflect(direction, hit.normal).normalized;

            // Start just beyond the surface to avoid immediately hitting it again.
            segmentOrigin = endPoint + direction * SurfaceOffset;
        }
    }

    void ApplyRayPathToLineRenderer()
    {
        lineRenderer.positionCount = rayPoints.Count;
        for (int i = 0; i < rayPoints.Count; i++)
        {
            lineRenderer.SetPosition(i, rayPoints[i]);
        }
    }

    RaycastHit2D GetClosestRaycastHit(Vector2 origin, Vector2 direction, float maxDistance)
    {
        RaycastHit2D closestHit = default;

        //gå igegom alla objekt som träffades av rayen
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
                //3 represents the "solid" player
                if (hit.collider.gameObject.layer == 3) closestHit = hit;
            }
        }

        return closestHit;
    }
}