using Unity.VisualScripting;
using UnityEngine;

//Controlls enemy movement, attacks, and win condition checks
[RequireComponent(typeof(Rigidbody2D))]
public class EnemyAI : MonoBehaviour
{
    public int enemyHP = 3;
    public int damage = 1;

    private Transform player;
    private Rigidbody2D rb;
    private Animator Enemy;

    [HideInInspector]
    private float tileSize = 1.0f;

    private void Start()
    {
        //Finds the player object
        GameObject playerObject =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }

        rb = GetComponent<Rigidbody2D>();
        Enemy = GetComponent<Animator>();
    }

    //Called during the enemy's turn
    public void TakeTurn()
    {
        if (player == null)
        {
            return;
        }

        float distance =
            Vector2.Distance(
                transform.position,
                player.position
            );

        //Attacks the player when close enough
        if (distance <= 1.1f)
        {
            AttackPlayer();
        }
        else
        {
            MoveTowardPlayer();
        }
    }

    //Move one tile per turn towards the player 
    private void MoveTowardPlayer()
    {
        Vector2 direction =
            player.position - transform.position;

        //Prevents diagonal movement
        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
        {
            direction = new Vector2(
                Mathf.Sign(direction.x),
                0
            );
        }
        else
        {
            direction = new Vector2(
                0,
                Mathf.Sign(direction.y)
            );
        }

        //Prevents the enemy from moving through the walls and enemies
        RaycastHit2D hit = Physics2D.BoxCast(
            transform.position,
            new Vector2(0.9f, 0.9f),
            0f,
            direction,
            1f,
            LayerMask.GetMask("Wall", "Enemy")
        );

        if (hit.collider == null)
        {
            //This starts the movement animation
            Enemy.SetBool("isMoving", true);

            rb.MovePosition(
                rb.position + direction * tileSize
            );

            Debug.Log("Enemy Moved");
            Invoke(nameof(StopMovementAnimation), 0.15f);
        }
    }

    private void StopMovementAnimation()
    {
        Enemy.SetBool("isMoving", false);
    }

    //Attacks the player and damage the player
    private void AttackPlayer()
    {
        PlayerController playerScript =
            player.GetComponent<PlayerController>();

        if (playerScript != null)
        {
            playerScript.DamageTaken(damage);

            Debug.Log("Enemy attacked player!");
        }
    }

    //Damage te enemy takes when the player attacks the enemy
    public void TakeDamage(int damageAmount)
    {
        enemyHP -= damageAmount;
        Enemy.SetTrigger("Hit");

        Debug.Log("Enemy took damage!");


        //Destroy the enemy object when the enemy hp reaches zero
        if (enemyHP <= 0)
        {
            Debug.Log("Enemy Defeated");

            Destroy(gameObject);

            CheckWinCondition();
        }
    }

    //Checks if all the enemies are defeated 
    private void CheckWinCondition()
    {
        EnemyAI[] enemies =
            FindObjectsOfType<EnemyAI>();

        GameManager.instance.UpdateEnemyCount(
            enemies.Length - 1
        );

        if (enemies.Length <= 1)
        {
            GameManager.instance.allEnemiesDefeated = true;
        }
    }
}