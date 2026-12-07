using UnityEngine;

// Spawns a random enemy at a random X position along the north side of the arena,
// over and over, using InvokeRepeating.
public class SpawnManager : MonoBehaviour
{
    [SerializeField] private GameObject[] enemyPrefabs;   // drag 1 or more enemy prefabs here
    [SerializeField] private float spawnRangeX = 9f;      // spawn between -9 and 9 on X
    [SerializeField] private float spawnPosZ = 9f;        // north side of the arena
    [SerializeField] private float startDelay = 2f;       // seconds before the first spawn
    [SerializeField] private float spawnInterval = 1.5f;  // seconds between spawns

    void Start()
    {
        // Call SpawnRandomEnemy after startDelay seconds, then every spawnInterval seconds.
        InvokeRepeating(nameof(SpawnRandomEnemy), startDelay, spawnInterval);
    }

    void SpawnRandomEnemy()
    {
        // Random.Range with INTs: max is EXCLUDED -> 0 .. Length-1 (a valid array index)
        int index = Random.Range(0, enemyPrefabs.Length);

        // Random.Range with FLOATs: max is INCLUDED -> anywhere from -9 to 9
        float x = Random.Range(-spawnRangeX, spawnRangeX);

        GameObject prefab = enemyPrefabs[index];
        Vector3 spawnPos = new Vector3(x, prefab.transform.position.y, spawnPosZ);

        // Rotate 180 degrees so the enemy's "forward" points south, toward the player.
        Instantiate(prefab, spawnPos, Quaternion.Euler(0f, 180f, 0f));
    }
}