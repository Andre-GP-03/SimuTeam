using UnityEngine;
using UnityEngine.InputSystem;

public class Sismo : MonoBehaviour
{
    public static bool Activo { get; private set; }

    public float iniAut = 30f;

    private float reloj;

    void Awake()
    {
        Activo = false;
        reloj = 0f;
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
