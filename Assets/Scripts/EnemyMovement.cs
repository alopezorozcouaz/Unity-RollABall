using UnityEngine;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour
{
    public Transform player; // El objetivo al que el enemigo se moverá (por ejemplo, el jugador)
    private NavMeshAgent navMeshAgent; // Componente NavMeshAgent para controlar el movimiento del enemigo

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>(); // Obtener el componente NavMeshAgent adjunto al enemigo
    }

    // Update is called once per frame
    void Update()
    {
        if (player != null)
        {
            navMeshAgent.SetDestination(player.position); // Establecer el destino del NavMeshAgent al jugador
        }
    }
}
