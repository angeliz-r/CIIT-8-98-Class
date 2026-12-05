using TMPro;
using UnityEngine;

public class TimedButton : MonoBehaviour
{
    [SerializeField] private float timeLimit;
    [SerializeField] private GameObject[] HiddenObjects;
    [SerializeField] private TextMeshProUGUI timerNum;
    private float timer;
    private Animator animator;
    private bool startTime;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timer = timeLimit;
        timerNum.text = "";
        animator = GetComponent<Animator>();
        startTime = false;
        foreach (GameObject obj in HiddenObjects)
        {
            obj.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (startTime)
        {
            timer -= Time.deltaTime;
            timerNum.text = timer.ToString("0");
            ActivateButton();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            AudioManager.Instance.PlaySFX("key");
            animator.SetBool("IsPressed", true);
            startTime = true;
        }
    }

    private void ActivateButton()
    {
        foreach (GameObject obj in HiddenObjects)
        {
            obj.SetActive(true);
        }
        if (timer < 0)
        {                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                     
            AudioManager.Instance.PlaySFX("key");
            animator.SetBool("IsPressed", false);
            foreach (GameObject obj in HiddenObjects)
            {
                obj.SetActive(false);
            }
            startTime = false;
            timerNum.text = "";
            timer = timeLimit;
        }
    }
}
