using UnityEngine;

// Destroys the object once it leaves the 20x20 arena.
// Without this, every projectile and enemy would live forever and slow the game down.
public class DestroyOutOfBounds : MonoBehaviour
{
    [SerializeField] private float bound = 10f; // arena goes from -10 to 10 on X and Z

    void Update()
    {
        Vector3 p = transform.position;

        if (Mathf.Abs(p.x) > bound || Mathf.Abs(p.z) > bound)
        {
            Destroy(gameObject);
        }
    }
}