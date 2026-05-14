using UnityEngine;
using System.Collections.Generic;


public class EnemyManager : MonoBehaviour
{
    [SerializeField]
    private Enemy enemyPF;
    private List<Enemy> enemies = new List<Enemy>();

    private void SpawnEnemy()
    {
        for(int i = 0; i < enemies.Count; i++)
        {
            if (!enemies[i].gameObject.activeSelf)
            {
                enemies[i].gameObject.SetActive(true);
                return;
            }    

        }

        Enemy enemy = Instantiate(enemyPF);
        enemies.Add(enemy);
    }
    
}
