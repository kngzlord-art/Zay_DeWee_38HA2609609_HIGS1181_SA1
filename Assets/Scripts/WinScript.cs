
using UnityEngine;

//Handles the win area detection
public class WinScript : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        //Checks to see if the player reached the goal
        if (other.CompareTag("Player"))
        {
            Debug.Log("Reached Goal");

            //This will show the win screen when all the enemies are defeated
            if (GameManager.instance.allEnemiesDefeated)
            {
                Debug.Log("You Win!");

                GameManager.instance.ShowWin();
            }
            else
            {
                Debug.Log("There Are still enemies");
            }
        }
    }
}
