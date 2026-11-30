using System.Collections.Generic;
using UnityEngine;

public class SpawnerPuerta : MonoBehaviour
{
    [Header("Referencias")]
    public GameObject npcPrefab;   // Prefab NPC_Est
    public Transform destino;      // ZonaDespawn

    [Header("Ritmo")]
    public float intervalo = 3f;      // Segundos entre spawns
    public int maximoVivos = 20;       // Tope simultáneo por esta puerta
    public int totalASpawnear = 10;   // Cuántos salen en total

    private float temporizador;
    private int spawneados;
    private readonly List<NPC> vivos = new List<NPC>();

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
        clon.transform.SetParent(transform.parent);   // no ensucia el spawner

        NPC npc = clon.GetComponent<NPC>();
        npc.destino = destino;
        npc.velocidad = Random.Range(1.2f, 2.2f);     // cada uno a su ritmo

        vivos.Add(npc);
        spawneados++;
    }
}