using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(NavMeshAgent))]
public class NPC : MonoBehaviour
{
    [HideInInspector] public Transform destino;
    public float velocidad = 1.5f;

    private NavMeshAgent agente;
    private bool avisado;

    void Start()
    {
        agente = GetComponent<NavMeshAgent>();
        agente.speed = velocidad;
        agente.avoidancePriority = Random.Range(30, 70);   // evitan atascos entre ellos

        if (!agente.isOnNavMesh)
        {
            Debug.LogError("NPC fuera del NavMesh en " + transform.position, this);
            return;
        }

        if (destino != null)
            agente.SetDestination(destino.position);
    }

    void Update()
    {
        if (avisado || agente == null || !agente.isOnNavMesh) return;

        if (!agente.pathPending && agente.pathStatus != NavMeshPathStatus.PathComplete)
        {
            Debug.LogWarning("Destino no alcanzable desde " + transform.position + ". Revisa las escaleras.", this);
            avisado = true;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("ZonaVerde"))
            Destroy(gameObject);
    }
}