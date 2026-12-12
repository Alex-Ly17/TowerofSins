using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthManager : MonoBehaviour
{
    [Header("Scriptable Object Referece")]
    public EnemyHealthData enemyHealthData;
    private float enemyCurrentHealth;
    private FirstEnemy firstEnemy;
    private SecondEnemy secondEnemy;
    private FlashOnHit flashOnHit;
    [SerializeField] public GameSystem gameSystem;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] public AudioClip[] audioClips;

    void Start()
    {
        enemyCurrentHealth = enemyHealthData.enemyMaxHealth;
        flashOnHit = GetComponent<FlashOnHit>();
        firstEnemy = GetComponent<FirstEnemy>();
        secondEnemy = GetComponent<SecondEnemy>();

        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
        {
            gameSystem = playerObj.GetComponent<GameSystem>();
        }
    }

    public void EnemyTakeDamage(float damageAmount)
    {
        // take amount of damage
        enemyCurrentHealth = Mathf.Clamp(enemyCurrentHealth - damageAmount, 0, enemyHealthData.enemyMaxHealth);

        flashOnHit.OnHit();
        int randomIndex = Random.Range(0, audioClips.Length);
        audioSource.PlayOneShot(audioClips[randomIndex]);

        if (enemyCurrentHealth == 0)
        {
            Destroy(gameObject);
            gameSystem.score += 10;
        }

        if (firstEnemy != null)
        {
            firstEnemy.OnAttacked();
        }

        if (secondEnemy != null)
        {
            secondEnemy.OnAttacked();
        }
    }
}
