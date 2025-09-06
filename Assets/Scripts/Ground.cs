using UnityEngine;

public class Ground : MonoBehaviour
{
    private GameManager gameManager;

    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Fruit"))
        {
            Debug.Log("Fruit missed!");

            Destroy(collision.gameObject);

            if (gameManager != null)
            {
                gameManager.LoseLife();
                gameManager.SpawnFruit();
            }
        }
    }
}
