using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;
public class MainMenuController_UIToolkit : MonoBehaviour
{
    //THIS SCRIPT IS ATTACHED TO AN EMPY GAMEOBJECT WITH A UI DOCUMENT COMPONENT
    private VisualElement userInterface;
    private Button newGameButton, continueButton, exitButton;
    private Label saveStatus;

    private void Awake()
    {
        userInterface = GetComponent<UIDocument>().rootVisualElement;
    }
    private void OnEnable()
    {
        //Look for the UI button called NewGame
        newGameButton = userInterface.Q<Button>("NewGame");
        //Check for click on the button and run OnNewGameClicked function below
        newGameButton.clicked += OnNewGameClicked;

        continueButton = userInterface.Q<Button>("Continue");
        continueButton.clicked += OnContinueClicked;

        exitButton = userInterface.Q<Button>("Exit");
        exitButton.clicked += OnExitClicked;

        saveStatus = userInterface.Q<Label>("Status");
    }
    private void OnNewGameClicked()
    {
        saveStatus.text = ""; //clear save status text if there was any text
        PlayerPrefs.DeleteAll();//clear old data/playerprefs
        SceneManager.LoadScene("3DWORLD"); //load game level as a new game
        AudioManager.Instance.PlaySFX("button");
    }

    private void OnContinueClicked()
    {
        AudioManager.Instance.PlaySFX("select");
        //check if the plyer has level saved
        if (PlayerPrefs.HasKey("playerStarted3d")) //check if player had previous save data
        {
            saveStatus.text = ""; //clear save status text if there was any text
            SceneManager.LoadScene("3DWORLD");//load game level
        }
        else 
        {
            saveStatus.text = "No Save Game Found";
        }

    }

    private void OnExitClicked()
    {
        saveStatus.text = "";
        AudioManager.Instance.PlaySFX("select");
        Application.Quit();
    }
}
