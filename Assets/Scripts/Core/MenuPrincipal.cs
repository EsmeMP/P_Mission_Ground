using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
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

    readonly List<Button> botones = new List<Button>();
    readonly List<Vector3> escalasBase = new List<Vector3>();
    int seleccion = 0;
    bool creditosPrevio;

    void Start()
    {
        if (panelCreditos == null)
            panelCreditos = FindFirstObjectByType<PanelCreditos>();

        if (botonPlay != null)
        {
            botonPlay.onClick.AddListener(Jugar);
            RegistrarBoton(botonPlay);
        }

        if (botonCreditos != null)
        {
            botonCreditos.onClick.AddListener(Creditos);
            RegistrarBoton(botonCreditos);
        }

        if (botonSalir != null)
        {
            botonSalir.onClick.AddListener(Salir);
            RegistrarBoton(botonSalir);
        }

        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);
    }

    void RegistrarBoton(Button b)
    {
        botones.Add(b);
        escalasBase.Add(b.transform.localScale);
    }

    void Update()
    {
        if (botones.Count == 0) return;

        bool creditosAhora = panelCreditos != null && panelCreditos.Abierto;
        bool recienCerroCreditos = creditosPrevio && !creditosAhora;
        creditosPrevio = creditosAhora;

        if (creditosAhora || recienCerroCreditos) return;

        Keyboard k = Keyboard.current;
        Mouse m = Mouse.current;

        if (k != null)
        {
            bool anterior = k.upArrowKey.wasPressedThisFrame || k.wKey.wasPressedThisFrame
                         || k.leftArrowKey.wasPressedThisFrame || k.aKey.wasPressedThisFrame;
            bool siguiente = k.downArrowKey.wasPressedThisFrame || k.sKey.wasPressedThisFrame
                          || k.rightArrowKey.wasPressedThisFrame || k.dKey.wasPressedThisFrame;

            if (anterior) CambiarSeleccion(seleccion - 1);
            else if (siguiente) CambiarSeleccion(seleccion + 1);

            if (k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame || k.spaceKey.wasPressedThisFrame)
            {
                if (EventSystem.current != null)
                    EventSystem.current.SetSelectedGameObject(null);
                SonidoBotonesGlobal.ReproducirClick();
                botones[seleccion].onClick.Invoke();
                return;
            }
        }

        // Sincroniza selección si el usuario mueve el mouse encima de un botón
        if (m != null && m.delta.ReadValue() != Vector2.zero)
        {
            Vector2 posMouse = m.position.ReadValue();
            for (int i = 0; i < botones.Count; i++)
            {
                RectTransform rt = botones[i].GetComponent<RectTransform>();
                if (rt != null && RectTransformUtility.RectangleContainsScreenPoint(rt, posMouse, null))
                {
                    if (seleccion != i) seleccion = i;
                    break;
                }
            }
        }

        // Resalte visual suave en el botón seleccionado
        for (int i = 0; i < botones.Count; i++)
        {
            if (botones[i] == null) continue;
            float mult = (i == seleccion) ? 1.08f : 1f;
            botones[i].transform.localScale = Vector3.Lerp(
                botones[i].transform.localScale,
                escalasBase[i] * mult,
                Time.unscaledDeltaTime * 14f);
        }
    }

    void CambiarSeleccion(int nuevo)
    {
        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);
        seleccion = (nuevo + botones.Count) % botones.Count;
        SonidoBotonesGlobal.ReproducirClick();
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