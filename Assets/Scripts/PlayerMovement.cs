using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // [SerializeField] private: shows in the Inspector, but other scripts can't change it.
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float turnSpeed = 120f; // degrees per second

    // public: shows in the Inspector AND any script can read/write it.
    // Use it only when another script genuinely needs access.
    public bool canMove = true;

    void Update()
    {
        if (!canMove) return;

        // Old Input Manager (works because Active Input Handling = Both)
        float forward = Input.GetAxis("Vertical");   // W/S or Up/Down
        float turn    = Input.GetAxis("Horizontal"); // A/D or Left/Right

        // Translate = change POSITION. Space.Self (default) moves along the
        // object's own forward axis, so "forward" follows where it's facing.
        transform.Translate(Vector3.forward * forward * moveSpeed * Time.deltaTime, Space.Self);

        // Rotate = change ROTATION. Spins around the Y (up) axis in degrees.
        transform.Rotate(Vector3.up, turn * turnSpeed * Time.deltaTime);
    }
}