using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Video;
using TMPro;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class IntroVideo : MonoBehaviour
{
    public VideoPlayer videoLazo;
    public string escenaDelJuego;

    VideoPlayer videoInicio;
    bool listo = false;            // el primer video ya terminó
    bool lazoPreparado = false;
    bool lazoIniciado = false;
    bool lazoVisible = false;
    bool esperandoMensajePlantaBaja;
    GameObject canvasMensajePlantaBaja;

    void Start()
    {
        esperandoMensajePlantaBaja = ContadorMedallas.ConsumirMensajePlantaAlta();
        if (esperandoMensajePlantaBaja)
            CrearMensajePlantaBaja();

        videoInicio = GetComponent<VideoPlayer>();
        videoInicio.playOnAwake = false;
        videoInicio.isLooping = false;
        videoInicio.skipOnDrop = false;

        videoLazo.playOnAwake = false;
        videoLazo.isLooping = true;
        videoLazo.skipOnDrop = false;
        videoLazo.prepareCompleted += (v) =>
        {
            lazoPreparado = true;
            if (listo) IniciarLazo();
        };
        videoLazo.Prepare();

        videoInicio.prepareCompleted += (v) =>
        {
            if (!esperandoMensajePlantaBaja)
                v.Play();
        };
        videoInicio.loopPointReached += (v) =>
        {
            listo = true;
            if (lazoPreparado) IniciarLazo();
        };
        videoInicio.Prepare();
    }

    void IniciarLazo()
    {
        if (lazoIniciado) return;
        lazoIniciado = true;
        videoLazo.sendFrameReadyEvents = true;
        videoLazo.frameReady += AlPrimerCuadroDelLazo;
        videoLazo.Play();
    }

    // Cuando el lazo ya dibujó su primer cuadro, escondemos el primer video
    void AlPrimerCuadroDelLazo(VideoPlayer vp, long frame)
    {
        if (lazoVisible) return;
        lazoVisible = true;
        videoLazo.frameReady -= AlPrimerCuadroDelLazo;
        videoLazo.sendFrameReadyEvents = false;
        videoInicio.targetCameraAlpha = 0f;
    }

    void Update()
    {
        if (esperandoMensajePlantaBaja && ContinuarPresionado())
        {
            esperandoMensajePlantaBaja = false;
            if (canvasMensajePlantaBaja != null)
                Destroy(canvasMensajePlantaBaja);
            if (videoInicio.isPrepared)
                videoInicio.Play();
            return;
        }

        if (listo && ContinuarPresionado())
        {
            SceneManager.LoadScene(escenaDelJuego);
        }
    }

    void CrearMensajePlantaBaja()
    {
        canvasMensajePlantaBaja = new GameObject(
            "CanvasMensajePlantaBaja",
            typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));

        Canvas canvas = canvasMensajePlantaBaja.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.overrideSorting = true;
        canvas.sortingOrder = 200;

        CanvasScaler scaler = canvasMensajePlantaBaja.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

        Image fondo = CrearImagen("Fondo", canvas.transform, new Vector2(1920f, 1080f));
        fondo.color = Color.black;
        RectTransform fondoRect = fondo.rectTransform;
        fondoRect.anchorMin = Vector2.zero;
        fondoRect.anchorMax = Vector2.one;
        fondoRect.offsetMin = Vector2.zero;
        fondoRect.offsetMax = Vector2.zero;

        Image panel = CrearImagen("PanelMensaje", fondo.transform, new Vector2(1240f, 550f));
        panel.color = new Color(0.035f, 0.055f, 0.16f, 0.98f);
        Outline borde = panel.gameObject.AddComponent<Outline>();
        borde.effectColor = new Color(0.24f, 0.40f, 0.95f, 1f);
        borde.effectDistance = new Vector2(5f, -5f);

        CrearTexto(panel.transform, "Titulo", "¡PLANTA BAJA SUPERADA!",
            new Vector2(0f, 175f), new Vector2(1120f, 100f), 58f,
            new Color(0.2f, 1f, 0.24f, 1f));

        CrearTexto(panel.transform, "Mensaje",
            "Superaste los 4 minijuegos\n" +
            "y reuniste las 4 medallas.\n" +
            "Ahora te esperan otros 4 retos\n" +
            "en la planta alta, antes del hacker.",
            new Vector2(0f, -30f), new Vector2(1120f, 280f), 36f, Color.white);

        CrearTexto(panel.transform, "Indicacion",
            "PRESIONA ESPACIO O ENTER PARA CONTINUAR",
            new Vector2(0f, -205f), new Vector2(1120f, 70f), 30f,
            new Color(1f, 0.82f, 0.32f, 1f));
    }

    static Image CrearImagen(string nombre, Transform padre, Vector2 tamano)
    {
        GameObject objeto = new GameObject(nombre, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        objeto.transform.SetParent(padre, false);
        RectTransform rect = objeto.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = tamano;
        Image imagen = objeto.GetComponent<Image>();
        imagen.raycastTarget = false;
        return imagen;
    }

    static void CrearTexto(Transform padre, string nombre, string contenido,
        Vector2 posicion, Vector2 tamano, float fuente, Color color)
    {
        GameObject objeto = new GameObject(nombre, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        objeto.transform.SetParent(padre, false);
        RectTransform rect = objeto.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = posicion;
        rect.sizeDelta = tamano;

        TextMeshProUGUI texto = objeto.GetComponent<TextMeshProUGUI>();
        texto.text = contenido;
        TMP_FontAsset fuentePixel = FuenteDialogos.Obtener();
        if (fuentePixel != null)
            texto.font = fuentePixel;
        texto.fontSize = fuente;
        texto.fontStyle = FontStyles.Bold;
        texto.color = color;
        texto.alignment = TextAlignmentOptions.Center;
        texto.textWrappingMode = TextWrappingModes.Normal;
        texto.raycastTarget = false;
    }

    bool ContinuarPresionado()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null &&
               (Keyboard.current.enterKey.wasPressedThisFrame ||
                Keyboard.current.numpadEnterKey.wasPressedThisFrame ||
                Keyboard.current.spaceKey.wasPressedThisFrame);
#else
        return Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)
            || Input.GetKeyDown(KeyCode.Space);
#endif
    }
}
