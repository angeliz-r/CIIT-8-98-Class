using UnityEngine;

public class TriggerEvents : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Entered trigger zone");
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        Debug.Log("Stayed in trigger zone");

    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        Debug.Log("Exited trigger zone");

    }
}
