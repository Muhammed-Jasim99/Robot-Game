using System.Collections;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] GameObject Enemy;
    [SerializeField] GameObject Blocks;
    [SerializeField] float spawnInterval = 2;
    [Range(0.0f, 1.0f)] public float enemySpawnPercentage = 0.5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(SpawnObstacles());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator SpawnObstacles()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);

            float randomValue = Random.Range(0f, 1f);
            GameObject objectToSpawn = (randomValue < enemySpawnPercentage) ? Enemy : Blocks;

            Vector3 spawnPosition = new Vector3(Random.Range(-11f, 11f), 0, 82);
            Instantiate(objectToSpawn, spawnPosition, Quaternion.identity);
        }
    }
       
}
