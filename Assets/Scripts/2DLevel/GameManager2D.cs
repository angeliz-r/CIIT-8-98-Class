using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UIElements;

public class GameManager2D : MonoBehaviour
{
    public static GameManager2D Instance;
    public PlayerStats playerStatus;
    public bool isWin;
    private void OnEnable()
    {
        Instance = this; //create a running instance of Sample Game Manager
    }
    private void Awake()
    {
        //when game level is loaded, check if there is existing playerprefs
        if (!IsNewGame())
            LoadGame(); //if it is not a new game, load the existing playerprefs data
        else if (IsNewGame())
            PlayerPrefs.SetInt("playerStarted2d", 1); // 1 in this context means TRUE
    }

    void LoadGame()
    {
        //get save data
        int score = PlayerPrefs.GetInt("score2d", 0); //if score does not exist, default to 0
        playerStatus.SetScore(score);
        int lives = PlayerPrefs.GetInt("lives2d", 0); //if lives does not exist, default to 0
        playerStatus.SetLife(lives);
        if (playerStatus.GetLives() <= 0) //if player died, reset values
        {
            playerStatus.SetLife(3);
            playerStatus.SetScore(0);
        }
    }

    public bool IsNewGame()
    {
        if (PlayerPrefs.HasKey("playerStarted2d"))
        {
            return false; //load the game if playerStarted key does not exist
        }
        else
        {
            return true;
        }
    }

    public bool GameOver ()
    {
        if (playerStatus.GetLives() <= 0)
        {
            //sfx
            AudioManager.Instance.PlaySFX("death");
            //lose
            //set win/lose status
            isWin = false;
            SceneManager.LoadScene("2DWORLD_STATUS"); // go back to the main menu
            return true;
        }
        else
        {
            return false;
        }
    }

    public void WinGame()
    {
        isWin = true;
        SceneManager.LoadScene("2DWORLD_STATUS");
    }
}
