using System;
using UnityEngine;
using TMPro;

public class PlayerStats3D : MonoBehaviour
{
    [SerializeField] float playerHP = 100f;
    [SerializeField] int playerScore = 0;
    public TextMeshProUGUI HPNum;
    public TextMeshProUGUI scoreNum;
    public bool IsAlive()
    {
        if (playerHP > 0)
            return true;
        else
            return false;
    }

    private void Start()
    {
        scoreNum.text = "Score: " + playerScore.ToString();
        HPNum.text = "HP: " + playerHP.ToString() + "/100";

    }
    public void AddScore(int score)
    {
        playerScore = playerScore + score;
        scoreNum.text = "Score: " + playerScore.ToString();
        PlayerPrefs.SetInt("score3d", playerScore);
    }
    public void DamagePlayer(int damage)
    {
        playerHP = playerHP - damage;
        PlayerPrefs.SetFloat("HP3D", playerHP);
        HPNum.text = "HP: " + playerHP.ToString() + "/100";
    }

    public void HealPlayer(int heal)
    {
        playerHP = playerHP + heal;
        PlayerPrefs.SetFloat("HP3D", playerHP);
        HPNum.text = "HP: " + playerHP.ToString() + "/100";
    }

    public int GetScore()
    {
        return playerScore;
    }
    public float GetHP()
    {
        return playerHP;
    }

    public void SetHP(int life)
    {
        playerHP = life;
        PlayerPrefs.SetFloat("HP3D", playerHP);
    }
}
