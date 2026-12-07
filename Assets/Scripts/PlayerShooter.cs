using UnityEngine;

// Fires a projectile in the direction the player is facing when Space is pressed.
public class PlayerShooter : MonoBehaviour
{
    [SerializeField] private GameObject projectilePrefab;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // Instantiate(what, where, rotation) creates a new copy of the prefab.
            // Spawn 1 unit in front of the player, facing the same way as the player.
            Vector3 spawnPos = transform.position + transform.forward;
            Instantiate(projectilePrefab, spawnPos, transform.rotation);
        }
    }
}