using UnityEngine;
using System.Collections.Generic;
using System.Collections;


public class EnemyManager : MonoBehaviour
{
    [SerializeField]
    private Enemy[] enemyPFs;
    private List<Enemy> enemies = new List<Enemy>();
    private List<Enemy> bosses = new List<Enemy>();

    private void SpawnEnemy()
    {
        Vector3 pos = transform.position;
        for (int i = 0; i < enemies.Count; i++)
        {
            if (!enemies[i].gameObject.activeSelf)
            {
                enemies[i].gameObject.SetActive(true);
                pos.x = Random.Range(-6.5f, 6.5f);
                enemies[i].transform.position = pos;
                return;
            }    

        }

        Enemy enemy = Instantiate(enemyPFs[0]);
        pos.x = Random.Range(-6.5f, 6.5f);
        enemy.transform.position = pos;
        enemies.Add(enemy);
    }

    private void SpawnBoss()
    {
        Vector3 pos = transform.position;
        for (int i = 0; i < bosses.Count; i++)
        {
            if (!bosses[i].gameObject.activeSelf)
            {
                bosses[i].gameObject.SetActive(true);
                pos.x = Random.Range(-6.5f, 6.5f);
                bosses[i].transform.position = pos;
                return;
            }

        }

        Enemy boss = Instantiate(enemyPFs[1]);
        pos.x = Random.Range(-6.5f, 6.5f);
        boss.transform.position = pos;
        bosses.Add(boss);
    }

    private IEnumerator SpawnCorou()
    {
        while(true)
        {
            yield return new WaitForSeconds(7f);
            int enemyNum = 0;
            if (UiManager.Instance.CurTime > 40f)
                enemyNum = Random.Range(1,4);
            else
                enemyNum = Random.Range(10,21);
            for(int i=0; i < enemyNum; i++)
                SpawnEnemy();

            if(UiManager.Instance.CurTime<30f)
            {
                for(int i=0; i<GameData.difficultyMultiplyer;i++)
                    SpawnBoss();
            }
                
            
        }

        
    }

    private void Start()
    {
        StartCoroutine(SpawnCorou());
    }

}
