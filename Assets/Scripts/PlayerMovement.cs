using UnityEngine;
using UnityEngine.InputSystem; // new Input System

public class PlayerMovement : MonoBehaviour
{
    // Drag "Player/Move" from InputSystem_Actions into this field in the Inspector.
    [SerializeField] private InputActionReference moveAction;

    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float turnSpeed = 120f; // degrees per second
    public bool canMove = true;

    // An action only produces values while it's enabled.
    void OnEnable()  => moveAction.action.Enable();
    void OnDisable() => moveAction.action.Disable();

    void Update()
    {
        if (!canMove) return;

        // Move is a Vector2: x = left/right (A/D), y = forward/back (W/S).
        // Works the same for WASD, arrow keys and a gamepad left stick.
        Vector2 input = moveAction.action.ReadValue<Vector2>();

        transform.Translate(Vector3.forward * input.y * moveSpeed * Time.deltaTime, Space.Self);
        transform.Rotate(Vector3.up, input.x * turnSpeed * Time.deltaTime);
    }
}