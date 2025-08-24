using UnityEngine;

public class PushableOrigin : MonoBehaviour
{
    private Vector3 originPosition;
    private Quaternion originRotation;

    void Awake()
    {
        originPosition = transform.position;
        originRotation = transform.rotation;
    }

    public void ResetToOrigin()
    {
        transform.position = originPosition;
        transform.rotation = originRotation;

        if (TryGetComponent<Rigidbody2D>(out var rb))
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }
    }
}
