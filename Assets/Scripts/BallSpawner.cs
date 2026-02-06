using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class BallSpawner : MonoBehaviour
{
    // Reference to the ball prefab
    public GameObject ballPrefab;
    // X range for random spawn positions
    public float minX = -1.2f;
    public float maxX = 0.85f;

    // Maximum number of balls that can be spawned
    public int maxBalls = 5;
    private int ballsSpawned = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Spawn a ball at a random X, using the spawner's Y and Z
        // if (ballsSpawned < maxBalls)
        // {
        //     Vector3 spawnerPos = transform.position;
        //     float randomX = UnityEngine.Random.Range(minX, maxX);
        //     Vector3 randomPos = new Vector3(randomX, spawnerPos.y, spawnerPos.z);
        //     Instantiate(ballPrefab, randomPos, quaternion.identity);
        //     ballsSpawned++;
        // }
    }

    // Update is called once per frame
    void Update()
    {
        if(Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            if (ballsSpawned < maxBalls)
            {
                Vector3 spawnerPos = transform.position;
                float randomX = UnityEngine.Random.Range(minX, maxX);
                Vector3 randomPos = new Vector3(randomX, spawnerPos.y, spawnerPos.z);
                Instantiate(ballPrefab, randomPos, quaternion.identity);
                ballsSpawned++;
            }
        }
    }
}
