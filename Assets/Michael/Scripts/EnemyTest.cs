using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyTest : MonoBehaviour
{
    float xBegin = -18.82f;
    float xEnd = 5.96f;
    float zBegin = -9.34f;
    float zEnd = 20.18f;

    float randomx;
    float randomz;
    Vector3 waypoint;

    NavMeshAgent enemyAgent;

    private void Awake()
    {
        enemyAgent = GameObject.FindGameObjectWithTag("PlayerTest").GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        InvokeRepeating("RandomizeWaypoint", 1, 4);
    }
    private void Update()
    {
        enemyAgent.SetDestination(waypoint);
    }
    void RandomizeWaypoint()
    {
        randomx = Random.Range(xBegin, xEnd);
        randomz = Random.Range(zBegin, zEnd);
        waypoint = new Vector3(randomx, transform.position.y, randomz);
    }

}
