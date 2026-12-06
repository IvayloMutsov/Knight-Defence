using System;
using System.Collections;
using UnityEngine;

public class ReversedSpawnerScript : MonoBehaviour
{
    public FlyEyeReversedScript fly;
    public MushReversedScript mush;
    public SkeletonReversedScript bone;
    public GoblinReversedScript gob;
    public GameObject eye;
    public GameObject mushroom;
    public GameObject skeleton;
    public GameObject goblin;
    private GameObject spawner;
    private System.Random enemyID;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (fly == null || mush == null || bone == null || gob == null)
        {
            Debug.LogError("One or more scripts (FlyingEyeScript, MushroomScript, SkeletonScript, GoblinScript) are not attached to the GameObject!");
            return; // Exit Start() early if any of the components are missing
        }

        // Initialize random number generator
        enemyID = new System.Random();

        // Try to find the spawner object in the scene
        spawner = GameObject.Find("EnemySpawnerReversed");

        if (spawner == null)
        {
            Debug.LogError("EnemySpawner GameObject not found! Make sure it exists in the scene.");
            return;
        }

        // Debugging spawner found
        Debug.Log("Spawner found: " + spawner.name);

        // Start the spawn coroutine for continuous spawning with delay
        StartCoroutine(SpawnWithDelay());
    }

    // Coroutine to spawn enemies with a delay
    IEnumerator SpawnWithDelay()
    {
        while (true)  // This will make the spawn loop continue indefinitely
        {
            yield return new WaitForSeconds(8f);

            // Generate a random number between 1 and 4
            int enemyType = enemyID.Next(1, 5);  // This gives a value between 1 and 4

            // Debug the random number being generated
            Debug.Log("Generated enemyType: " + enemyType);

            // Instantiate based on the random number
            GameObject enemyPrefab = null;

            // Select which prefab to instantiate based on random number
            switch (enemyType)
            {
                case 1:
                    enemyPrefab = eye;
                    break;
                case 2:
                    enemyPrefab = mushroom;
                    break;
                case 3:
                    enemyPrefab = skeleton;
                    break;
                case 4:
                    enemyPrefab = goblin;
                    break;
            }

            // Check if the prefab is assigned and instantiate it
            if (enemyPrefab != null)
            {
                // Special handling for the 'eye' (FlyingEye) prefab to spawn it slightly higher
                if (enemyPrefab == eye)
                {
                    float height = 4f;
                    Instantiate(enemyPrefab, new Vector3(spawner.transform.position.x, spawner.transform.position.y + height), Quaternion.identity);
                }
                else
                {
                    // Instantiate the selected prefab under the spawner's transform
                    Instantiate(enemyPrefab, spawner.transform.position, Quaternion.identity);
                }
            }
            else
            {
                Debug.LogError("Failed to assign prefab for enemy type " + enemyType);
            }
        }
    }
}