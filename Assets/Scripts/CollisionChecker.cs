using UnityEngine;

public class CollisionChecker : MonoBehaviour
{
    [HideInInspector] public bool IsTouching;

    [SerializeField] protected LayerMask targetLayer;

    TagHandle collidingTag;

    public TagHandle GetCollidingTag()
    {
        return collidingTag;
    }

    protected bool IsTargetLayer(int layer)
    {
        // Bitwise check: is the object's layer part of the ground mask?5
        return (targetLayer.value & (1 << layer)) != 0;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Check whether the colliding object is on a layer included in the ground mask.
        if (IsTargetLayer(other.gameObject.layer))
        {

            IsTouching = true;
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        collidingTag = TagHandle.GetExistingTag(other.tag);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        // Stop considering the ground touched once the object leaves the ground layer.
        if (IsTargetLayer(other.gameObject.layer))
        {
            IsTouching = false;
        }
    }
}