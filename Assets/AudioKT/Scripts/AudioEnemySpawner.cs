using UnityEngine;

public class AudioEnemySpawner : MonoBehaviour
{
    [SerializeField] private float _maxTime = 10f;
    [SerializeField] private GameObject _enemyPrefab;
    [SerializeField] private Transform[] _enemySpawnPoints;

    private float _timer;
    
    void Start()
    {
        _timer = _maxTime;
        Spawn();
    }

    
    void Update()
    {
        if (_timer > 0)
        {
            _timer -= Time.deltaTime;
        }

        if( _timer <= 0)
        {
            Spawn();
            _timer = _maxTime;
        }
    }

    private void Spawn()
    {
        GameObject newEnemy = Instantiate(_enemyPrefab);
        int index = Random.Range(0, _enemySpawnPoints.Length);
        newEnemy.transform.position = _enemySpawnPoints[index].position;
    }
}
