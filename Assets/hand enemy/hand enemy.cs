using UnityEngine;

public class HandEnemy : MonoBehaviour
{
    public float LifeTime = 5f;
    public float speed = 5f;
    public bool moveLeft = true; // Direction toggle
    [HideInInspector] public bool activated = false;
    
void Start()
{
    Destroy(gameObject, LifeTime); // Destroy after 5 seconds
}

    void Update()
    {
        if (activated)
        {
            float move = (moveLeft ? 1 : -1) * speed * Time.deltaTime;
            transform.Translate(0, move, 0);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Wall") || collision.collider.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }
}
