using UnityEngine;
using UnityEngine.AI;

public class SpawnerPuerta : MonoBehaviour
{
    public const int LIMITE = 10;

    [Header("Referencias")]
    public GameObject npcPrefab;
    public Transform destino;

    [Header("Ritmo")]
    public float intervalo = 3f;

    private float temporizador;
    private int porSpawnear;
    private int spawneados;
    public bool Termino => spawneados >= porSpawnear;

    void Start()
    {
        if (destino == null)
            Debug.LogError("Spawner sin destino asignado: " + name, this);
    }

    // La llama Simulacion al pulsar Iniciar
    public void Preparar(int cantidad)
    {
        porSpawnear = cantidad;
        spawneados = 0;
        temporizador = 0f;
    }

    void Update()
    {
        if (!Simulacion.EnCurso || Termino) return;

        temporizador += Time.deltaTime;
        if (temporizador < intervalo) return;

        temporizador = 0f;
        Spawnear();
    }

    void Spawnear()
    {
        if (!NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 2f, NavMesh.AllAreas))
        {
            Debug.LogWarning("No hay NavMesh cerca de " + name, this);
            return;
        }

        Quaternion giro = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
        GameObject clon = Instantiate(npcPrefab, hit.position, giro);
        clon.GetComponent<NPC>().Init(destino, Simulacion.VelocidadEstudiante);

        spawneados++;
        Simulacion.Aparecidos++;
    }
}
