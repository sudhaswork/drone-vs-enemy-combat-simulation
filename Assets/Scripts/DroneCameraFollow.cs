
using UnityEngine;

public class DroneCameraFollow : MonoBehaviour
{
    [Header("Camera Settings")]
    public Transform target;

    public Vector3 offset = new Vector3(0f, 4f, -8f);

    public float smoothTime = 0.2f;

    private Vector3 velocity = Vector3.zero;

    void LateUpdate()
    {
        if (target == null)
            return;

        // Calculate camera position behind the drone
        Vector3 desiredPosition = target.TransformPoint(offset);

        // Smoothly follow the drone
        transform.position = Vector3.SmoothDamp(
            transform.position,
            desiredPosition,
            ref velocity,
            smoothTime
        );

        // Keep the drone in focus
        transform.LookAt(target.position);
    }
}
