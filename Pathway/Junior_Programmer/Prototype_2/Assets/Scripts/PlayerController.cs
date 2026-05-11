using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private float horizontalInput;
    private float verticalInput;
    private float speed = 20f;
    public float xRange = 20f;
    public float zRangeTop = 25f;
    public float zRangeBattom = -0.7f;
    public int health = 3;
    public int score = 0;
    private bool isGameOver = false;

    public GameObject projectilePrefab;

    void Start()
    {
        Debug.Log($"Lives = {health}, Score = {score}");
    }

    void Update()
    {
        if (isGameOver) return;

        // Ограничения по X
        if (transform.position.x < -xRange)
            transform.position = new Vector3(-xRange, transform.position.y, transform.position.z);
        if (transform.position.x > xRange)
            transform.position = new Vector3(xRange, transform.position.y, transform.position.z);

        // Ограничения по Z
        if (transform.position.z > zRangeTop)
            transform.position = new Vector3(transform.position.x, transform.position.y, zRangeTop);
        if (transform.position.z < zRangeBattom)
            transform.position = new Vector3(transform.position.x, transform.position.y, zRangeBattom);

        // Выстрел
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Instantiate(projectilePrefab, transform.position, projectilePrefab.transform.rotation);
        }

        // Передвижение
        horizontalInput = Input.GetAxis("Horizontal");
        transform.Translate(Vector3.right * horizontalInput * Time.deltaTime * speed);
        verticalInput = Input.GetAxis("Vertical");
        transform.Translate(Vector3.forward * verticalInput * Time.deltaTime * speed);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Игнорируем пиццу
        if (other.CompareTag("Projectile")) return;

        health--;
        Debug.Log($"Lives = {health}");
        

        if (health <= 0)
        {
            Debug.Log("Game Over!");
            isGameOver = true;
        }
    }
}
