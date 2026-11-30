using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyPortal : MonoBehaviour
{
    [SerializeField] GameObject enemyPrefab;
    [SerializeField] Transform spawnPoint;
    [SerializeField] float spawnInterval = 5f;
    [SerializeField] int maxActiveEnemies = 3;

    // LISTA DE ENEMIGOS VIVOS CREADOS POR ESTE PORTAL
    // FUNCIONA COMO UN ARRAY DINÁMICO QUE VA CRECIENDO
    private List<GameObject> activeEnemies = new List<GameObject>();

    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);

            // BORRA DE LA LISTA LOS ENEMIGOS DESTRUIDOS
            activeEnemies.RemoveAll(enemy => enemy == null);

            if (activeEnemies.Count < maxActiveEnemies)
            {
                GameObject newEnemy = Instantiate(enemyPrefab, spawnPoint.position, spawnPoint.rotation);
                activeEnemies.Add(newEnemy);
            }
        }
    }
}