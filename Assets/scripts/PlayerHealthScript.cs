using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void Die()
    {
        // Trigger death animation
        animator.SetTrigger("Die");

        // Disable movement and collisions so player can't move
        GetComponent<PlayerMovement>().enabled = false;
        GetComponent<Collider2D>().enabled = false;

        // Call the GameOverManager to show the screen and freeze time slightly after
        GameOverManager.Instance.ShowGameOver();
    }
}
