using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    public Canvas mainCanvas;
    public Button newGameBtn;
    public Button contnueBtn;
    public Button exitBtn;

    public TextMeshProUGUI SaveStatusText;


    public void Start()
    {
        SaveStatusText.text = "";
    }
    public void OnNewGameClicked()
    {
        AudioManager.Instance.PlaySFX("select");
        SaveStatusText.text = "";
        PlayerPrefs.DeleteAll();//clear old data/playerprefs
        SceneManager.LoadScene("2DWORLD"); //load game level as a new game
    }

    public void OnContinueClicked()
    {
        AudioManager.Instance.PlaySFX("select");
        //check if the plyer has level saved
        if (PlayerPrefs.HasKey("playerStarted2d")) //check if player had previous save data
        {
            SceneManager.LoadScene(1); //load the platformer 2d world
        }
        else
        {
            SaveStatusText.text = "No Save Game Found";
        }
    }

    public void OnExitClicked()
    {
        AudioManager.Instance.PlaySFX("select");
        Application.Quit();
    }

}
