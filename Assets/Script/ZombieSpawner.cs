using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Wave
{
    public int walkerCount;
    public int runnerCount;
    public float timeBetweenSpawns = 2f;
}

public class ZombieSpawner : MonoBehaviour
{
    public GameObject walkingZombiePrefab;
    public GameObject runningZombiePrefab;


    public List<Wave> waves = new List<Wave>();
    public int currentWaveIndex = 0;
    public bool isSpawning = false;
    public float timeBetweenWaves = 15f;

    void Start()
    {
        InitializeWaves();
        StartNextWave();
    }

    void InitializeWaves()
    {
        waves.Add(new Wave
        {
            walkerCount = 8,
            runnerCount = 10,
            timeBetweenSpawns = 2.5f
        });

        waves.Add(new Wave
        {
            walkerCount = 20,
            runnerCount = 2,
            timeBetweenSpawns = 3f
        });

        waves.Add(new Wave
        {
            walkerCount = 18,
            runnerCount = 14,
            timeBetweenSpawns = 1.5f
        });

        waves.Add(new Wave
        {
            walkerCount = 20,
            runnerCount = 20,
            timeBetweenSpawns = 1.5f
        });
    }

    void StartNextWave()
    {
        if (currentWaveIndex < waves.Count)
        {
            Wave currentWave = waves[currentWaveIndex];
            StartCoroutine(SpawnWave(currentWave));
        }
        else
        {
            StartCoroutine(CheckForVictory());
        }
    }

    IEnumerator SpawnWave(Wave wave)
    {
        isSpawning = true;

        for (int i = 0; i < wave.walkerCount; i++)
        {
            SpawnWalker();
            yield return new WaitForSeconds(wave.timeBetweenSpawns);
        }

        for (int i = 0; i < wave.runnerCount; i++)
        {
            SpawnRunner();
            yield return new WaitForSeconds(wave.timeBetweenSpawns);
        }

        isSpawning = false;
        currentWaveIndex++;

        if (currentWaveIndex < waves.Count)
        {
            yield return new WaitForSeconds(timeBetweenWaves);
            StartNextWave();
        }
        else
        {
            StartCoroutine(CheckForVictory());
        }
    }

    IEnumerator CheckForVictory()
    {
        yield return new WaitForSeconds(2f);

        while (AreZombiesStillAlive())
        {
            yield return new WaitForSeconds(4f);
        }

        VictoryAchieved();
    }

    bool AreZombiesStillAlive()
    {
        GameObject[] zombies = GameObject.FindGameObjectsWithTag("Zombie");
        return zombies.Length > 0;
    }

    void VictoryAchieved()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("VictoryScene");
    }

    public void SpawnWalker()
    {
        SpawnZombie(walkingZombiePrefab, "WALKER");
    }

    public void SpawnRunner()
    {
        SpawnZombie(runningZombiePrefab, "RUNNER");
    }

    void SpawnZombie(GameObject zombiePrefab, string zombieType)
    {
        if (zombiePrefab != null)
        {
            GameObject zombie = Instantiate(zombiePrefab, transform.position, Quaternion.identity);

        }
        else
        {
        }
    }
}