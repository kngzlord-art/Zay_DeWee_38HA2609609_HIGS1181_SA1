using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;


//Controlls the turn system, UI updates, and game flow
public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public bool playerTurn = true;

    [HideInInspector]
    public bool allEnemiesDefeated = false;

    [Header("UI")]
    public TextMeshProUGUI turnText;
    public TextMeshProUGUI hpText;
    public TextMeshProUGUI enemyText;

    [Header("Panels")]
    public GameObject winPanel;
    public GameObject losePanel;

    [Header("Enemy Tracker")]
    public List<EnemyAI> enemies =
        new List<EnemyAI>();

    private PlayerController player;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        player =
            FindObjectOfType<PlayerController>();

        UpdateUI();

        UpdateEnemyCount(
            FindObjectsOfType<EnemyAI>().Length
        );
    }

    //Ends the player turn and starts the enemy the turn 
    public void EndPlayerTurn()
    {
        StartCoroutine(EnemyTurnRoutine());
    }


    //Handles the enemy turn 
    private IEnumerator EnemyTurnRoutine()
    {
        playerTurn = false;

        UpdateUI();

        yield return new WaitForSeconds(0.05f);

        EnemyAI[] enemies =
            FindObjectsOfType<EnemyAI>();

        foreach (EnemyAI enemy in enemies)
        {
            if (enemy != null)
            {
                enemy.TakeTurn();

                yield return new WaitForSeconds(0.02f);
            }
        }

        playerTurn = true;

        player.ResetTurn();

        UpdateUI();
    }

    //Update the text and Hp UI
    public void UpdateUI()
    {
        if (turnText != null)
        {
            turnText.text =
                playerTurn
                ? "Player Turn"
                : "Enemy Turn";
        }

        if (hpText != null && player != null)
        {
            hpText.text =
                "HP: "
                + player.currentHP
                + "/"
                + player.maxHP;
        }
    }

    //Updates enemy counter
    public void UpdateEnemyCount(int count)
    {
        if (enemyText != null)
        {
            enemyText.text =
                "Enemies: " + count;
        }
    }

    //Shows the win screen 
    public void ShowWin()
    {
        winPanel.SetActive(true);

        Debug.Log("Player Wins");
    }

    //Shows the lose screen
    public void ShowLose()
    {
        losePanel.SetActive(true);

        Debug.Log("Game Over");
    }

    //Restart the current scene
    public void RestartGame()
    {
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );

        Debug.Log("Game has Restarted.");
    }
}

