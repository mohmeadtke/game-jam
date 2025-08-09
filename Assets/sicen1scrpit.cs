using UnityEngine;
using UnityEngine.SceneManagement; // Needed for scene loading

public class SceneChanger : MonoBehaviour
{
    public string sceneName = "seen2"; // Name of the scene to load

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Finish")) // Make sure player has "Player" tag
        {
            print("it cek and it is ok");
            SceneManager.LoadScene(sceneName);
        }
    }
}
