using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 15.0f;
    public float turnSpeed = 20f;
    public float horizontalInput;
    public float forwardInput;
    void Start()
    {
        
    }

    void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal"); //Привязка к Axis по горизонту
        forwardInput = Input.GetAxis("Vertical"); //Привязка к Axis по вертикали

        transform.Translate(Vector3.forward * Time.deltaTime * speed * forwardInput); //Движение по вертикали
        transform.Rotate(Vector3.up, turnSpeed * horizontalInput * Time.deltaTime); //Поворот горизонтали
        //transform.Translate(Vector3.right * Time.deltaTime * turnSpeed * horizontalInput);
    }
}
