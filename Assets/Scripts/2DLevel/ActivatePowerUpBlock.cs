using UnityEngine;

public class ActivatePowerUpBlock : MonoBehaviour
{
    public Sprite usedBlock;
    public bool isJump, isLife;
    public SpriteRenderer spriteRenderer; 
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {

            //change state of object
            spriteRenderer.sprite = usedBlock;
            if (isLife)
            {
                collision.gameObject.GetComponent<PlayerStats>().HealPlayer(1);
                AudioManager.Instance.PlaySFX("powerup");
            }
            if (isJump)
            {
                collision.gameObject.GetComponent<PlayerMovement2D>().ToggleDoubleJump(true);
                AudioManager.Instance.PlaySFX("jumpup");
            }
            Destroy(this.gameObject);
        }
    }
}
