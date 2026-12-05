using UnityEngine;
using UnityEngine.AI;

public class PlayerNavmeshMovement : MonoBehaviour
{
    private NavMeshAgent agent;
    private Camera mainCamera;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        mainCamera = Camera.main;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0)) //when the left click is pressed, a raycast will be casted on the screen hat was pointed at
        {
            Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                agent.SetDestination(hit.point);//once the raycast is set in the world, the agent will go to the position 
            }
        }
    }
}
