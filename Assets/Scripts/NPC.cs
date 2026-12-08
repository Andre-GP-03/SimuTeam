using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class NPC : MonoBehaviour
{
    public enum Estado { Reposo, Deambulando, Evacuando, Panico, Caido }

    [Header("Estado actual (solo para observar)")]
    public Estado estado;

    [Header("Deambular")]
    public float radioPaseo = 4f;
    public Vector2 tiempoReposo = new Vector2(1f, 3f);

    [Header("Panico")]
    public float multiplicadorPanico = 1.5f;
    public float distanciaContacto = 0.8f;
    public float tiempoCaido = 1.3f;

    [Header("Llegada")]
    public float distanciaLlegada = 0.6f;
    public float margenFrenado = 0.3f;
    public float toleranciaAltura = 2f;

    private static readonly List<NPC> todos = new List<NPC>();

    private NavMeshAgent agente;
    private Animator animator;
    private NavMeshPath ruta;
    private Transform destino;
    private float finEstado;
    private float velocidadNormal;
    private int prioridadNormal;
    private ObstacleAvoidanceType evasionNormal;
    private bool accidentado;

    void Awake()
    {
        agente = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();
        ruta = new NavMeshPath();
    }

    void OnEnable() { todos.Add(this); }
    void OnDisable() { todos.Remove(this); }

    public void Init(Transform destinoFinal, float velocidad)
    {
        destino = destinoFinal;
        velocidadNormal = velocidad;
        prioridadNormal = Random.Range(30, 70);
        evasionNormal = agente.obstacleAvoidanceType;

        agente.speed = velocidadNormal;
        agente.avoidancePriority = prioridadNormal;
        agente.stoppingDistance = margenFrenado;
        EntrarReposo();
    }

    void Update()
    {
        if (!Simulacion.EnCurso || !agente.isOnNavMesh) return;

        animator.SetFloat("Velocidad", agente.velocity.magnitude);

        switch (estado)
        {
            case Estado.Reposo:
                if (Sismo.Activo) ReaccionarAlSismo();
                else if (Time.time >= finEstado) EntrarDeambular();
                break;

            case Estado.Deambulando:
                if (Sismo.Activo) ReaccionarAlSismo();
                else if (Time.time >= finEstado ||
                         (!agente.pathPending && agente.remainingDistance <= agente.stoppingDistance + 0.1f))
                    EntrarReposo();
                break;

            case Estado.Evacuando:
                if (Llego()) Salir();
                break;

            case Estado.Panico:
                if (Llego()) Salir();
                else BuscarVictima();
                break;

            case Estado.Caido:
                if (Time.time >= finEstado) EntrarEvacuar();
                break;
        }
    }



    void EntrarReposo()
    {
        estado = Estado.Reposo;
        finEstado = Time.time + Random.Range(tiempoReposo.x, tiempoReposo.y);
        if (agente.isOnNavMesh) agente.ResetPath();
    }

    void EntrarDeambular()
    {

        for (int i = 0; i < 10; i++)
        {
            Vector2 c = Random.insideUnitCircle * radioPaseo;
            Vector3 punto = transform.position + new Vector3(c.x, 0f, c.y);

            if (NavMesh.SamplePosition(punto, out NavMeshHit hit, 1f, agente.areaMask) &&
                agente.CalculatePath(hit.position, ruta) &&
                ruta.status == NavMeshPathStatus.PathComplete)
            {
                agente.SetPath(ruta);
                estado = Estado.Deambulando;
                finEstado = Time.time + 8f;
                return;
            }
        }

        EntrarReposo();
    }
    void ReaccionarAlSismo()
    {
        if (destino != null) agente.SetDestination(destino.position);
        else Debug.LogError("NPC sin destino", this);

        if (Random.value < Simulacion.ProbabilidadPanico) EntrarPanico();
        else EntrarEvacuar();
    }

    void EntrarEvacuar()
    {
        estado = Estado.Evacuando;
        agente.isStopped = false;
    }

    void EntrarPanico()
    {
        estado = Estado.Panico;
        Simulacion.EnPanico++;
        agente.speed = velocidadNormal * multiplicadorPanico;
        agente.avoidancePriority = 99;
        agente.obstacleAvoidanceType = ObstacleAvoidanceType.NoObstacleAvoidance;
        animator.SetBool("Panico", true);
    }

    void Calmarse()
    {
        agente.speed = velocidadNormal;
        agente.avoidancePriority = prioridadNormal;
        agente.obstacleAvoidanceType = evasionNormal;
        animator.SetBool("Panico", false);
        EntrarEvacuar();
    }

    void BuscarVictima()
    {
        foreach (NPC otro in todos)
        {
            if (otro == this || otro.estado != Estado.Evacuando) continue;

            Vector3 d = otro.transform.position - transform.position;
            if (Mathf.Abs(d.y) > 1f) continue;
            d.y = 0f;
            if (d.magnitude > distanciaContacto) continue;
            if (!ZonaEscalera.Contiene(otro.transform.position)) continue;

            Debug.Log(name + " tiró a un NPC en las escaleras", otro);
            otro.Caer();
            Calmarse();
            return;
        }
    }

    void Caer()
    {
        estado = Estado.Caido;
        if (!accidentado) { accidentado = true; Simulacion.Accidentados++; }
        finEstado = Time.time + tiempoCaido;
        agente.isStopped = true;
        agente.velocity = Vector3.zero;
        animator.SetTrigger("Caer");
    }

    void Salir()
    {
        Simulacion.Evacuados++;
        Destroy(gameObject);
    }

    bool Llego()
    {
        if (destino == null) return false;

        Vector3 d = destino.position - transform.position;
        if (Mathf.Abs(d.y) > toleranciaAltura) return false;

        d.y = 0f;
        return d.magnitude <= distanciaLlegada;
    }
}