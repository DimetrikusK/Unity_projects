using UnityEngine;

public class DetectCollisions : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    //Уничтожение снаряда и цели при столконовении
    private void OnTriggerEnter(Collider other) 
    {
        if (other.CompareTag("Projectile"))
    {
        // Найти PlayerController и увеличить счёт
        PlayerController player = FindAnyObjectByType<PlayerController>();
        if (player != null)
        {
            player.score++;
            Debug.Log($"Score = {player.score}");
        }
        
        Destroy(gameObject);
        Destroy(other.gameObject);
    }
    }
}