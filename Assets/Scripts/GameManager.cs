using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Fruit Settings")]
    public Sprite[] fruitSprites;      // All fruit sprites
    public GameObject fruitPrefab;     // Your base fruit prefab (circle)
    public Transform spawnPoint;       // Top spawn location

    private GameObject currentFruit;

    [Header("Game Stats")]
    public int score = 0;
    public int lives = 3;

    [Header("UI Elements")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI livesText;

    [Header("Game Over UI")]
    public GameObject gameOverCanvas;


    void Start()
    {
        UpdateUI();
        SpawnFruit();
    }


    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return))
        {
            SpawnFruit();
        }
    }
    public void SpawnFruit()
    {
        if (currentFruit != null) return;

        currentFruit = Instantiate(fruitPrefab, spawnPoint.position, Quaternion.identity);

        Sprite randomSprite = fruitSprites[Random.Range(0, fruitSprites.Length)];
        currentFruit.GetComponent<SpriteRenderer>().sprite = randomSprite;
    }

    public void ClearFruit()
    {
        currentFruit = null;
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateUI();
    }

    public void LoseLife()
    {
        lives--;

        if (lives <= 0)
        {
            GameOver();
        }

        UpdateUI();
    }

    private void GameOver()
    {
        Debug.Log("Game Over!");
        gameOverCanvas.SetActive(true);  
    }

    private void UpdateUI()
    {
        scoreText.text = "Score: " + score;
        livesText.text = "Lives: " + lives;
    }
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);  // Reload current scene
    }
}
