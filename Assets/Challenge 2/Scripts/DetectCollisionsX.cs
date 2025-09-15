using UnityEngine;

public class DetectCollisionsX : MonoBehaviour
{
    private GameManager gameManager;

    private void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ground"))
        {
            gameManager.GameOver();
        }

        Destroy(gameObject);
    }
}
