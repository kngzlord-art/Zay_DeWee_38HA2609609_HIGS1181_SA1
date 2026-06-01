using UnityEngine;

//Handles player movement, combat, hp, and turn actions
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Player Stats")]
    public int maxHP = 5;
    public int currentHP;

    [Header("Combat Settings")]
    public int attackDamage = 1;
    public float attackRange = 2f;
    public float minimumEnemyDistance = 0.5f;

    [Header("Projectile")]
    public GameObject bulletPrefab;
    public Transform launchOffset;

    [Header("Movement Settings")]
    public float tileSize = 1f;

    [Header("Knockback Settings")]
    public float knockbackDuration = 0.2f;

    private float knockbackTimer = 0f;

    private Rigidbody2D rb2D;
    private Animator animator;

    private bool isHit = false;
    private bool hasMoved = false;

    private void Awake()
    {
        rb2D = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        //Set starting hp
        currentHP = maxHP;

        Debug.Log("Player HP initialised to: " + currentHP);
    }

    private void Start()
    {
        animator.SetBool("isMoving", false);

        Debug.Log("PlayerController Start() running. Current HP: " + currentHP);

        GameManager.instance.UpdateUI();
    }

    private void Update()
    {
        //Allows movement only during player's turn
        if (GameManager.instance.playerTurn && !hasMoved)
        {
            PlayerMovementInputs();
        }

        //Shoots projectiles when  Space is pressed 
        if (Input.GetKeyDown(KeyCode.Space))
        {
            ShootEnemy();

            Debug.Log("Enemy is not close enough");
        }

        //This handles the knockback timer
        if (isHit)
        {
            knockbackTimer -= Time.deltaTime;

            if (knockbackTimer <= 0f)
            {
                isHit = false;
                rb2D.linearVelocity = Vector2.zero;
            }

            animator.SetBool("isMoving", false);

            return;
        }
    }

    //This handles the player movement inputs when it is the player's turn using WASD
    private void PlayerMovementInputs()
    {
        Vector2 moveDirection = Vector2.zero;

        if (Input.GetKeyDown(KeyCode.W))
        {
            moveDirection = Vector2.up;
        }
        else if (Input.GetKeyDown(KeyCode.S))
        {
            moveDirection = Vector2.down;
        }
        else if (Input.GetKeyDown(KeyCode.A))
        {
            moveDirection = Vector2.left;
        }
        else if (Input.GetKeyDown(KeyCode.D))
        {
            moveDirection = Vector2.right;
        }

        //Move if player pressed a movement key
        if (moveDirection != Vector2.zero)
        {
            animator.SetBool("isMoving", true);

            TryMove(moveDirection);

            Invoke(nameof(StopMovingAnimation), 0.15f);
        }
    }

    //This stops the movement animation after the player moved
    private void StopMovingAnimation()
    {
        animator.SetBool("isMoving", false);
    }

    //Attempts to move player one tile
    private void TryMove(Vector2 direction)
    {
        Vector2 targetPos = rb2D.position + (direction * tileSize);

        //Prevetn movement through walls
        RaycastHit2D hit = Physics2D.BoxCast(
            rb2D.position,
            new Vector2(0.9f, 0.9f),
            0f,
            direction,
            tileSize,
            LayerMask.GetMask("Wall")
        );

        if (hit.collider != null)
        {
            return;
        }

        //Check for enemies at target position
        Collider2D enemyHit = Physics2D.OverlapCircle(
            targetPos,
            0.3f,
            LayerMask.GetMask("Enemy")
        );

        if (enemyHit != null)
        {
            EnemyAI enemy = enemyHit.GetComponent<EnemyAI>();

            if (enemy != null)
            {
                ShootEnemy();
            }
        }
        else
        {
            rb2D.MovePosition(targetPos);

            Debug.Log("Player moved to: " + targetPos);
        }

        hasMoved = true;

        GameManager.instance.EndPlayerTurn();
    }


    //Shoots the clooset enemy within range
    private void ShootEnemy()
    {
        GameObject[] enemies =
            GameObject.FindGameObjectsWithTag("Enemy");

        if (enemies.Length == 0)
        {
            Debug.Log("No enemies found");
            return;
        }

        GameObject closestEnemy = null;

        float closestDistance = Mathf.Infinity;

        foreach (GameObject enemy in enemies)
        {
            float distance =
                Vector2.Distance(
                    transform.position,
                    enemy.transform.position
                );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestEnemy = enemy;
            }
        }

        //Fires projectiles if enemy is close enough
        if (closestEnemy != null &&
            closestDistance <= attackRange)
        {
            Debug.Log("Press Space too shoot Enemy");

            Vector2 direction =
                (closestEnemy.transform.position -
                launchOffset.position).normalized;

            float angle =
                Mathf.Atan2(direction.y, direction.x)
                * Mathf.Rad2Deg;

            launchOffset.rotation =
                Quaternion.Euler(0f, 0f, angle);

            Instantiate(
                bulletPrefab,
                launchOffset.position,
                launchOffset.rotation
            );

            Debug.Log("Enemy Shot");
        }
        else
        {
            Debug.Log("Enemy too far");
        }
    }

    //Rotates firepoint toward enemy 
    private void RotateFirepointTowardsEnemy(Transform enemy)
    {
        Vector2 direction =
            (enemy.position - launchOffset.position).normalized;

        float angle =
            Mathf.Atan2(direction.y, direction.x)
            * Mathf.Rad2Deg;

        launchOffset.rotation =
            Quaternion.Euler(0f, 0f, angle);
    }

    //Reduces player hp when attacked by enemy
    public void DamageTaken(int damage)
    {
        currentHP -= damage;

        animator.SetTrigger("Hit");

        Debug.Log("Player took " + damage + " damage!");

        GameManager.instance.UpdateUI();

        //Check for plyer defeat
        if (currentHP <= 0)
        {
            currentHP = 0;

            Debug.Log("Player Defeated!");

            GameManager.instance.ShowLose();
        }
    }

    //Resets movement  for next turn
    public void ResetTurn()
    {
        hasMoved = false;
    }

}
