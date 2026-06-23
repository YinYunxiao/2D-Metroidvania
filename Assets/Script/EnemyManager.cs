using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    private List<Enemy> enemies = new List<Enemy>();
    private Transform playerTransform;
    private float spawnTimer = 0;
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private int maxEnemies = 5;

    private void Start()
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
    }

    private void Update()
    {
        spawnTimer += Time.deltaTime;

        // Spawn new enemy every 2 seconds if we haven't reached max count
        if (spawnTimer >= 2f && enemies.Count < maxEnemies)
        {
            SpawnEnemy();
            spawnTimer = 0;
        }

        // Remove dead enemies from the list
        for (int i = enemies.Count - 1; i >= 0; i--)
        {
            if (enemies[i] == null || enemies[i].dead)
            {
                enemies.RemoveAt(i);
            }
        }
    }

    private void SpawnEnemy()
    {
        Vector3 randomPos = playerTransform.position + new Vector3(Random.Range(-10, 10), Random.Range(5, 10), 0);
        GameObject newEnemy = Instantiate(enemyPrefab, randomPos, Quaternion.identity);
        Enemy enemyComponent = newEnemy.GetComponent<Enemy>();

        if (enemyComponent != null)
        {
            enemies.Add(enemyComponent);
        }
        else
        {
            Debug.LogWarning("Spawned enemy doesn't have an Enemy component!");
        }
    }
}