using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    //_______________Для перемещения_______________\\
    public GameObject enemy;
    public List<Transform> wayPoint;
    NavMeshAgent navMeshAgent;
    public int currentWayPointIndex = 0;

    public LayerMask itIsPlayer;
    public float timeBetweenAttacks;
    bool alreadyAttacked;

    public Transform playerRes;
    public float sightRange, attackRange;
    public bool playerInSightRange, playerInAttackRange;

    public static bool hitPlayer;

    public string reloadSceneName;

    void Start()
    {
        hitPlayer = false;
        navMeshAgent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        playerInSightRange = Physics.CheckSphere(transform.position, sightRange, itIsPlayer);
        playerInAttackRange = Physics.CheckSphere(transform.position, attackRange, itIsPlayer);

        if (!playerInSightRange && !playerInAttackRange)
        {
            Walk();
        }

        else if (playerInSightRange && !playerInAttackRange)
        {
            Chase();
        }

        else if (playerInSightRange && playerInAttackRange)
        {
            Attack();
        }
    }

    void Walk()
    {
        if (wayPoint.Count == 0)
        {
            return;
        }

        float distanceToWayPoint = Vector3.Distance(wayPoint[currentWayPointIndex].position, transform.position);
        if (distanceToWayPoint <= 3)
        {
            currentWayPointIndex = (currentWayPointIndex + 1) % wayPoint.Count;
        }
        navMeshAgent.SetDestination(wayPoint[currentWayPointIndex].position);
        transform.LookAt(wayPoint[currentWayPointIndex].position);
    }
    void Chase()
    {
        navMeshAgent.SetDestination(playerRes.position);
        transform.LookAt(playerRes);
    }

    void Attack()
    {
        transform.LookAt(playerRes);
        if (!alreadyAttacked)
        {
            alreadyAttacked = true;
            Invoke(nameof(ResetAttack), timeBetweenAttacks);
        }
    }

    void ResetAttack()
    {
        alreadyAttacked = false;
    }

    void OnTriggerEnter(Collider collider)
    {
        if (collider.CompareTag("Player") && ActivateGrounpoundCollider.isGPColliderActive == false)
        {
            hitPlayer = true;
            SceneManager.LoadScene(reloadSceneName);
        }

        if (collider.CompareTag("Player") && ActivateGrounpoundCollider.isGPColliderActive == true)
        {
            EnemyDown();
        }
    }

    public void EnemyDown()
    {
        enemy.SetActive(false);
    }
}
