using UnityEngine;

public class MusicaFondo : MonoBehaviour
{
    private static MusicaFondo actual;

    void Awake()
    {
        if (actual != null)
        {
            gameObject.SetActive(false);   // ya hay música sonando
            Destroy(gameObject);
            return;
        }

        actual = this;
        DontDestroyOnLoad(gameObject);     // sobrevive al reiniciar
    }
}