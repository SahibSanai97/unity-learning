using UnityEngine;
using UnityEngine.InputSystem;

// Fires a projectile when the Attack action is pressed
// (left mouse button / gamepad button by default).
public class PlayerShooter : MonoBehaviour
{
    // Drag "Player/Attack" from InputSystem_Actions into this field.
    [SerializeField] private InputActionReference attackAction;
    [SerializeField] private GameObject projectilePrefab;

    void OnEnable()  => attackAction.action.Enable();
    void OnDisable() => attackAction.action.Disable();

    void Update()
    {
        // Attack is a Button: true only on the frame it was pressed
        // (same idea as the old Input.GetKeyDown).
        if (attackAction.action.WasPressedThisFrame())
        {
            Vector3 spawnPos = transform.position + transform.forward;
            Instantiate(projectilePrefab, spawnPos, transform.rotation);
        }
    }
}