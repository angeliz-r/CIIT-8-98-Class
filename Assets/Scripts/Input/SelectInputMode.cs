using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
public class SelectInputMode : MonoBehaviour
{
    public Canvas mainCanvas;
    public Button inputSystem;
    public Button inputManager;

    public GameObject playerIA;
    public GameObject playerIM;

    public void OnInputSystemClicked()
    {
        playerIA.SetActive(true);
        playerIM.SetActive(false);
        mainCanvas.enabled = false;

    }
    public void OnInputManagerClicked()
    {
        playerIA.SetActive(false);
        playerIM.SetActive(true);
        mainCanvas.enabled = false;
    }


}
