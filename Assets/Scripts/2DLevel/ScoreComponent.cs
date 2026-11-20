using UnityEngine;

public class ScoreComponent : MonoBehaviour
{
    public int scoreValueToAdd = 1;
    public bool is2DLevel = true;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (is2DLevel)
                collision.gameObject.GetComponent<PlayerStats>().AddScore(scoreValueToAdd);
            AudioManager.Instance.PlaySFX("coin");
            Destroy(this.gameObject);

        }
    }

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.CompareTag("Player"))
            if (!is2DLevel)
                collision.gameObject.GetComponent<PlayerStats3D>().AddScore(scoreValueToAdd);

        AudioManager.Instance.PlaySFX("coin");
        Destroy(this.gameObject);
    }

}
