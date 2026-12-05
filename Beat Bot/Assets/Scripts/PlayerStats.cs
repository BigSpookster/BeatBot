using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    // Fields that take from other scripts
    [SerializeField] private DeathScreenUI deathScreenUI;
    [SerializeField] private PlayerDeath playerDeath;

    // Variable fields that can be edited in Unity
    [SerializeField] private float baseMaxHealth;
    [SerializeField] private float healthPerUpgrade;
    [SerializeField] private float takeDamageCooldown;

    // Variables
    private float maxHealth;
    private float nextDamageTime = 0f;
    private float currentHealth;
    private float deathState = 0;
    

    //Shield Stuff
    private bool isShieldActive = false;

    // Death State & Health Bar
    private bool isDeadYet = false;
    public HealthBar healthBar;
    
    private void Start() 
    {
        // Set Player's health to max at the start of the game (Each upgrade increases health by 1)
        UpdateMaxHealth();
        
        // If the player already has a current health status, keep it
        if(GameSession.Instance.HasPlayerHealth)
        {
            currentHealth = GameSession.Instance.CurrentPlayerHealth;
        }
        // Otherwise, set health to max health and that's the current health status
        else
        {
            currentHealth = maxHealth;
            GameSession.Instance.SetPlayerHealth(currentHealth);
        }
        // Set Health Bar
        healthBar.SetSlider(currentHealth);
    }

    // Function - Updates Player's health when they take damage
    public void TakeDamage(float amount)
    {
        // If Statement - Check if damage was already taken
        if (isShieldActive || Time.time < nextDamageTime)
        {
            return;
        }
        // Update health, update player health in GameSession, then update health bar
                currentHealth -= amount;
        GameSession.Instance.SetPlayerHealth(currentHealth);
        healthBar.SetSlider(currentHealth);

        // Player cannot take damage for 1 second
        nextDamageTime = Time.time + takeDamageCooldown;
    }

    public void SetShieldActive(bool active)
    {
        isShieldActive = active;
    }

    public void Heal(float amount)
    {
        // Update health, update player health in GameSession, then update health bar
        currentHealth += amount;
        GameSession.Instance.SetPlayerHealth(currentHealth);
        healthBar.SetSlider(currentHealth);
    }

    private void Update()
    {
        // If Statement - Max Health Check (If player is already at max health, don't heal above)
        if(currentHealth > maxHealth) 
        {
            currentHealth = maxHealth;
        }

        // If Statement - Death State (If player health reaches 0, player is dead)
        if(currentHealth <= deathState && !isDeadYet) {
            Die();
        }
    }

    public void UpdateMaxHealth()
    {
        // Update max health based on # of health upgrades collected
        maxHealth = baseMaxHealth + (healthPerUpgrade * GameSession.Instance.HealthUpgradesCollected);

        // Update health bar to reflect max health
        healthBar.SetSliderMax(maxHealth);
    }

    private void Die() 
    {
        // Change death state to true
        isDeadYet = true;

        // Respawn the player at full health
        GameSession.Instance.SetPlayerHealth(maxHealth);
        
        // Deactivate player
        playerDeath.HandleDeath();

        // Show death screen
        deathScreenUI.ShowDeathScreen();
    }

}
