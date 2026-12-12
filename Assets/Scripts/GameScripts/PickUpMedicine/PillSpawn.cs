using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PillSpawn : MonoBehaviour
{
    [SerializeField] private GameObject pill;
    [SerializeField] private Transform[] spawnPoints;
    public bool trySpawn = false;
    public bool medicineSpawned = true;
    public Vector3 spawnPos;
    public float spawnInterval = 10f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Spawn();
    }

    void Update()
    {
        Spawning();
    }

    public void Spawn()
    {
        Transform chosenPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

        spawnPos = chosenPoint.position;
        spawnPos.y += 5f;

        GameObject spawnedUnit = Instantiate(pill, spawnPos, chosenPoint.rotation);

        medicineSpawned = true;
}

    private void Spawning()
    {
        if (trySpawn is true)
        {
            StartCoroutine(SpawnTime());
        }
    }

    private IEnumerator SpawnTime()
    {
        trySpawn = false;
        yield return new WaitForSeconds(spawnInterval);
        Spawn();
    }
}
