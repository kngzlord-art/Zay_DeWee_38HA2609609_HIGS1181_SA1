
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Projectile : MonoBehaviour
{
    [Header("Projectile Settings")]
    [SerializeField] private float speed = 10f;
    [SerializeField] private float lifeTime = 3f;
    [SerializeField] private int damage = 1;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        //This moves the projectile forward
        rb.linearVelocity = transform.right * speed;

        //This destroys projectile after some time
        Destroy(gameObject, lifeTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        //This hits the enemy 
        if (other.CompareTag("Enemy"))
        {
            EnemyAI enemy =
                other.GetComponent<EnemyAI>();

            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }

            Destroy(gameObject);
        }

        //This destroys the projectile object when it collides with the wall 
        if (other.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
    }
}