using UnityEngine;
using System.Collections;

public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance;

    [Header("Path")]
    public Transform pathParent;

    [Header("Waves")]
    public WaveData[] waves;
    private int currentWave = 0;
    private int enemiesAlive = 0;
    private bool spawning = false;

    private Transform[] waypoints;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        waypoints = new Transform[pathParent.childCount];
        for (int i = 0; i < pathParent.childCount; i++)
            waypoints[i] = pathParent.GetChild(i);

        StartCoroutine(StartWave());
    }

    IEnumerator StartWave()
    {
        yield return new WaitForSeconds(2f);
        SpawnWave(waves[currentWave]);
    }

    void SpawnWave(WaveData wave)
    {
        spawning = true;
        StartCoroutine(SpawnEnemies(wave));
    }

    IEnumerator SpawnEnemies(WaveData wave)
    {
        UIManager.Instance.UpdateWaveText(currentWave + 1, waves.Length);

        for (int i = 0; i < wave.enemyCount; i++)
        {
            SpawnEnemy(wave.enemyPrefab);
            yield return new WaitForSeconds(wave.spawnInterval);
        }
        spawning = false;
    }

    void SpawnEnemy(GameObject prefab)
    {
        GameObject go = Instantiate(prefab, waypoints[0].position, Quaternion.identity);
        go.transform.SetParent(GameObject.Find("Enemies").transform);
        Enemy enemy = go.GetComponent<Enemy>();
        enemy.Initialize(waypoints);
        enemiesAlive++;
    }

    public void OnEnemyDied()
    {
        enemiesAlive--;
        CheckWaveComplete();
    }

    void CheckWaveComplete()
    {
        if (spawning || enemiesAlive > 0) return;

        currentWave++;
        if (currentWave >= waves.Length)
        {
            GameManager.Instance.GoToNextLevel();
            return;
        }

        StartCoroutine(StartWave());
    }
}

[System.Serializable]
public class WaveData
{
    public GameObject enemyPrefab;
    public int enemyCount = 5;
    public float spawnInterval = 1f;
}