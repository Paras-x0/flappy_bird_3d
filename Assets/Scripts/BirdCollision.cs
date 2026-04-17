using UnityEngine;
using UnityEngine.SceneManagement;

public class BirdCollision : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Score"))
        {
            GameManager.instance.AddScore();
        }
        if (other.CompareTag("Pipe"))
        {
            Debug.Log("Game Over");

            // Restart game
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}