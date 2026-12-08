using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Interfaz : MonoBehaviour
{
    public static bool InfoAbierta
    {
        get;
        private set;
    }
    public Simulacion simulacion;
    [Header("Encabezado")]
    public TMP_Text textoEstado;
    public TMP_Text textoReloj;

    [Header("Configuración")]
    public TMP_Text textoEstudiantes;
    public Slider sliderEstudiantes;
    public TMP_Text textoVelocidad;
    public Slider sliderVelocidad;

    [Header("Resultados")]
    public TMP_Text valorPanico;
    public TMP_Text valorEvacuados;
    public TMP_Text valorAccidentados;
    public TMP_Text valorPorMinuto;

    [Header("Botones")]
    public Button botonIniciar;
    public Button botonDetener;
    public Button botonReiniciar;
    public Button botonInfo;
    public Button botonSalir;

    [Header("Información")]
    public GameObject ventanaInfo;
    private float escalaAnterior;

    void Start()
    {
        InfoAbierta = false;
        ventanaInfo.SetActive(false);

        sliderEstudiantes.wholeNumbers = true;
        sliderEstudiantes.minValue = 1;
        sliderEstudiantes.maxValue = simulacion.Capacidad;
        sliderEstudiantes.value = Simulacion.TotalEstudiantes;

        sliderVelocidad.wholeNumbers = false;
        sliderVelocidad.minValue = 0.5f;
        sliderVelocidad.maxValue = 3f;
        sliderVelocidad.value = Simulacion.VelocidadEstudiante;

        botonIniciar.onClick.AddListener(simulacion.Iniciar);
        botonDetener.onClick.AddListener(simulacion.Terminar);
        botonReiniciar.onClick.AddListener(simulacion.Reiniciar);
        botonInfo.onClick.AddListener(AbrirInfo);
        if (botonSalir != null) botonSalir.onClick.AddListener(Salir);
    }

    void Salir()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;   // dentro de Unity solo detiene el Play
#else
        Application.Quit();                                // en el ejecutable cierra el programa
#endif
    }

    void Update()
    {
        bool preparada = Simulacion.FaseActual == Simulacion.Fase.Preparada;
        bool terminada = Simulacion.FaseActual == Simulacion.Fase.Terminada;

        if(preparada)
        {
            Simulacion.TotalEstudiantes = Mathf.RoundToInt(sliderEstudiantes.value);
            Simulacion.VelocidadEstudiante = Mathf.Round(sliderVelocidad.value * 10f) / 10f;   // pasos de 0.1
        }

        int segundos = (int)Simulacion.Tiempo;
        textoReloj.text = $"{segundos / 60:00}:{segundos % 60:00}";

        if (preparada) textoEstado.text = "Lista para iniciar";
        else if (terminada) textoEstado.text = "Simulacion Terminada";
        else if (Sismo.Activo) textoEstado.text = "¡Sismo! Evacuando...";
        else textoEstado.text = "En curso";

        textoEstudiantes.text = preparada
            ? $"Estudiantes:{Simulacion.TotalEstudiantes}"
            : $"Activos:{Simulacion.Activos} / {Simulacion.TotalEstudiantes}";
        textoVelocidad.text = $"Velocidad del estudiante: {Simulacion.VelocidadEstudiante:0.0}";

        valorEvacuados.text = Simulacion.Evacuados.ToString();
        valorAccidentados.text = Simulacion.Accidentados.ToString();
        valorPanico.text = terminada ?
            $"{Simulacion.PorcentajeEnPanico:0}%" : "-";
        valorPorMinuto.text = terminada ?
            Simulacion.EvacuadosPorMinuto.ToString("0.0") : "-";

        sliderEstudiantes.interactable = preparada;
        sliderVelocidad.interactable = preparada;
        botonIniciar.interactable = preparada;
        botonDetener.interactable = Simulacion.EnCurso;
    }

    private void LateUpdate()
    {
        if (InfoAbierta && Keyboard.current != null &&
            Keyboard.current.anyKey.wasPressedThisFrame)
            CerrarInfo();
    }

    void AbrirInfo()
    {
        InfoAbierta = true;
        escalaAnterior = Time.timeScale;
        Time.timeScale = 0f;
        ventanaInfo.SetActive(true);
    }

    void CerrarInfo()
    {
        InfoAbierta = false;
        Time.timeScale = escalaAnterior;
        ventanaInfo.SetActive(false);
    }
}
