using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class PlayerStats : MonoBehaviour
{
    public GameManager2D gameManager;
    public TextMeshProUGUI livesNum;
    public TextMeshProUGUI coinsNum;
    [SerializeField] int playerScore = 0;
    [SerializeField] int playerLives = 3;
    public PostProcessManager postProcessManager;

    private Animator animator;
    private SpriteRenderer spriteRenderer;
    [SerializeField] float hitCooldown = 1f;
    private float timer;
    private bool playerIsHit = false;

    private void Start()
    {
        //initialize
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        //iitialize text
        coinsNum.text = "Coins: " + playerScore.ToString();
        livesNum.text = "Lives: " + playerLives.ToString();

    }

    public void DamageCooldown(float delay)
    {
        CancelInvoke(nameof(TemporaryImmunity));
        Invoke(nameof(TemporaryImmunity), delay);
    }

    public void TemporaryImmunity()
    {
        if (playerIsHit)
        {
            Debug.Log("player hit!");
            animator.SetBool("IsHit", false);
            Color currentColor = spriteRenderer.color;
            currentColor.a = Mathf.Clamp01(1f);
            spriteRenderer.color = currentColor;
            playerIsHit = false;
        }
    }
    public void AddScore(int score)
    {
        playerScore = playerScore + score;
        coinsNum.text = "Coins: " + playerScore.ToString();
        PlayerPrefs.SetInt("score2d", playerScore);
    }
    public void DamagePlayer(int damage)
    {
        if (!playerIsHit)
        {
            playerLives = playerLives - damage;
            AudioManager.Instance.PlaySFX("hurt");
            PlayerPrefs.SetInt("lives2d", playerLives);
        }

        //make temp invulnerable state and animate after getting hit
        animator.SetBool("IsHit", true);
        Color currentColor = spriteRenderer.color;
        currentColor.a = Mathf.Clamp01(0.5f);
        spriteRenderer.color = currentColor;
        playerIsHit = true;
        DamageCooldown(hitCooldown);

        if (playerLives == 1)
        {
            postProcessManager.SetDangerPostProcess(true);
        }
        else
        {
            postProcessManager.SetDangerPostProcess(false);
        }

        gameManager.GameOver(); // check if game over
        livesNum.text = "Lives: " + playerLives.ToString(); //update UI
    }

    public void HealPlayer (int heal)
    {
        playerLives = playerLives + heal;
        PlayerPrefs.SetInt("lives2d", playerLives);
        livesNum.text = "Lives: " + playerLives.ToString();
    }

    public int GetScore ()
    {
        return playerScore;
    }
    public int GetLives ()
    {
        return playerLives;
    }

    public void SetScore (int score)
    {
        playerScore = score;
        PlayerPrefs.SetInt("score2d", playerScore);
        coinsNum.text = "Coins: " + playerScore.ToString();
        livesNum.text = "Lives: " + playerLives.ToString();
    }
    public void SetLife(int life)
    {
        playerLives = life;
        PlayerPrefs.SetInt("lives2d", playerLives);
        livesNum.text = "Lives: " + playerLives.ToString();
    }
}
