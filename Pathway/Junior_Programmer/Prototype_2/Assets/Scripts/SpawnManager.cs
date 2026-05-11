using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] animalPrefabs;
    private float spawnRangeX = 20f;
    public float sideSpawnZ = 15f;      // Z для левой/правой стороны
    public float topSpawnZ = 30f;        // Z для верхней стороны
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
        Vector3 spawnPos = Vector3.zero;
        
        int side = Random.Range(0, 3);  // 0 = сверху, 1 = слева, 2 = справа

               
        switch (side)
        {
            case 0:  // Сверху
                spawnPos = new Vector3(Random.Range(-spawnRangeX, spawnRangeX), 0, topSpawnZ);
                break;
                
            case 1:  // Слева
                spawnPos = new Vector3(-spawnRangeX, 0, Random.Range(1f, sideSpawnZ));
                // Разворачиваем животное направо
                Instantiate(animalPrefabs[animalIndex], spawnPos, Quaternion.Euler(0, 90, 0));
                return;
                
            case 2:  // Справа
                spawnPos = new Vector3(spawnRangeX, 0, Random.Range(1f, sideSpawnZ));
                // Разворачиваем животное налево
                Instantiate(animalPrefabs[animalIndex], spawnPos, Quaternion.Euler(0, -90, 0));
                return;
        }
        
        // Спавн сверху (без поворота)
        Instantiate(animalPrefabs[animalIndex], spawnPos, animalPrefabs[animalIndex].transform.rotation);
    }
}


