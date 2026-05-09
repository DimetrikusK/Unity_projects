using UnityEngine;

public class DestroyOutOfBounds : MonoBehaviour
{
    private float topBound =  40f;
    private float lowerBound = -10;
    void Start()
    {
        
    }
    void Update()
    {
        //Уничтожение снаряда при выходе за игровое полу.
        if (transform.position.z > topBound)
        {
            Destroy(gameObject);
        }

        //Уничтожение цели при выходе за игровое поле. При Уничтожении цели - конец игры.
        else if (transform.position.z < lowerBound)
        {
            Debug.Log("Game Over!");
            Destroy(gameObject);
        }
    }
}
