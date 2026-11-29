using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int health = 100;

    public AudioClip hitSFX;
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Damage") 
        {
            DecreaseHealth(10); //if collider wirh object that deals damage, decrease health (by 10 points)
        }
    }

    
    private void DecreaseHealth(int decreaseAmount)
    {
        health -= decreaseAmount;
        PlayerLook.Instance.AddShake(0.1f, 0.25f); //When player looses health, screen shake will last 0.1 seconds with a mgnitude of 0.25
        UIManager.Instance.InstantiateHitUI();
        AudioManager.Instance.PlaySFX(hitSFX);
        UIManager.Instance.SetHealthValue(health);

        if (health <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Time.timeScale = 0f;
        UIManager.Instance.EnableDeathUI();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
