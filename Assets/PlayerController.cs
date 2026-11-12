// PlayerController.cs
// Specifically for the player game object and it's movement
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 10f;
    public float gravity = -67f; 
    public float jumpHeight = 5f;

    [Header("Health settings")]
    public int maxHealth = 3;
    public float invulnerabilityDuration = 1f;
    public float fallDeathY = -10f;
    private int currentHealth;
    private float nextDamageTime;
    private bool isDead = false;
    public UIManager uiManager;

    private CharacterController controller;
    private float verticalVelocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        currentHealth = maxHealth;
        uiManager.UpdateHealthDisplay(currentHealth); // no need to display max health
    }

    void Update()
    {
        // Death check
        if (transform.position.y < fallDeathY)
        {
            Die();
            return;
        }
        if (isDead) return;
        
        if (Keyboard.current == null) return;

        // Movement
        float x = 0f;
        float z = 0f;

        if (Keyboard.current.aKey.isPressed) x = -2f;
        if (Keyboard.current.dKey.isPressed) x = 2f;
        if (Keyboard.current.wKey.isPressed) z = 2f;
        if (Keyboard.current.sKey.isPressed) z = -2f;

        Vector3 movement = new Vector3(x, 0f, z).normalized * moveSpeed;

        if (controller.isGrounded)
        {
            if (verticalVelocity < 0f) verticalVelocity = -2f;

            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
                SFXManager.Instance.Play(SFXManager.Instance.playerJump);
            }
        }

        verticalVelocity += gravity * Time.deltaTime;
        movement.y = verticalVelocity;

        controller.Move(movement * Time.deltaTime);
    }

    public void TakeDamage()
    {
        if (isDead) return;
        if (Time.time < nextDamageTime) return; // Prevent repeated damage. Brief invulnerability
        currentHealth--;
        SFXManager.Instance.Play(SFXManager.Instance.playerHit);
        uiManager.UpdateHealthDisplay(currentHealth);
        nextDamageTime = Time.time + invulnerabilityDuration;
        Debug.Log("Damaged. Current HP: " + currentHealth + "/" + maxHealth);
        if (currentHealth <= 0) Die();
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;
        Debug.Log("DIED");
        SFXManager.Instance.Play(SFXManager.Instance.playerDeath);
        controller.enabled = false;
        uiManager.ShowGameOver(false); // won = false
    }

    // called by jump pad
    public void Bounce()
    {
        verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity) * 2f;
    }
}
