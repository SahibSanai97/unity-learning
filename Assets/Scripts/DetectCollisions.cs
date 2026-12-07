using UnityEngine;

// Goes on the ENEMY prefab.
// Requirements for OnTriggerEnter to fire:
//   - this object's collider has "Is Trigger" ticked
//   - this object has a Rigidbody (Is Kinematic on, Use Gravity off)
public class DetectCollisions : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Projectile"))
        {
            Destroy(other.gameObject); // the projectile
            Destroy(gameObject);       // this enemy
        }
        else if (other.CompareTag("Player"))
        {
            Debug.Log("Game Over!");
            Destroy(gameObject);
        }
        // Anything else (floor, walls) is ignored.
    }
}