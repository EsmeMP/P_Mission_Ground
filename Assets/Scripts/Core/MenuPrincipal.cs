using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    [Header("Botones")]
    public Button botonPlay;      // arrastra btn_play
    public Button botonCreditos;  // arrastra btn_creditos
    public Button botonSalir;     // arrastra btn_salir

    [Header("Créditos (si lo dejas vacío, lo busca solo)")]
    public PanelCreditos panelCreditos;

    [Header("Siguiente escena")]
    public string escenaHistoria = "storyBoard";

    void Start()
    {
        if (panelCreditos == null)
            panelCreditos = FindFirstObjectByType<PanelCreditos>();

        if (botonPlay != null)
            botonPlay.onClick.AddListener(Jugar);

        if (botonCreditos != null)
            botonCreditos.onClick.AddListener(Creditos);

        if (botonSalir != null)
            botonSalir.onClick.AddListener(Salir);
    }

    public void Jugar()
    {
        SceneManager.LoadScene(escenaHistoria);
    }

    public void Creditos()
    {
        if (panelCreditos != null)
            panelCreditos.Abrir();
        else
            Debug.LogWarning("No encontré el PanelCreditos. Agrégalo al objeto menuManager.");
    }

    public void Salir()
    {
        Debug.Log("Salir del juego");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}