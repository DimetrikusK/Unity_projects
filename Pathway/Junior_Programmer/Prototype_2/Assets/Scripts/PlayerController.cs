using UnityEngine;

public class PlayerController : MonoBehaviour
{

    private float horizontalInput;
    private float speed = 12f;
    private float xRange = 20f;


    public GameObject projectilePrefab;
    void Start()
    {
        
    }

    void Update()
    {

        // Ограничение передвижения по левой стороне экрана
        if (transform.position.x < -xRange)
        {
            transform.position = new Vector3(-xRange, transform.position.y, transform.position.z); 
        }

        // Ограничение передвижения по правой стороне экрана
        if (transform.position.x > xRange)
        {
            transform.position = new Vector3(xRange, transform.position.y, transform.position.z); 
        }

        // Выстрел
        if (Input.GetKeyDown(KeyCode.Space)) // Выстрел
        {
            Instantiate(projectilePrefab, transform.position, projectilePrefab.transform.rotation);
        }

        //Передвижение игрока
        horizontalInput = Input.GetAxis("Horizontal");
        transform.Translate(Vector3.right * horizontalInput * Time.deltaTime * speed);
    }
}
