using UnityEngine;
using UnityEngine.InputSystem;

public class Sismo : MonoBehaviour
{
    public static bool Activo { get; private set; }

    public float iniAut = 30f;

    [Header("Temblor de cámara")]
    public float intensidad = 0.15f;       // qué tanto se mueve (0 = sin temblor)
    public float frecuencia = 12f;         // qué tan rápido vibra
    public float duracionTemblor = 20f;    // segundos; se apaga en los últimos 3

    private float reloj;
    private float tiempoTemblor;
    private Transform camara;
    private Vector3 posicionOriginal;

    void Awake()
    {
        Activo = false;
        reloj = 0f;
        tiempoTemblor = 0f;
    }

    void Start()
    {
        if (Camera.main == null) return;

        camara = Camera.main.transform;
        posicionOriginal = camara.localPosition;
    }

    void LateUpdate()
    {
        if (camara == null) return;

        // Sin sismo, detenido o ya terminado el temblor: la cámara vuelve a su sitio
        if (!Activo || !Simulacion.EnCurso || tiempoTemblor >= duracionTemblor)
        {
            camara.localPosition = posicionOriginal;
            return;
        }

        tiempoTemblor += Time.deltaTime;

        float fuerza = intensidad * Mathf.Clamp01((duracionTemblor - tiempoTemblor) / 3f);
        float t = tiempoTemblor * frecuencia;
        float x = Mathf.PerlinNoise(t, 0f) - 0.5f;   // ruido suave entre -0.5 y 0.5
        float y = Mathf.PerlinNoise(0f, t) - 0.5f;

        camara.localPosition = posicionOriginal + camara.localRotation * new Vector3(x, y, 0f) * (2f * fuerza);
    }

    void Update()
    {
        if (Activo || !Simulacion.EnCurso || Interfaz.InfoAbierta) return;

        reloj += Time.deltaTime;
        bool tecla = Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
        bool tiempo = iniAut > 0f && reloj >= iniAut;

        if (tecla || tiempo)
        {
            Activo = true;
            Debug.Log("¡Sismo!");
        }
    }
}
