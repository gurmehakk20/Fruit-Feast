using UnityEngine;

public class CharacterEatFruit : MonoBehaviour
{
    private GameManager gameManager;
    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the thing we touched is tagged as "Fruit"
        if (other.CompareTag("Fruit"))
        {
            Debug.Log("Yum! Fruit eaten ");

            // Destroy the fruit object
            Destroy(other.gameObject);
            gameManager.SpawnFruit();

            if (gameManager != null)
            {
                gameManager.AddScore(10);  // +10 points per fruit
                gameManager.SpawnFruit();
            }
        }

    }
}
