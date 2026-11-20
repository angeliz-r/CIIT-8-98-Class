using UnityEngine;
using UnityEngine.TextCore.Text;

public class RefactoredBS : MonoBehaviour
{
    //initialize characters
    public Character player;
    public Character enemy;

    //initialize public variables
    public int luckThreshold = 30;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //initializing characters and randomize their weapons
        player = new Character("Player", 200, 22, WeaponRandomizer());
        enemy = new Character("Enemy", 200, 15, WeaponRandomizer());

        Debug.Log("The battle begins! The characters' weapons have been randomly selected.");
        Debug.Log("The battle is between " + player.charName + " weilding a " + player.weapon.weaponName + " and " + enemy.charName + " weilding a " + enemy.weapon.weaponName);

        //battle loops
        while (!CheckBattleStatus(player, enemy)) //check if both are still alive
        {
            LogHP();
            DetermineAction(player, enemy);
            DetermineAction(enemy, player);
        }

        CheckWinner();
    }

    void DetermineAction(Character npc1, Character npc2)
    {
        npc1.Attack(); // delcare attack first
        if (CheckCharLuck(npc2.charLuck) > luckThreshold) //if npc2 is lucky, dodge the attack
        {
            npc2.Dodge(npc1);
        }
        else if (CheckCharLuck(npc1.charLuck) < luckThreshold - 15) //if npc1 is very unlucky, freeze up and do not attack
        {
            npc1.FreezeUp();
        }
        else // hit if nothing else worked in the luck threshold
        {
            npc1.weapon.Use();
            npc2.charCurrentHP -= npc1.weapon.DamageCalculation();
        }
    }

    //this is a randomizer that initializes a weapon for the characters
    Weapon WeaponRandomizer()
    {
        Axe axe;
        Gun gun;
        Sword sword;
        int weaponSelect = Random.Range(0, 2);
        switch (weaponSelect)
        {
            case 0:
                axe = new Axe("Axe", "Two-Handed", 30, 50);
                return axe;

            case 1:
                gun = new Gun("Gun", "Ranged", 30, 80, 5);
                return gun;
            case 2:
                sword = new Sword("Sword", "One-Handed", 20, 60);
                return sword;
            default:
                gun = new Gun("Gun", "Ranged", 50, 70, 10);
                return gun;
        }

    }

    //this randomizes the player luck adding from the player luck stat
    int CheckCharLuck(int luckVal)
    {
        int luck = Random.Range(0, luckVal + 10);
        return luck;
    }

    //this checks if any of the npcs are dead
    bool CheckBattleStatus(Character npc1, Character npc2)
    {
        bool isBattleEnd;
        if (npc1.charCurrentHP <= 0 || npc2.charCurrentHP <= 0)
            isBattleEnd = true;
        else
            isBattleEnd = false;

        return isBattleEnd;
    }

    //this logs the HP of each npc
    void LogHP()
    {
        Debug.Log("__________________________________");
        Debug.Log(player.charName + "'s Health: " + player.charCurrentHP + "/" + player.charHP);
        Debug.Log(enemy.charName + "'s Health: " + enemy.charCurrentHP + "/" +  enemy.charHP);
        Debug.Log("__________________________________");
    }
    //determines the winner at the end of the battle
    void CheckWinner()
    {
        //determine the winner
        Debug.Log("__________________________________");
        if (player.charCurrentHP <= 0 && enemy.charCurrentHP <= 0)
        {
            Debug.Log("Both have lost!");
        }
        else if (player.charCurrentHP <= 0 && enemy.charCurrentHP > 0)
        {
            Debug.Log(enemy.charName + " has won!");
        }
        else if (enemy.charCurrentHP <= 0 && player.charCurrentHP > 0)
        {
            Debug.Log(player.charName + " has won!");
        }
        else
        {
            Debug.Log("It's a tie!");
        }
            Debug.Log("__________________________________");
    }
}
