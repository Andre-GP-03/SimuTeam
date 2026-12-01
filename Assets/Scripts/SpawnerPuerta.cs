using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class SpawnerPuerta : MonoBehaviour
{
    [Header("Referencias")]
    public GameObject npcPrefab;   // Prefab NPC_Est
    public Transform destino;      // ZonaDespawn

    [Header("Ritmo")]
    public float intervalo = 3f;      // Segundos entre spawns
    public int maximoVivos = 20;      // Tope simultáneo por esta puerta
    public int totalASpawnear = 10;   // Cuántos salen en total

    private float temporizador;
    private int spawneados;
    private readonly List<NPC> vivos = new List<NPC>();

    void Start()
    {
        if (destino == null)
            Debug.LogError("Spawner sin destino asignado: " + name, this);
    }

    void Update()
    {
        vivos.RemoveAll(n => n == null);          // limpia los que ya murieron
        if (spawneados >= totalASpawnear) return; // cupo agotado
        if (vivos.Count >= maximoVivos) return;   // esta puerta está llena

        temporizador += Time.deltaTime;
        if (temporizador < intervalo) return;

        temporizador = 0f;
        Spawnear();
    }

    void Spawnear()
    {
        GameObject clon = Instantiate(npcPrefab, transform.position, Quaternion.identity);

        if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 2f, NavMesh.AllAreas))
            clon.transform.position = hit.position;

        clon.transform.SetParent(transform.parent, true);

        NPC npc = clon.GetComponent<NPC>();
        npc.Init(destino, Random.Range(1.2f, 2.2f));

        vivos.Add(npc);
        spawneados++;
    }
}