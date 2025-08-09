using UnityEngine;

public class DetectionZone : MonoBehaviour
{
    public HandEnemy handEnemy; // Drag the HandEnemy here in Inspector

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Finish"))
        {
            handEnemy.activated = true;
        }
    }
}
