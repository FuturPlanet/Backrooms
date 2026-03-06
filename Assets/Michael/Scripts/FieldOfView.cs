using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class FieldOfView : MonoBehaviour
{
    public LayerMask whatIsGround;
    public float FollowRadius;
    public float viewRadius;
    public float tooCloseRadius;
    [Range(0, 360)]
    public float viewAngle;
    [HideInInspector]
    public List<Transform> visibleTargets = new List<Transform>();

    public LayerMask targetMask;
    public LayerMask obstacleMask;

    bool foundPlayer           = false;
    bool followPlayer          = false;
    bool playerInChaseRange    = false;
    bool playerInTooCloseRange = false;
    bool walkPointSet          = false;

    NavMeshAgent enemyAgent;

    Vector3 currentPlayerPos;
    [SerializeField]
    float xBegin, xEnd, zBegin, zEnd;
    float     randomX;
    float     randomZ;

    Vector3   waypoint;
    Transform player;
    private void Awake()
    {
        enemyAgent = GameObject.FindGameObjectWithTag("EnemyTest").GetComponent<NavMeshAgent>();
        player     = GameObject.FindGameObjectWithTag("PlayerTest").GetComponent<Transform>();
    }
    private void Start()
    {
        StartCoroutine("FindTargetsWithDelay", 0.2f);
        InvokeRepeating("RandomizeWaypoint", 1, 4);
    }
    private void Update()
    {
        playerInChaseRange    = Physics.CheckSphere(transform.position, FollowRadius, targetMask);
        playerInTooCloseRange = Physics.CheckSphere(transform.position, tooCloseRadius, targetMask);

        if (!foundPlayer && !followPlayer &&!playerInTooCloseRange)
        {
            Patrolling();
        }
        else
        {
            if (playerInTooCloseRange)
            {
                enemyAgent.SetDestination(player.transform.position);
            }
            else if (playerInChaseRange)
            {
                currentPlayerPos = player.transform.position;
                enemyAgent.SetDestination(player.transform.position);
            }
            else
            {
                enemyAgent.SetDestination(currentPlayerPos);
                if (Vector3.Distance(transform.position, currentPlayerPos) < 1)
                {
                    followPlayer = false;
                    foundPlayer = Physics.CheckSphere(transform.position, viewRadius, targetMask);
                }
            }
        }
    }
    IEnumerator FindTargetsWithDelay(float Delay)
    {
        while (true)
        {
            yield return new WaitForSeconds(Delay);
            FindVisibleTargets();
        }
    }
    void FindVisibleTargets()
    {
        visibleTargets.Clear();
        Collider[] targetsInViewRadius = Physics.OverlapSphere(transform.position, viewRadius, targetMask);

        for (int i = 0; i < targetsInViewRadius.Length; i++)
        {
            Transform target    = targetsInViewRadius[i].transform;
            Vector3 dirToTarget = (target.position - transform.position).normalized;
            if (Vector3.Angle(transform.forward, dirToTarget) < viewAngle / 2)
            {
                float dstToTarget = Vector3.Distance(transform.position, target.position);
                if (!Physics.Raycast(transform.position, dirToTarget, dstToTarget, obstacleMask))
                {
                    foundPlayer = true;
                    followPlayer = true;
                    visibleTargets.Add(target);
                }
            }
            else
            {
                foundPlayer = false;
            }
        }
    }
    void RandomizeWaypoint()
    {
        //randomX = Random.Range(xBegin, xEnd);
        //randomZ = Random.Range(zBegin, zEnd);
        randomX = Random.Range(player.transform.position.x -xBegin, player.transform.position.x + xEnd);
        randomX = Random.Range(player.transform.position.z -zBegin, player.transform.position.z + zEnd);

        waypoint = new Vector3(randomX, transform.position.y, randomZ);

        if (Physics.Raycast(waypoint, -transform.up, 3f, whatIsGround))
        {
            walkPointSet = true;
        }
        if (Vector3.Distance(transform.position, waypoint) < 1)
        {
            walkPointSet = false;
        }
    }
    void Patrolling()
    {
        if (!walkPointSet)
        {
            RandomizeWaypoint();
        }
        if (walkPointSet)
        {
            enemyAgent.SetDestination(waypoint);
            Vector3 distanceToWalkPoint = transform.position - waypoint;

            if (distanceToWalkPoint.magnitude < 1f)
            {
                    walkPointSet = false;
            }
        }
    }
    public Vector3 dirFromAngle(float angleInDegrees, bool angleIsGlobal)
    {
        if (!angleIsGlobal)
        {
            angleInDegrees += transform.eulerAngles.y;
        }
        return new Vector3(Mathf.Sin(angleInDegrees * Mathf.Deg2Rad), 0, Mathf.Cos(angleInDegrees * Mathf.Deg2Rad));
    }
}
