using UnityEngine;

public class pipeSpawner : MonoBehaviour
{
    [SerializeField] private float _minY = -0.5f;  
    [SerializeField] private float _maxY = 0.5f;   
    [SerializeField] private GameObject _pipe;
    [SerializeField] private float _spawnDistance = 3f;

    private Transform _lastPipe;

    void Start()
    {
        SpawnPipe();
    }

    void Update()
    {
        if (_lastPipe == null) return;

        if (_lastPipe.position.x < transform.position.x - _spawnDistance)
        {
            SpawnPipe();
        }
    }

    private void SpawnPipe()
    {
        float randomY = Random.Range(_minY, _maxY);

        Vector3 spawnPos = new Vector3(transform.position.x, randomY, transform.position.z);

        GameObject pipe = Instantiate(_pipe, spawnPos, Quaternion.identity);
        _lastPipe = pipe.transform;
    }
}
