using UnityEngine;

// Spawns cloud prefabs at predefined points at a regular interval.
public class MovingCloud : MonoBehaviour
{
    // The cloud prefab to be spawned.
    public GameObject cloudPrefab;
    // Time in seconds between each spawn.
    public float spawnInterval = 2f;
    // An array of positions where clouds can be spawned.
    public Transform[] spawnPoints;

    private void Start()
    {
        // Repeatedly call the SpawnCloud method.
        InvokeRepeating("SpawnCloud", 0f, spawnInterval);
    }

    void SpawnCloud() 
    {
        if (spawnPoints.Length == 0) 
        {
            Debug.LogWarning("No spawn points assigned to the cloud spawner.");
            return;
        }

        // Choose a random spawn point from the array.
        Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

        // Create a new cloud instance at the chosen position.
        Instantiate(cloudPrefab, spawnPoint.position, Quaternion.identity);
    }

    // Draws visual markers for the spawn points in the Scene view for easy placement.
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        foreach (Transform spawnPoint in spawnPoints)
        {
            if (spawnPoint != null)
            {
                Gizmos.DrawSphere(spawnPoint.position, 0.5f);
            }
        }
    }
}