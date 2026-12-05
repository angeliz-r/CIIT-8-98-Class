using UnityEngine;
using UnityEngine.AI;
using static UnityEngine.GraphicsBuffer;

public class EnemyNavmeshMovement : MonoBehaviour
{
    Transform target;
    NavMeshAgent agent;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        // Automatically grabs the live player in the scene if Target wasn't assigned
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("NavmeshPlayer");
            if (player != null) 
                target = player.transform;
        }
    }

    private void Update()
    {
        agent.SetDestination(target.position);
    }
}
