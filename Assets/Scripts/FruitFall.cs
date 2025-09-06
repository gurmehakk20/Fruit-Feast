using UnityEngine;

public class FruitFall : MonoBehaviour
{
    private Rigidbody2D rb;
    private bool hasFallen = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Press Enter to drop fruit
        if (!hasFallen && Input.GetKeyDown(KeyCode.Return))
        {
            rb.bodyType = RigidbodyType2D.Dynamic; // fruit starts falling
            hasFallen = true;
        }
    }
}
