using UnityEngine;
using UnityEngine.SceneManagement;

public class Simulacion : MonoBehaviour
{
    public enum Fase
    {
        Preparada,EnCurso, Terminada
    }

    public static Fase FaseActual
    {
        get;
        private set;
    }

    public static bool EnCurso => FaseActual == Fase.EnCurso;

    public static int TotalEstudiantes = 80;
    public static float VelocidadEstudiante = 1.5f;

    // La probabilidad de pánico se sortea en cada simulación, entre estos dos valores
    [Range(0f, 0.99f)] public float panicoMinimo = 0.05f;
    [Range(0f, 0.99f)] public float panicoMaximo = 0.40f;
    public static float ProbabilidadPanico { get; private set; }

    // Porcentaje de los estudiantes que aparecieron y entraron en pánico
    public static float PorcentajeEnPanico => Aparecidos > 0 ? EnPanico * 100f / Aparecidos : 0f;

    public static int Aparecidos;
    public static int Evacuados;
    public static int Accidentados;
    public static int EnPanico;
    public static int Activos => Aparecidos - Evacuados;


    public static float Tiempo
    {
        get;
        private set;
    }

    public static float TiempoEvacuacion
    {
        get;
        private set;
    }

    public static float EvacuadosPorMinuto => TiempoEvacuacion > 0f ? Evacuados / (TiempoEvacuacion / 60f) : 0f;

    private SpawnerPuerta[] puertas;

    public int Capacidad => puertas.Length * SpawnerPuerta.LIMITE;

    private void Awake()
    {
        FaseActual = Fase.Preparada;
        Aparecidos = Evacuados = Accidentados = EnPanico = 0;
        Tiempo = TiempoEvacuacion = 0f;
        ProbabilidadPanico = 0f;

        puertas = System.Array.FindAll(FindObjectsByType<SpawnerPuerta>(), p => p.destino != null);
    }

    void Start()
    {
        Time.timeScale = 0f;
    }

    
    void Update()
    {
        if (!EnCurso) return;
        Tiempo += Time.deltaTime;
        if (Sismo.Activo) TiempoEvacuacion += Time.deltaTime;

        if (Aparecidos > 0 && Activos == 0 && System.Array.TrueForAll(puertas, p => p.Termino)) Terminar();
    }

    public void Iniciar()
    {
        if (FaseActual != Fase.Preparada) return;

        ProbabilidadPanico = Random.Range(panicoMinimo, panicoMaximo);
        Debug.Log($"Probabilidad de pánico en esta simulación: {ProbabilidadPanico * 100f:0}%");

        RepartirEstudiantes();
        FaseActual = Fase.EnCurso;
        Time.timeScale = 1f;
    }

    public void Terminar()
    {
        if (!EnCurso) return;
        FaseActual = Fase.Terminada;
        Time.timeScale = 0f;
    }

    public void Reiniciar()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void RepartirEstudiantes()
    {
        int[] cupos = new int[puertas.Length];
        int restantes = Mathf.Min(TotalEstudiantes, Capacidad);
        while(restantes > 0)
        {
            int i = Random.Range(0, puertas.Length);
            if (cupos[i] >= SpawnerPuerta.LIMITE) continue;

            cupos[i]++;
            restantes--;
        }

        for (int i = 0; i < puertas.Length; i++)
            puertas[i].Preparar(cupos[i]);
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}
