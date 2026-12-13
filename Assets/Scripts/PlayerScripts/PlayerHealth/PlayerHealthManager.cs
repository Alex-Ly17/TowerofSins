using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHealthManager : MonoBehaviour
{
    [Header("Scriptable Object Referece")]
    public PlayerHealthData healthData;
    public ThirdPersonController thirdPersonController;
    public GameOver gameOver;

    [Header("Custom Canvas Health Bar")]
    [SerializeField] private Image healthBarFill;
    [SerializeField] private TMP_Text healthLabel;

    void Start()
    {
        //GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        //gameOver = playerObj.GetComponent<GameOver>();

        healthData.playerCurrentHealth = healthData.playerMaxHealth;
        UpdateHealthUI();
    }

    public void TakeDamage(float damageAmount)
    {
        if (thirdPersonController.isDodging)
        {
            return;
        }

        // take amount of damage
        healthData.playerCurrentHealth = Mathf.Clamp(healthData.playerCurrentHealth - damageAmount, 0, 100);
        UpdateHealthUI();
    }

    public void Heal(float healAmount)
    {
        healthData.playerCurrentHealth = Mathf.Clamp(healthData.playerCurrentHealth + healAmount, 0, 100);
        UpdateHealthUI();
    }

    private void UpdateHealthUI()
    {
        healthLabel.text = $"{healthData.playerCurrentHealth}/{healthData.playerMaxHealth}";

        if (healthData.playerCurrentHealth > 0f)
        {
            float healthRatio = healthData.playerCurrentHealth / healthData.playerMaxHealth;
            healthBarFill.fillAmount = Mathf.Lerp(0f, 1f, healthRatio);
        }
        
        if (healthData.playerCurrentHealth <= 0f)
        {
            Debug.Log("a");
            gameOver.EndGame();
        }
    }
}
