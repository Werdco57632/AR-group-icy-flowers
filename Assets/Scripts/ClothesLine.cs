using UnityEngine;

public class Clothesline : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;

    public float travelSpeed = 10f;
    public Vector3 playerOffset = Vector3.zero;

    void OnTriggerStay(Collider other)
    {
        PlayerMovement player =
            other.GetComponentInParent<PlayerMovement>();

        if (player != null)
            player.TryGrabClothesline(this);
    }

    public Vector3 GetStart()
    {
        return pointA.position + playerOffset;
    }

    public Vector3 GetEnd()
    {
        return pointB.position + playerOffset;
    }

    void OnDrawGizmos()
    {
        if (pointA == null || pointB == null)
            return;

        Gizmos.color = Color.cyan;

        Gizmos.DrawLine(GetStart(), GetEnd());
        Gizmos.DrawSphere(GetStart(), 0.15f);
        Gizmos.DrawSphere(GetEnd(), 0.15f);
    }
}