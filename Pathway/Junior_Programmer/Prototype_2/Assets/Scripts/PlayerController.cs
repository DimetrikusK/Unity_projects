using UnityEngine;

public class PlayerController : MonoBehaviour
{

    private float horizontalInput;
    private float verticalInput;
    private float speed = 20f;
    public float xRange = 20f;
    public float zRangeTop = 25f;
    public float zRangeBattom = -0.7f;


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

        if (transform.position.z > zRangeTop)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, zRangeTop);
        }

        if (transform.position.z < zRangeBattom)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, zRangeBattom);
        }

        // Выстрел
        if (Input.GetKeyDown(KeyCode.Space)) // Выстрел
        {
            Instantiate(projectilePrefab, transform.position, projectilePrefab.transform.rotation);
        }

        //Передвижение игрока
        horizontalInput = Input.GetAxis("Horizontal");
        transform.Translate(Vector3.right * horizontalInput * Time.deltaTime * speed);

        verticalInput = Input.GetAxis("Vertical");
        transform.Translate(Vector3.forward * verticalInput * Time.deltaTime * speed);

    }
}
