using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] animalPrefabs;
    //public int animalIndex;
    private float spawnRangeX = 20f;

    public float topSpawnRangeZ = 25f;
    public float battomSpawnRangeZ = -0.6f;
    public float startDelay = 2f;
    public float spawnInterval = 1.5f;

    // Интервал появления целей
    void Start()
    {
        InvokeRepeating("SpawnRandomAnimal", startDelay, spawnInterval);
    }

    void Update()
    {
       // SpawnRandomAnimal();
    }

    // Появление целей случайной цели из массива по случайным координатам
    void SpawnRandomAnimal()
    {
        int animalIndex = Random.Range(0, animalPrefabs.Length);
        Vector3 spawnPos = new Vector3(Random.Range(-spawnRangeX, spawnRangeX), 0, 30);            
        Instantiate(animalPrefabs[animalIndex], spawnPos, animalPrefabs[animalIndex].transform.rotation);
        
    }

}
