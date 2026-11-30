using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using TMPro;

/// <summary>
/// Permite navegar los botones activos de cualquier panel (Game Over, Victoria,
/// confirmación de puerta, etc.) con las flechas / WASD y confirmar con Enter / Espacio / E,
/// sin perder el soporte con mouse y funcionando incluso con Time.timeScale = 0.
/// </summary>
public class NavegadorBotonesPanel : MonoBehaviour
{
    static readonly Color ColorSeleccionado = new Color(1f, 0.90f, 0.25f, 1f);
    static readonly Color ColorSeleccionDialogo = new Color(1f, 0.92f, 0.2f, 1f);
    static readonly Color FondoSeleccionadoDialogo = new Color(1f, 1f, 1f, 0.18f);
    static readonly Color FondoNormalDialogo = new Color(1f, 1f, 1f, 0f);

    readonly List<Button> botones = new List<Button>();
    readonly List<Vector3> escalasBase = new List<Vector3>();
    readonly List<Image> imagenesBotones = new List<Image>();
    readonly List<Color> coloresImagenBase = new List<Color>();
    readonly List<TMP_Text> textosTMP = new List<TMP_Text>();
    readonly List<Color> coloresTMPBase = new List<Color>();
    readonly List<Text> textosLegacy = new List<Text>();
    readonly List<Color> coloresLegacyBase = new List<Color>();

    int seleccion;
    float habilitadoDesde;
    bool estiloEleccionDialogo;

    /// <summary>
    /// Agrega (si hace falta) y refresca el navegador de botones en el panel indicado.
    /// </summary>
    public static void Activar(GameObject panel)
    {
        Activar(panel, false);
    }

    public static void Activar(GameObject panel, bool estiloEleccionDialogo)
    {
        if (panel == null) return;
        NavegadorBotonesPanel nav = panel.GetComponent<NavegadorBotonesPanel>();
        if (nav == null) nav = panel.AddComponent<NavegadorBotonesPanel>();
        nav.estiloEleccionDialogo = estiloEleccionDialogo;
        nav.RefrescarBotones();
    }

    void OnEnable()
    {
        RefrescarBotones();
    }

    void OnDisable()
    {
        RestaurarVisuales();
    }

    public void RefrescarBotones()
    {
        RestaurarVisuales();

        botones.Clear();
        escalasBase.Clear();
        imagenesBotones.Clear();
        coloresImagenBase.Clear();
        textosTMP.Clear();
        coloresTMPBase.Clear();
        textosLegacy.Clear();
        coloresLegacyBase.Clear();

        Button[] encontrados = GetComponentsInChildren<Button>(false);
        for (int i = 0; i < encontrados.Length; i++)
        {
            Button b = encontrados[i];
            if (b == null || !b.gameObject.activeInHierarchy || !b.interactable) continue;

            botones.Add(b);
            escalasBase.Add(b.transform.localScale);

            Image imagen = b.targetGraphic as Image;
            imagenesBotones.Add(imagen);
            coloresImagenBase.Add(imagen != null ? imagen.color : Color.white);

            TMP_Text tmp = b.GetComponentInChildren<TMP_Text>(true);
            textosTMP.Add(tmp);
            coloresTMPBase.Add(tmp != null ? tmp.color : Color.white);

            Text leg = tmp == null ? b.GetComponentInChildren<Text>(true) : null;
            textosLegacy.Add(leg);
            coloresLegacyBase.Add(leg != null ? leg.color : Color.white);
        }

        seleccion = 0;
        habilitadoDesde = Time.unscaledTime + 0.35f;

        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);

        AplicarColores();
    }

    void RestaurarVisuales()
    {
        for (int i = 0; i < botones.Count; i++)
        {
            if (botones[i] != null) botones[i].transform.localScale = escalasBase[i];
            if (imagenesBotones[i] != null) imagenesBotones[i].color = coloresImagenBase[i];
            if (textosTMP[i] != null) textosTMP[i].color = coloresTMPBase[i];
            if (textosLegacy[i] != null) textosLegacy[i].color = coloresLegacyBase[i];
        }
    }

    void AplicarColores()
    {
        for (int i = 0; i < botones.Count; i++)
        {
            bool sel = (i == seleccion);
            if (estiloEleccionDialogo && imagenesBotones[i] != null)
                imagenesBotones[i].color = sel ? FondoSeleccionadoDialogo : FondoNormalDialogo;
            if (textosTMP[i] != null)
                textosTMP[i].color = sel
                    ? (estiloEleccionDialogo ? ColorSeleccionDialogo : ColorSeleccionado)
                    : coloresTMPBase[i];
            if (textosLegacy[i] != null)
                textosLegacy[i].color = sel ? ColorSeleccionado : coloresLegacyBase[i];
        }
    }

    void Update()
    {
        if (botones.Count == 0) return;

        // Si el menú de pausa de minijuego está encima, no robar teclas
        if (MenuSalirMinijuego.Pausado) return;

        Keyboard k = Keyboard.current;
        Mouse m = Mouse.current;

        if (k != null)
        {
            bool anterior = k.upArrowKey.wasPressedThisFrame || k.wKey.wasPressedThisFrame
                         || k.leftArrowKey.wasPressedThisFrame || k.aKey.wasPressedThisFrame;
            bool siguiente = k.downArrowKey.wasPressedThisFrame || k.sKey.wasPressedThisFrame
                          || k.rightArrowKey.wasPressedThisFrame || k.dKey.wasPressedThisFrame;

            if (anterior && botones.Count > 1)
            {
                CambiarSeleccion(seleccion - 1);
            }
            else if (siguiente && botones.Count > 1)
            {
                CambiarSeleccion(seleccion + 1);
            }

            bool confirmar = k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame
                          || k.spaceKey.wasPressedThisFrame || k.eKey.wasPressedThisFrame;

            if (confirmar && Time.unscaledTime >= habilitadoDesde)
            {
                if (EventSystem.current != null)
                    EventSystem.current.SetSelectedGameObject(null);

                SonidoBotonesGlobal.ReproducirClick();
                Button elegido = botones[seleccion];
                if (elegido != null && elegido.interactable)
                    elegido.onClick.Invoke();
                return;
            }
        }

        // Sincronizar selección cuando se mueve el mouse sobre algún botón
        if (m != null && m.delta.ReadValue() != Vector2.zero)
        {
            Vector2 pos = m.position.ReadValue();
            Canvas c = GetComponentInParent<Canvas>();
            Camera cam = (c != null && c.renderMode != RenderMode.ScreenSpaceOverlay) ? c.worldCamera : null;

            for (int i = 0; i < botones.Count; i++)
            {
                if (botones[i] == null) continue;
                RectTransform rt = botones[i].GetComponent<RectTransform>();
                if (rt != null && RectTransformUtility.RectangleContainsScreenPoint(rt, pos, cam))
                {
                    if (seleccion != i)
                    {
                        seleccion = i;
                        AplicarColores();
                    }
                    break;
                }
            }
        }

        // Animación suave de escala en el botón seleccionado
        for (int i = 0; i < botones.Count; i++)
        {
            if (botones[i] == null) continue;
            float mult = (i == seleccion) ? (estiloEleccionDialogo ? 1.12f : 1.10f) : 1f;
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
        AplicarColores();
        SonidoBotonesGlobal.ReproducirClick();
    }
}
