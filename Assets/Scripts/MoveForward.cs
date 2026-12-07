using UnityEngine;

// Moves the object along its own forward (blue) axis every frame.
// Used by both the projectile and the enemies.
public class MoveForward : MonoBehaviour
{
    [SerializeField] private float speed = 10f;

    void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }
}