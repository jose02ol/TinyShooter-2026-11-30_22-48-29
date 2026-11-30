using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField]
    private GameObject _enemyPrefab;

    [SerializeField]
    private Transform _spawnPoint;

    [SerializeField]
    private float _spawnRate = 5f;

    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(_spawnRate);

            Instantiate(_enemyPrefab, _spawnPoint.position, _spawnPoint.rotation);
        }
    }

    public void DisableSpawner()
    {
        StopAllCoroutines();
        Debug.Log("Generador de enemigos desactivado");
    }
}
