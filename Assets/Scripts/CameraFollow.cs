using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;                       // drag the Player here
    [SerializeField] private Vector3 offset = new Vector3(0f, 5f, -8f);
    [SerializeField] private float smoothTime = 0.15f;

    private Vector3 velocity; // used internally by SmoothDamp

    // LateUpdate runs after every Update() this frame, so the player has
    // already moved. Following here avoids camera jitter/lag.
    void LateUpdate()
    {
        if (target == null) return;

        // Offset rotates with the player so the camera stays behind it.
        Vector3 desired = target.position + target.rotation * offset;
        transform.position = Vector3.SmoothDamp(transform.position, desired, ref velocity, smoothTime);
        transform.LookAt(target.position + Vector3.up * 1.5f);
    }
}