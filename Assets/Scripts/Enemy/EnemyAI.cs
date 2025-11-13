using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    private NavMeshAgent agent;

    [Header("Settings")]
    public float chaseRange = 10f;        // distance at which enemy starts chasing player
    public float patrolRadius = 8f;       // radius of random patrol area
    public float patrolPointTolerance = 1f;

    private Vector3 originPos;            // initial position
    private Vector3 patrolTarget;         // current patrol destination

    private enum State { Patrolling, Chasing, Returning }
    private State currentState;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        originPos = transform.position;  // store initial position
        PickNewPatrolPoint();
        currentState = State.Patrolling;
    }

    void Update()
    {
        float distToPlayer = Vector3.Distance(player.position, transform.position);

        // --- CHASE PLAYER ---
        if (distToPlayer <= chaseRange)
        {
            currentState = State.Chasing;
            agent.SetDestination(player.position);
            return;
        }
        else if (currentState == State.Chasing && distToPlayer > chaseRange)
        {
            // Player left the range → return to base
            currentState = State.Returning;
            agent.SetDestination(originPos);
            return;
        }

        // --- RETURNING TO ORIGIN ---
        if (currentState == State.Returning)
        {
            if (Vector3.Distance(transform.position, originPos) <= 1f)
            {
                currentState = State.Patrolling;
                PickNewPatrolPoint();
            }
            return;
        }

        // --- PATROLLING ---
        if (currentState == State.Patrolling)
        {
            agent.SetDestination(patrolTarget);

            if (Vector3.Distance(transform.position, patrolTarget) <= patrolPointTolerance)
            {
                PickNewPatrolPoint();
            }
        }
    }

    // Picks a random point inside a circle on XZ plane around origin
    void PickNewPatrolPoint()
    {
        Vector2 randomCircle = Random.insideUnitCircle * patrolRadius;
        patrolTarget = originPos + new Vector3(randomCircle.x, 0, randomCircle.y);
    }
}
