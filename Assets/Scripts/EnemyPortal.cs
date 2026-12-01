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
        StartCoroutine(SpawnRoutine()); // ASÍ ES INDEPENDIENTE, NO NECESITA Update
    }

    IEnumerator SpawnRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval); // TIEMPO INICIAL DE DESCANSO

            // BORRA DE LA LISTA LOS ENEMIGOS DESTRUIDOS
            activeEnemies.RemoveAll(enemy => enemy == null); // RECORRE ELEMENTO A ELEMENTO

            if (activeEnemies.Count < maxActiveEnemies)
            {
                // INSTANCIA UN NUEVO ENEMIGO
                GameObject newEnemy = Instantiate(enemyPrefab, spawnPoint.position, spawnPoint.rotation);
                // LO SUMA A LA LISTA
                activeEnemies.Add(newEnemy);
            }
        }
    }
}