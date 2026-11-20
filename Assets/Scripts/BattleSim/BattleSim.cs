using UnityEngine;

public class BattleSim : MonoBehaviour
{
    //initialize variables!
    //player
    public string playerName = "Mama mo";
    public int playerMaxHP = 100;
    public int playerCurrentHP = 0;
    public int playerLuck = 5;

    //enemy
    public string enemyName = "Papa mo";
    public int enemyMaxHP = 100;
    public int enemyCurrentHP = 0;
    public int enemyLuck = 8;

    public string[] weapons =  { "Gun", "Sword" ,"Stick"};

    // Start is called on the first frame 
    void Start()
    {
        Debug.Log("_________________________________________");
        Debug.Log("The battle simulation begins!");
        Debug.Log("_________________________________________");

        //initialize HP
        playerCurrentHP = playerMaxHP;
        enemyCurrentHP = enemyMaxHP;

        while (playerCurrentHP > 0 && enemyCurrentHP > 0) // while both are not dead, run the loop
        {
            //luck check before turn. run luck check method with player luck and check if its greater than 15
            if (LuckCheck(playerLuck) > 15)
            {
                Debug.Log(playerName + " has escaped the encounter!");
                break;
            }
            if (playerCurrentHP > 0) //this double checks if the player is still alive to take their turn
            {
                PlayerTurn();
            }
            else
            {
                break;
            }

            //luck check before turn. run luck check method with enemy luck and check if its greater than 15
            if (LuckCheck(enemyLuck) > 15)
            {
                Debug.Log(enemyName + " has escaped the encounter!");
                break;
            }
            if (enemyCurrentHP > 0) //this double checks if the enemy is still alive to take their turn
            {
                EnemyTurn();
            }
            else
            {
                break;
            }

        }
        CheckWinner();
        Debug.Log("_________________________________________");
        Debug.Log("The battle simulation ends!");
        Debug.Log("_________________________________________");
    }

    int DamageCalculator ()
    {
        string chosenWeapon = weapons[Random.Range(0, weapons.Length)];
        Debug.Log("Weapon chosen: " + chosenWeapon);
        int damage = 0;
        switch (chosenWeapon)
        {
            case "Gun":
                damage = Random.Range(80, 100);
                break;
            case "Sword":
                damage = Random.Range(30, 50);
                break;
            case "Stick":
                damage = Random.Range(10, 20);
                break;
        }
        return damage;
    }

    int LuckCheck(int luck)
    {
        int luckCheck = luck + Random.Range(0, 10);
        return luckCheck;
    }

    void PlayerTurn()
    {
        Debug.Log(playerName + "'s turn!");
        Debug.Log(playerName + " HP:  " + playerCurrentHP);
        int damageToEnemy = DamageCalculator(); //calculate damage
        enemyCurrentHP = enemyCurrentHP - damageToEnemy; // player attacks enemy
        Debug.Log(playerName + " deals " + damageToEnemy + " damage!");
    }
    void EnemyTurn ()
    {
        Debug.Log(enemyName + "'s turn!");
        Debug.Log(enemyName + " HP:  " + enemyCurrentHP);
        int damageToPlayer = DamageCalculator(); //calculate damage
        playerCurrentHP = playerCurrentHP - damageToPlayer; // enemy attacks player
        Debug.Log(enemyName + " deals " + damageToPlayer + " damage!");
    }

    void CheckWinner()
    {
        if (playerCurrentHP <= 0 && enemyCurrentHP > 0) // if player is dead but enemy is alive
        {
            Debug.Log(enemyName + " Wins!");
        }
        else if (enemyCurrentHP <= 0 && playerCurrentHP > 0) // if enemy is dead but player is alive
        {
            Debug.Log(playerName + " Wins!");
        }
        else if (playerCurrentHP <= 0 && enemyCurrentHP <= 0) // if both are dead
        {
            Debug.Log("It's a tie!");
        }
        else // this is if someone manages to escape the fight with luck
        {
            Debug.Log("The battle has been canceled! Someone escaped!");
        }
    }
}
