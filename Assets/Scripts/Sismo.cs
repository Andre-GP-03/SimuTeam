using UnityEngine;
using UnityEngine.InputSystem;

public class Sismo : MonoBehaviour
{
    public static bool Activo {get; private set; }

    public float iniAut = 20f;

    public float reloj;

    private void Awake()
    {
        Activo = false;
        reloj = 0f;
    }
    void Update()
    {
        if (Activo) return;
        reloj += Time.deltaTime;
        bool tecla = Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
        bool tiempo = iniAut > 0f && reloj >= iniAut;

        if(tecla || tiempo)
        {
            Activo = true;
            Debug.Log("¡Sismo!");
        }
    }
}
