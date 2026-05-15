using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    [SerializeField]
    private Gate GatePF;
    [SerializeField]
    private Obstacle ObstaclePF;
    [SerializeField]
    private float objectSpeed;
    [SerializeField]
    private Transform[] spawnPosArray;
    [SerializeField]
    private Transform ParentsObj;

    private List<Gate> gates = new List<Gate>();
    private List<Obstacle> obstacles = new List<Obstacle>();


    private void Start()
    {
        StartCoroutine(SpawnLine());
    }

    private IEnumerator SpawnLine()
    {
        while(true)
        {
            for (int i = 0; i < spawnPosArray.Length; i++)
            {
                int rand = Random.Range(0, 101);
                if(UiManager.Instance.CurTime>50&&rand<=40)
                {
                    SpawnGate(i);
                }
                else if (rand <= 25)
                {
                    SpawnGate(i);

                }
                else if (rand <= 50)
                {
                    SpawnObstacle(i);
                }

            }

            yield return new WaitForSeconds(5f);
        }

    }

    private void SpawnGate(int _i)
    {
        for(int i = 0;i<gates.Count;i++)
        {
            if(!gates[i].gameObject.activeSelf)
            {
                gates[i].gameObject.SetActive(true);
                gates[i].transform.position = spawnPosArray[_i].position;
                gates[i].ToForward(objectSpeed);
                return;
            }
                
        }
        Gate gate = Instantiate(GatePF,ParentsObj);
        gates.Add(gate);
        gate.transform.position = spawnPosArray[_i].position;
        gate.ToForward(objectSpeed);
    }

    private void SpawnObstacle(int _i)
    {
        for (int i = 0; i < obstacles.Count; i++)
        {
            if (!obstacles[i].gameObject.activeSelf)
            {
                obstacles[i].gameObject.SetActive(true);
                obstacles[i].transform.position = spawnPosArray[_i].position;
                obstacles[i].ToForward(objectSpeed);
                return;
            }

        }
        Obstacle obs = Instantiate(ObstaclePF, ParentsObj);
        obstacles.Add(obs);
        obs.transform.position = spawnPosArray[_i].position;
        obs.ToForward(objectSpeed);
    }


   

}
