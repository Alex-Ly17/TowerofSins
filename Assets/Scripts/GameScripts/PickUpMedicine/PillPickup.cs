using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PillPickup : MonoBehaviour
{
    [SerializeField] public PlayerHealthManager playerHealthManager;
    [SerializeField] public GameSystem gameSystem;
    [SerializeField] public PillSpawn pillSpawn;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] public AudioClip healSFX;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        playerHealthManager = playerObj.GetComponent<PlayerHealthManager>();
        gameSystem = playerObj.GetComponent<GameSystem>();
        pillSpawn = playerObj.GetComponent<PillSpawn>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Collect(other);
        }

        if (other.CompareTag("ThirdEnemy"))
        {
            if (gameSystem.score >= 20)
            {
                gameSystem.score -= 20;
            }
            Destroy(gameObject);
            pillSpawn.trySpawn = true;
            pillSpawn.medicineSpawned = false;
            Debug.Log("Enemy picked up: " + gameObject.name);
        }
    }

    private void Collect(Collider playerCollider)
    {
        Debug.Log("Picked up: " + gameObject.name);
        playerHealthManager.Heal(100);
        gameSystem.score += 50;

        AudioSource.PlayClipAtPoint(healSFX, transform.position);

        Destroy(gameObject);

        pillSpawn.trySpawn = true;
        pillSpawn.medicineSpawned = false;

    }
}
