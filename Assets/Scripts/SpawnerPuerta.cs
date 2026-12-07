using UnityEngine;
using UnityEngine.AI;

public class SpawnerPuerta : MonoBehaviour
{
    private const int LIMITE = 10;

    [Header("Referencias")]
    public GameObject npcPrefab;   
    public Transform destino;     

    [Header("Cantidad (se sortea en cada Play)")]
    [Range(0, LIMITE)] public int minimoNPCs = 1;
    [Range(0, LIMITE)] public int maximoNPCs = LIMITE;

    [Header("Ritmo")]
    public float intervalo = 3f;
    public Vector2 velocidad = new Vector2(1.2f, 2.2f);

    private float temporizador;
    private int porSpawnear;
    private int spawneados;

    void Start()
    {
        temporizador = 0f;
        spawneados = 0;

        porSpawnear = Random.Range(minimoNPCs, Mathf.Max(minimoNPCs, maximoNPCs) + 1);
        Debug.Log(name + " generará " + porSpawnear + " NPCs", this);

        if (destino == null)
            Debug.LogError("Spawner sin destino asignado: " + name, this);
    }

    void Update()
    {
        if (spawneados >= porSpawnear) return;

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
        clon.GetComponent<NPC>().Init(destino, Random.Range(velocidad.x, velocidad.y));
        spawneados++;
    }
}