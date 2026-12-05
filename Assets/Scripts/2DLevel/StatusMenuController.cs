using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
public class StatusMenuController : MonoBehaviour
{
    public TextMeshProUGUI statusText;
    public TextMeshProUGUI scoreText;
    public Image bg;
    public Button contnueBtn;
    public Button exitBtn;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreText.text = "Score: " + PlayerPrefs.GetInt("score2d").ToString();
        if (GameManager2D.Instance.isWin)
        {
            statusText.text = "You Win!";
            bg.color = Color.aliceBlue;
        }
        else
        {
            statusText.text = "You Lose!";
            bg.color = Color.paleVioletRed;
        }
    }
    public void OnContinueClicked()
    {
        AudioManager.Instance.PlaySFX("select");
        PlayerPrefs.DeleteAll();
        SceneManager.LoadScene("2DWORLD_MENU");
    }

    public void OnExitClicked()
    {
        AudioManager.Instance.PlaySFX("select");
        PlayerPrefs.DeleteAll();
        Application.Quit();
    }
}
