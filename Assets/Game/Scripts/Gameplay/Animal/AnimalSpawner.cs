using UnityEngine;

public class AnimalSpawner : MonoBehaviour
{
    [SerializeField] private Animal[] _animalPrefabs;
    [SerializeField] private float _spawnInterval = 2f;
    [SerializeField] private int _spawnCountPerInterval = 1;
    [SerializeField] private float _spawnRangeX = 8f;
    [SerializeField] private ScoreManager _scoreManager;

    private float _spawnTimer;
    private bool _isSpawning = true;

    public void StartSpawning()
    {
        _isSpawning = true;
        _spawnTimer = 0f;
    }

    public void StopSpawning()
    {
        _isSpawning = false;
    }

    private void Update()
    {
        if (!_isSpawning)
        {
            return;
        }

        _spawnTimer -= Time.deltaTime;
        bool isReady = _spawnTimer <= 0f;
        if (!isReady)
        {
            return;
        }

        for (int i = 0; i < _spawnCountPerInterval; i++)
        {
            SpawnAnimal();
        }

        _spawnTimer = _spawnInterval;
    }

    private void SpawnAnimal()
    {
        Animal prefab = _animalPrefabs[Random.Range(0, _animalPrefabs.Length)];
        float offsetX = Random.Range(-_spawnRangeX, _spawnRangeX);
        Vector3 spawnPosition = transform.position + transform.right * offsetX;
        Animal animal = Instantiate (prefab, spawnPosition, transform.rotation);
        animal.Init(_scoreManager);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 leftEdge = transform.position - transform.right * _spawnRangeX;
        Vector3 rightEdge = transform.position + transform.right * _spawnRangeX;
        Gizmos.DrawLine(leftEdge, rightEdge);
    }
}
