using StarterAssets;
using UnityEngine;
using UnityEngine.AI;

public class Robot : MonoBehaviour
{
    FirstPersonController player;
    NavMeshAgent navMeshAgent;

    void Awake()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
    }

    void Start()
    {
        player = FindAnyObjectByType<FirstPersonController>();
    }

    void Update()
    {
        navMeshAgent.SetDestination(player.transform.position);
    }
}
