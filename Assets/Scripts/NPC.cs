using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class NPC : MonoBehaviour
{
    [HideInInspector] public Transform destino;
    public float velocidad = 1.5f;
    public float distanciaLlegada = 0.6f;   // debe ser > stoppingDistance
    public float margenFrenado = 0.3f;

    private NavMeshAgent agente;
    private bool avisado;

    void Awake()
    {
        agente = GetComponent<NavMeshAgent>();
    }

    public void Init(Transform destinoFinal, float vel)
    {
        destino = destinoFinal;
        velocidad = vel;
        agente.speed = vel;
        agente.stoppingDistance = margenFrenado;
        agente.avoidancePriority = Random.Range(30, 70);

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
        if (agente == null || !agente.isOnNavMesh) return;

        if (destino != null)
        {
            Vector3 yo = transform.position;  yo.y = 0f;
            Vector3 meta = destino.position;  meta.y = 0f;

            if (Vector3.Distance(yo, meta) <= distanciaLlegada)
            {
                Destroy(gameObject);
                return;
            }
        }

        if (avisado || agente.pathPending) return;

        if (agente.pathStatus != NavMeshPathStatus.PathComplete)
        {
            Debug.LogWarning("Destino no alcanzable desde " + transform.position + ". Revisa las escaleras.", this);
            avisado = true;
        }
    }
}