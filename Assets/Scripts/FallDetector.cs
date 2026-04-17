using UnityEngine;
using UnityEngine.SceneManagement;
public class FallDetector : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public float fallThreshold = 0;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(transform.position.y < fallThreshold)
        {
            Restart();
        }
    }
    public void Restart()
    {
        
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        
    }
}
