using UnityEngine;
using System.Collections.Generic;


[RequireComponent(typeof(BoxCollider))]
public class ZonaEscalera : MonoBehaviour
{
    public static readonly List<ZonaEscalera> zonas = new List<ZonaEscalera>();
    private BoxCollider caja;

    void OnEnable()
    {
        caja = GetComponent<BoxCollider>();
        caja.isTrigger = true;
        zonas.Add(this);
    }

    void OnDisable() 
    { 
        zonas.Remove(this); 
    }
    public static bool Contiene(Vector3 pies)
    {
        Vector3 punto = pies + Vector3.up * 0.5f;

        foreach (ZonaEscalera z in zonas)
            if (z.caja.ClosestPoint(punto) == punto)
                return true;
        return false;
    }

    private void OnDrawGizmos()
    {
        BoxCollider c = GetComponent<BoxCollider>();
        Gizmos.color = Color.yellow;
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawWireCube(c.center,c.size);
    }
}
