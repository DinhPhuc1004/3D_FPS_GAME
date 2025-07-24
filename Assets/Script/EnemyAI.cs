using UnityEngine;
using UnityEngine.AI;

public class EnemyAI_Ranged : MonoBehaviour
{
    public Transform player;
    public Transform eye;                         // Vị trí mắt (nơi bắn ray detect player)
    public LayerMask playerLayer, wallLayer;

    [Header("Movement")]
    public NavMeshAgent agent;
    public float walkPointRange = 10f;
    private Vector3 walkPoint;
    private bool walkPointSet;


    [Header("Attack")]
    public GameObject projectilePrefab;
    public Transform projectileSpawnPoint;
    public float timeBetweenAttacks = 2f;
    public float attackRange = 10f;
    private bool alreadyAttacked;

    [Header("Vision")]
    public float sightRange = 15f;

    private bool playerInSight;

    enum State { Patrol, Chase, Attack }
    private State currentState;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.autoBraking = false;    // Di chuyển mượt giữa các patrol point
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        // Debug.Log("Current State: " + currentState + ", Agent Speed: " + agent.speed + ", Destination: " + agent.destination + ", Distance: " + Vector3.Distance(transform.position, agent.destination));
        playerInSight = CanSeePlayer();
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        // Xác định trạng thái
        if (playerInSight && distanceToPlayer <= attackRange)
        {
            currentState = State.Attack;
        }
        else if (playerInSight && distanceToPlayer <= sightRange)
        {
            currentState = State.Chase;
        }
        else
        {
            currentState = State.Patrol;
        }

        // Hành vi theo trạng thái
        switch (currentState)
        {
            case State.Patrol:
                Patrolling();
                break;
            case State.Chase:
                Chasing();
                break;
            case State.Attack:
                RangedAttack();
                break;
        }

        // Nếu rơi map
        if (transform.position.y < -10f)
        {
            Debug.Log(gameObject.name + " fell off map!");
            Destroy(gameObject);
        }
    }

    bool CanSeePlayer()
    {
        Vector3 directionToPlayer = (player.position - eye.position).normalized;
        float distanceToPlayer = Vector3.Distance(eye.position, player.position);

        // if (distanceToPlayer > sightRange) return false;

        // if (Physics.Raycast(eye.position, directionToPlayer, out RaycastHit hit, sightRange, playerLayer | wallLayer))
        // {
        //     return hit.collider.CompareTag("Player");
        // }

        // return false;
   
     float closeRange = 5f;  

    if (distanceToPlayer <= closeRange)
    {
        // Raycast thẳng kiểm tra có tường chắn không
        if (Physics.Raycast(eye.position, directionToPlayer, out RaycastHit hit, closeRange, playerLayer | wallLayer))
        {
            if (hit.collider.CompareTag("Player"))
            {
                return true;
            }
        }
    }
    if (distanceToPlayer > sightRange) return false;

    float coneAngle = 30f;         // Phải khớp với Gizmos
    int coneLines = 10;

    Vector3 forward = eye.forward;

    for (int i = 0; i <= coneLines; i++)
{
    float angle = -coneAngle / 2 + coneAngle * i / coneLines;
    Vector3 dir = Quaternion.Euler(0, angle, 0) * forward;

    if (Physics.Raycast(eye.position, dir, out RaycastHit hit, sightRange, playerLayer | wallLayer))
    {
        
        if (((1 << hit.collider.gameObject.layer) & wallLayer) != 0)
        {
            continue;
        }

        // Nếu ray đụng player
        if (hit.collider.CompareTag("Player"))
        {
            return true;
        }
    }
}

    return false;
     }

    void Patrolling()
    {
          if (!walkPointSet)
    {
     
        SearchWalkPoint();
    }

        if (walkPointSet)
        {
            agent.SetDestination(walkPoint);
        }

        Vector3 distanceToWalkPoint = transform.position - walkPoint;
        if (distanceToWalkPoint.magnitude < 0.2f)   // Nới ngưỡng dừng
        {
              Debug.Log("Reached walk point.");
            walkPointSet = false;
        }
    }

    void SearchWalkPoint()
    {
        float randomZ = Random.Range(-walkPointRange, walkPointRange);
        float randomX = Random.Range(-walkPointRange, walkPointRange);

        Vector3 randomPoint = new Vector3(transform.position.x + randomX, transform.position.y, transform.position.z + randomZ);
       
        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomPoint, out hit, 3f, NavMesh.AllAreas))
        {
            walkPoint = hit.position;
            walkPointSet = true;
            
        }
         else
    {
        Debug.LogWarning("No valid walk point found near: " + randomPoint);
    }
    }

    void Chasing()
    {
        agent.SetDestination(player.position);
    }

    void RangedAttack()
    {
        agent.SetDestination(transform.position);

        // Xoay mặt về player
        Vector3 direction = (player.position - transform.position).normalized;
        Quaternion lookRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 5f);

        if (!alreadyAttacked)
        {
            ShootProjectile();
            alreadyAttacked = true;
            Invoke(nameof(ResetAttack), timeBetweenAttacks);
        }
    }

   void ShootProjectile()
{
    if (projectilePrefab != null && projectileSpawnPoint != null)
    {
        GameObject projectile = Instantiate(projectilePrefab, projectileSpawnPoint.position, Quaternion.identity);
        Vector3 shootDirection = (player.position - projectileSpawnPoint.position).normalized;

        Rigidbody rb = projectile.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.useGravity = false;  // Bắt buộc nếu Prefab chưa tắt
            rb.AddForce(shootDirection * 50f, ForceMode.Impulse);  // Tăng lực cho mạnh
        }
    }
}

    void ResetAttack()
    {
        alreadyAttacked = false;
    }

  void OnDrawGizmosSelected()
{
    // Sight range
    Gizmos.color = Color.yellow;
    Gizmos.DrawWireSphere(transform.position, sightRange);

    // Attack range
    Gizmos.color = Color.red;
    Gizmos.DrawWireSphere(transform.position, attackRange);

    if (eye != null && player != null)
    {
        Vector3 directionToPlayer = (player.position - eye.position).normalized;

        // Đường ray xanh hướng về player
        Gizmos.color = Color.green;
        Gizmos.DrawRay(eye.position, directionToPlayer * sightRange);

        // Nón tầm nhìn (chỉ minh họa)
        float coneAngle = 30f;
        int coneLines = 10;
        Vector3 forward = eye.forward;
        Gizmos.color = new Color(0, 1, 0, 0.3f);
        for (int i = 0; i <= coneLines; i++)
        {
            float angle = -coneAngle / 2 + coneAngle * i / coneLines;
            Vector3 dir = Quaternion.Euler(0, angle, 0) * forward;
            Gizmos.DrawRay(eye.position, dir * sightRange);
        }

        // Raycast thực sự (nếu có hit)
        RaycastHit hit;
        if (Physics.Raycast(eye.position, directionToPlayer, out hit, sightRange, playerLayer | wallLayer))
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(eye.position, hit.point);
        }
    }
}
}
