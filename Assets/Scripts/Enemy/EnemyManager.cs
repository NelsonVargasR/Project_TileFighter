using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    public static EnemyManager Instance { get; private set; }

    [Header("Spawning")]
    public GameObject _enemyPrefab;
    public int _totalEnemies = 10;
    public float _spawnInterval = 1f;
    public Vector2Int[] _spawnGridPositions;

    [Header("Pooling")]
    public int _poolSize = 10;

    private Queue<GameObject> _pool = new Queue<GameObject>();

    private int _spawnedCount = 0;
    private int _aliveCount = 0;

    [Header("UI")]
    public TMP_Text _enemiesLeftText;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        InitializePool();
    }

    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    void InitializePool()
    {
        for (int i = 0; i < _poolSize; i++)
        {
            GameObject obj = Instantiate(_enemyPrefab);
            obj.SetActive(false);
            _pool.Enqueue(obj);
        }
    }

    IEnumerator SpawnRoutine()
    {
        while (_spawnedCount < _totalEnemies)
        {
            SpawnEnemy();
            yield return new WaitForSeconds(_spawnInterval);
        }
    }

    void SpawnEnemy()
    {
        if (_spawnGridPositions.Length == 0) return;

        // find a valid grid position
        Vector2Int spawnGrid = GetValidSpawnPosition();
        if (spawnGrid == Vector2Int.one * int.MinValue) return;

        GameObject enemy = GetFromPool();
        enemy.transform.position = new Vector3(spawnGrid.x, spawnGrid.y, 0);

        EnemyBase baseEnemy = enemy.GetComponent<EnemyBase>();
        if (baseEnemy != null)
        {
            baseEnemy.ResetState(spawnGrid);
        }

        enemy.SetActive(true);
        GridManager.Instance.Register(spawnGrid, enemy);
        _spawnedCount++;
        _aliveCount++;
        UpdateUI();
    }

    Vector2Int GetValidSpawnPosition()
    {
        // try multiple times to avoid infinite loops
        for (int i = 0; i < 10; i++)
        {
            Vector2Int candidate = _spawnGridPositions[Random.Range(0, _spawnGridPositions.Length)];

            if (!GridManager.Instance.IsOccupied(candidate))
            {
                return candidate;
            }
        }

        return Vector2Int.one * int.MinValue; // fail case
    }

    GameObject GetFromPool()
    {
        if (_pool.Count > 0)
        {
            return _pool.Dequeue();
        }

        // fallback if pool too small
        return Instantiate(_enemyPrefab);
    }

    public void ReturnToPool(GameObject obj)
    {
        obj.SetActive(false);
        _pool.Enqueue(obj);
    }

    public void OnEnemyDied(GameObject enemy, Vector2Int gridPos)
    {
        _aliveCount--;
        UpdateUI();

        GridManager.Instance.Unregister(gridPos);

        ReturnToPool(enemy);

        if (_aliveCount <= 0 && _spawnedCount >= _totalEnemies)
        {
            GameManager01.Instance?.LevelWin();
        }
    }

    void UpdateUI()
    {
        if (_enemiesLeftText == null) return;

        int remaining = _totalEnemies - (_spawnedCount - _aliveCount);
        remaining = Mathf.Max(0, remaining);

        _enemiesLeftText.text = $"Enemies Left: {_aliveCount}";
    }
}