using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyChase : MonoBehaviour
{
    public Transform player;
    NavMeshAgent agent;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (player == null)
        {
            Debug.Log("Player не назначен");
            return;
        }

        Debug.Log("Преследую игрока: " + player.position);
        agent.SetDestination(player.position);
    }
}
