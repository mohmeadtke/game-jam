using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneeChanger : MonoBehaviour
{
    public string sceneName = "SampleScene"; // Name of the scene to load

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Finish")) // The other object must have the "Finish" tag
        {
            Debug.Log("Collision detected, loading new scene...");
            SceneManager.LoadScene(sceneName);
        }
    }
}
