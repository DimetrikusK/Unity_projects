using UnityEngine;

public class MoveForward : MonoBehaviour
{
    public float speed = 25f;
    void Start()
    {
        
    }

    //Передвижение цели
    void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }
}
