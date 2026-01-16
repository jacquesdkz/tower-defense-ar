using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    [Header("Références")]
    [SerializeField] private GameObject spawnerLimit;
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform target;

    [Header("Spawn Settings")]
    [SerializeField] private float spawnInterval = 2f;

    private Coroutine spawnCoroutine;
    private List<GameObject> spawnedEnemies = new List<GameObject>();

    private void OnEnable()
    {
        EventManager.StartListening("EnemyDied", OnEnemyDied);
    }

    private void OnDisable()
    {
        EventManager.StopListening("EnemyDied", OnEnemyDied);
    }

    public void Start()
    {
        if (enemyPrefab == null || spawnerLimit == null)
        {
            Debug.LogWarning("EnemySpawner : Préfab ou limite non assigné !");
            return;
        }

        spawnCoroutine = StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        while (true)
        {
            Spawn();
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    private void Spawn()
    {
        float rayon = Vector3.Distance(transform.position, spawnerLimit.transform.position);
        float angle = Random.Range(0f, 2f * Mathf.PI);

        Vector3 spawnPosition = transform.position + new Vector3(
            Mathf.Cos(angle) * rayon,
            0f,
            Mathf.Sin(angle) * rayon
        );

        spawnPosition.y = spawnerLimit.transform.position.y;

        GameObject enemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
        spawnedEnemies.Add(enemy);

        EnemyBehaviour eb = enemy.GetComponent<EnemyBehaviour>();
        if (eb != null)
            eb.SetTarget(target);
    }

    public void Stop()
    {
        if (spawnCoroutine != null)
            StopCoroutine(spawnCoroutine);

        spawnCoroutine = null;
    }

    public void Reset()
    {
        Stop();

        for (int i = spawnedEnemies.Count - 1; i >= 0; i--)
        {
            if (spawnedEnemies[i] != null)
                Destroy(spawnedEnemies[i]);
        }

        spawnedEnemies.Clear();
    }

    public void UnregisterEnemy(GameObject enemy)
    {
        spawnedEnemies.Remove(enemy);
    }

    private void OnEnemyDied(EventParam e)
    {
        if (e is EParamEnemy enemyParam)
        {
            UnregisterEnemy(enemyParam.enemy.gameObject);
        }
    }


}
