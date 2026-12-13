using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameSystem : MonoBehaviour
{
    public GameObject UI;
    public TextMeshProUGUI scoreText;
    public GameObject firstStar;
    public GameObject secondStar;
    public GameObject thirdStar;
    public GameObject fourthStar;
    public GameObject fifthStar;
    
    public int score = 0;
    //public int highscore = PlayerPrefs.GetInt("Highscore", 0);
    public int difficult = 0;

    [Header("Spawn Settings")]
    [SerializeField] private GameObject firstEnemy;
    [SerializeField] private GameObject secondEnemy;
    [SerializeField] private GameObject thirdEnemy;
    [SerializeField] private Transform[] spawnPoints;

    [SerializeField] private float spawnInterval = 2f;
    private GameObject selectedEnemy;
    private int enemyOdds;
    private int maxUnits;

    public List<GameObject> activeUnits = new List<GameObject>();

    void Start()
    {
        if (UI != null) UI.SetActive(true);

        StartCoroutine(SpawnLoop());
    }

    // Update is called once per frame
    void Update()
    {
        ScoreUpdate();
    }

    void  ScoreUpdate()   
    {
        if (score >= 10)
        {
            difficult = 1;
            firstStar.SetActive(true);
        }

        if (score >= 50)
        {
            difficult = 2;
            secondStar.SetActive(true);
        }

        if (score >= 100)
        {
            difficult = 3;
            thirdStar.SetActive(true);
        }

        if (score >= 200)
        {
            difficult = 4;
            fourthStar.SetActive(true);
        }

        if (score >= 400)
        {
            difficult = 5;
            fifthStar.SetActive(true);
        }

        scoreText.text = "Score: " + score.ToString();
    }

    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            // Drop any units that have been destroyed with Destroy(gameObject)
            activeUnits.RemoveAll(unit => unit == null);

            if (difficult == 0)
            {
                maxUnits = 3;
            }
            else
            {
                maxUnits = difficult * 3;
            }

            if (activeUnits.Count < maxUnits)
            {
                SpawnUnit();
                Debug.Log("Unit Spawned");
            }

            yield return new WaitForSeconds(spawnInterval);
        }
    }

    private void SpawnUnit()
    {
        Transform chosenPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

        PickSpawnedUnity();

        GameObject spawnedUnit = Instantiate(selectedEnemy, chosenPoint.position, chosenPoint.rotation);
        activeUnits.Add(spawnedUnit);
    }

    private void PickSpawnedUnity()
    {
        enemyOdds = SpawnOdds();
        if (difficult == 0)
        {
            selectedEnemy = firstEnemy;
        }
        else if (difficult == 1)
        {
            if (enemyOdds < 60)
            {
                selectedEnemy = firstEnemy;
            }
            else
            {
                selectedEnemy = secondEnemy;
            }
        }
        else if (difficult == 2)
        {
            if (enemyOdds < 35)
            {
                selectedEnemy = firstEnemy;
            }
            else if (35 <= enemyOdds && enemyOdds < 70)
            {
                selectedEnemy = secondEnemy;
            }
            else
            {
                selectedEnemy = thirdEnemy;
            }
        }
        else if (difficult == 3)
        {
            if (enemyOdds < 25)
            {
                selectedEnemy = firstEnemy;
            }
            else if (25 <= enemyOdds && enemyOdds < 75)
            {
                selectedEnemy = secondEnemy;
            }
            else
            {
                selectedEnemy = thirdEnemy;
            }
        }
        else if (difficult == 4)
        {
            if (enemyOdds < 20)
            {
                selectedEnemy = firstEnemy;
            }
            else if (20 <= enemyOdds && enemyOdds < 60)
            {
                selectedEnemy = secondEnemy;
            }
            else
            {
                selectedEnemy = thirdEnemy;
            }
        }
        else if (difficult == 5)
        {
            if (enemyOdds < 10)
            {
                selectedEnemy = firstEnemy;
            }
            else if (10 <= enemyOdds && enemyOdds < 50)
            {
                selectedEnemy = secondEnemy;
            }
            else
            {
                selectedEnemy = thirdEnemy;
            }
        }
    }

    private int SpawnOdds()
    {
        return UnityEngine.Random.Range(1, 101);
    }
}
