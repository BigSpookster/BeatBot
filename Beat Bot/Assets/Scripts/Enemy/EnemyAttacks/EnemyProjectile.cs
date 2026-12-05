using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    [SerializeField] private Animator animator;

    private GameObject player;

    private Rigidbody2D rb;

    [SerializeField] private float bulletSpeed = 3f;

    [SerializeField] float timer = 5f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindGameObjectWithTag("Player");

        Vector2 direction = (player.transform.position - this.transform.position).normalized;

        rb.linearVelocity = direction * bulletSpeed;
        
    }

    void Update()
    {
        timer -= Time.deltaTime;

        if (timer <= 0)
            Destroy(gameObject);

    }

}
