using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using TMPro;

// Pantalla de créditos de P: MISSION.
// Se construye sola por código encima del menú principal.
// Para abrirla:  panelCreditos.Abrir();     Para cerrarla: botón VOLVER, Esc o Retroceso.
public class PanelCreditos : MonoBehaviour
{
    [Header("Textos de los créditos")]
    public string titulo = "CRÉDITOS";
    public string subtitulo = "P: MISSION  ·  RECORRIDO VIRTUAL";
    public string encabezadoEquipo = "DESARROLLADO POR";
    public string[] integrantes =
    {
        "Nombre del integrante 1",
        "Nombre del integrante 2",
        "Nombre del integrante 3",
        "Nombre del integrante 4"
    };
    public string hechoCon = "HECHO CON UNITY  ·  2026";
    public string despedida = "¡GRACIAS POR JUGAR!";
    public string textoBoton = "VOLVER";

    [Header("Apariencia (opcional, pero se ve mucho mejor)")]
    public TMP_FontAsset fuente;          // la misma fuente del título P: MISSION
    public Sprite spriteMarco;            // panel_redondo
    public Sprite[] framesEstrella;       // estrella_01 ... estrella_10
    public bool bordeEnTitulo = true;     // desactívalo si tu fuente pixel se ve rara con borde

    [Header("Fondo de atrás")]
    [Range(0f, 1f)] public float oscuridadFondo = 0.93f;   // 1 = negro total
    public GameObject[] ocultarMientrasAbierto;              // arrastra PanelMenu y btn_Titulo

    [Header("Sonido (opcional)")]
    public AudioClip sonidoClick;

    public bool Abierto { get; private set; }

    // ---------- colores del juego ----------
    static readonly Color Dorado = new Color(1f, 0.87f, 0.35f);
    static readonly Color DoradoOscuro = new Color(0.96f, 0.58f, 0.12f);
    static readonly Color Lila = new Color(0.72f, 0.66f, 0.95f);
    static readonly Color Cian = new Color(0.45f, 0.9f, 1f);
    static readonly Color FondoCarta = new Color(0.07f, 0.05f, 0.16f, 0.95f);

    class Linea
    {
        public RectTransform interior;
        public CanvasGroup grupo;
        public bool flotar, latir;
    }

    readonly List<Linea> lineas = new List<Linea>();
    GameObject canvasGO;
    CanvasGroup grupoRaiz;
    Image velo;
    RectTransform carta;
    RectTransform botonRT;
    Button boton;
    AudioSource audioFuente;
    bool construido, cerrando, menuOculto;
    float t, tCierre, escalaBoton = 1f;

    void Awake()
    {
        Construir();
    }

    // ====================== Abrir / Cerrar ======================

    public void Abrir()
    {
        if (!construido) Construir();
        if (Abierto && !cerrando) return;

        canvasGO.SetActive(true);
        grupoRaiz.alpha = 1f;
        t = 0f;
        cerrando = false;
        Abierto = true;
        foreach (Linea l in lineas) l.grupo.alpha = 0f;
        carta.localScale = Vector3.one * 0.7f;
        velo.color = new Color(0f, 0f, 0f, 0f);

        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(boton.gameObject);

        Sonar();
    }

    public void Cerrar()
    {
        if (!Abierto || cerrando) return;
        cerrando = true;
        tCierre = 0f;
        MostrarMenu(true);   // el menú vuelve a aparecer mientras se desvanecen los créditos
        Sonar();
    }

    void MostrarMenu(bool visible)
    {
        menuOculto = !visible;
        if (ocultarMientrasAbierto == null) return;
        foreach (GameObject go in ocultarMientrasAbierto)
            if (go != null) go.SetActive(visible);
    }

    void Sonar()
    {
        if (sonidoClick != null) audioFuente.PlayOneShot(sonidoClick);
    }

    // ====================== Animación ======================

    void Update()
    {
        if (!construido || !canvasGO.activeSelf) return;
        float dt = Time.unscaledDeltaTime;

        if (cerrando)
        {
            tCierre += dt;
            float k = Mathf.Clamp01(tCierre / 0.22f);
            grupoRaiz.alpha = 1f - k;
            carta.localScale = Vector3.one * Mathf.Lerp(1f, 0.92f, k);
            if (k >= 1f)
            {
                canvasGO.SetActive(false);
                cerrando = false;
                Abierto = false;
            }
            return;
        }

        t += dt;

        // Entrada: el fondo se oscurece y la tarjeta "rebota" al aparecer
        float a = Mathf.Clamp01(t / 0.35f);
        velo.color = new Color(0f, 0f, 0f, oscuridadFondo * a);
        carta.localScale = Vector3.one * Mathf.LerpUnclamped(0.7f, 1f, EaseOutBack(a));

        // Cuando el fondo ya está oscuro, se esconden el título y los botones del menú
        if (a >= 1f && !menuOculto) MostrarMenu(false);

        // Cada línea aparece una tras otra, subiendo un poquito
        for (int i = 0; i < lineas.Count; i++)
        {
            Linea l = lineas[i];
            float k = Mathf.Clamp01((t - (0.2f + i * 0.07f)) / 0.3f);
            float e = 1f - Mathf.Pow(1f - k, 3f);
            l.grupo.alpha = e;

            float y = (1f - e) * -26f;
            if (l.flotar) y += Mathf.Sin(t * 2f) * 5f;                 // el título flota suavecito
            l.interior.anchoredPosition = new Vector2(0f, y);

            if (l.latir)                                                // "¡Gracias por jugar!" late
                l.interior.localScale = Vector3.one * (1f + 0.045f * Mathf.Sin(t * 4f) * e);
        }

        // El botón crece un poco cuando pasas el mouse encima
        bool sobre = false;
        Mouse m = Mouse.current;
        if (m != null)
            sobre = RectTransformUtility.RectangleContainsScreenPoint(botonRT, m.position.ReadValue(), null);
        escalaBoton = Mathf.Lerp(escalaBoton, sobre ? 1.08f : 1f, dt * 12f);
        botonRT.localScale = Vector3.one * escalaBoton;

        // Teclas para salir
        Keyboard kb = Keyboard.current;
        if (kb != null && t > 0.3f && (kb.escapeKey.wasPressedThisFrame || kb.backspaceKey.wasPressedThisFrame))
            Cerrar();
    }

    static float EaseOutBack(float x)
    {
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        return 1f + c3 * Mathf.Pow(x - 1f, 3f) + c1 * Mathf.Pow(x - 1f, 2f);
    }

    // ====================== Construcción ======================

    void Construir()
    {
        if (construido) return;
        construido = true;

        audioFuente = gameObject.AddComponent<AudioSource>();
        audioFuente.playOnAwake = false;
        audioFuente.spatialBlend = 0f;

        // Canvas propio, siempre encima del menú
        canvasGO = new GameObject("CanvasCreditos", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(CanvasGroup));
        canvasGO.transform.SetParent(transform, false);
        Canvas canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 50;
        CanvasScaler cs = canvasGO.GetComponent<CanvasScaler>();
        cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        cs.referenceResolution = new Vector2(1920f, 1080f);
        cs.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        cs.matchWidthOrHeight = 0.5f;
        grupoRaiz = canvasGO.GetComponent<CanvasGroup>();
        Transform raiz = canvasGO.transform;

        // Velo oscuro (también bloquea los clics al menú de atrás)
        velo = NuevoImage("Velo", raiz);
        velo.color = new Color(0f, 0f, 0f, oscuridadFondo);
        Estirar(velo.rectTransform);

        // Estrellitas a los lados
        RectTransform zonaEstrellas = NuevoRT("Estrellas", raiz);
        Estirar(zonaEstrellas);
        CrearEstrellas(zonaEstrellas);

        // Tarjeta central
        Image imgCarta = NuevoImage("Tarjeta", raiz);
        carta = imgCarta.rectTransform;
        carta.anchorMin = carta.anchorMax = carta.pivot = new Vector2(0.5f, 0.5f);
        carta.sizeDelta = new Vector2(980f, 800f);
        if (spriteMarco != null)
        {
            imgCarta.sprite = spriteMarco;
            imgCarta.type = Image.Type.Sliced;
            imgCarta.pixelsPerUnitMultiplier = 0.2f;
            imgCarta.color = Color.white;
        }
        else
        {
            imgCarta.color = FondoCarta;
            Outline o = imgCarta.gameObject.AddComponent<Outline>();
            o.effectColor = Lila;
            o.effectDistance = new Vector2(5f, -5f);
        }

        VerticalLayoutGroup vlg = carta.gameObject.AddComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(60, 60, 48, 40);
        vlg.spacing = 6f;
        vlg.childAlignment = TextAnchor.UpperCenter;
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;
        ContentSizeFitter csf = carta.gameObject.AddComponent<ContentSizeFitter>();
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        // ---- Contenido ----
        TMP_Text tTitulo = AgregarTexto(titulo, 96f, Color.white, 104f, out Linea lTitulo);
        tTitulo.enableVertexGradient = true;
        tTitulo.colorGradient = new VertexGradient(Dorado, Dorado, DoradoOscuro, DoradoOscuro);
        if (bordeEnTitulo)
        {
            tTitulo.outlineWidth = 0.18f;
            tTitulo.outlineColor = new Color32(70, 30, 0, 255);
        }
        lTitulo.flotar = true;

        AgregarTexto(subtitulo, 30f, Lila, 40f, out _);
        AgregarDivisor();
        AgregarTexto(encabezadoEquipo, 40f, Cian, 50f, out _);
        foreach (string n in integrantes)
            AgregarTexto(n, 46f, Color.white, 54f, out _);
        AgregarDivisor();
        AgregarTexto(hechoCon, 32f, Lila, 42f, out _);
        AgregarDivisor();
        TMP_Text tGracias = AgregarTexto(despedida, 60f, Dorado, 72f, out Linea lGracias);
        tGracias.enableVertexGradient = true;
        tGracias.colorGradient = new VertexGradient(Dorado, Dorado, DoradoOscuro, DoradoOscuro);
        lGracias.latir = true;

        AgregarBoton();

        canvasGO.SetActive(false);
    }

    Linea NuevaLinea(float alto)
    {
        RectTransform cont = NuevoRT("Linea", carta);
        LayoutElement le = cont.gameObject.AddComponent<LayoutElement>();
        le.minHeight = alto;
        le.preferredHeight = alto;
        Linea l = new Linea { grupo = cont.gameObject.AddComponent<CanvasGroup>() };
        lineas.Add(l);
        return l;
    }

    TMP_Text AgregarTexto(string texto, float tamano, Color color, float alto, out Linea linea)
    {
        linea = NuevaLinea(alto);
        Transform padre = linea.grupo.transform;

        GameObject go = new GameObject("Texto", typeof(RectTransform));
        go.transform.SetParent(padre, false);
        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        if (fuente != null) tmp.font = fuente;
        tmp.text = texto;
        tmp.fontSize = tamano;
        tmp.color = color;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.raycastTarget = false;
        tmp.textWrappingMode = TextWrappingModes.NoWrap;
        Estirar(tmp.rectTransform);

        linea.interior = tmp.rectTransform;
        return tmp;
    }

    void AgregarDivisor()
    {
        Linea l = NuevaLinea(30f);
        RectTransform interior = NuevoRT("Divisor", l.grupo.transform);
        Estirar(interior);
        l.interior = interior;

        Image barra = NuevoImage("Barra", interior);
        barra.color = new Color(Lila.r, Lila.g, Lila.b, 0.55f);
        Centrar(barra.rectTransform, new Vector2(700f, 4f));

        // rombito dorado al centro
        Image rombo = NuevoImage("Rombo", interior);
        rombo.color = Dorado;
        Centrar(rombo.rectTransform, new Vector2(14f, 14f));
        rombo.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 45f);
    }

    void AgregarBoton()
    {
        Linea l = NuevaLinea(118f);
        Image img = NuevoImage("BotonVolver", l.grupo.transform);
        botonRT = img.rectTransform;
        Centrar(botonRT, new Vector2(380f, 92f));
        botonRT.anchoredPosition = Vector2.zero;
        img.raycastTarget = true;

        if (spriteMarco != null)
        {
            img.sprite = spriteMarco;
            img.type = Image.Type.Sliced;
            img.pixelsPerUnitMultiplier = 0.25f;
        }
        img.color = Color.white;

        boton = img.gameObject.AddComponent<Button>();
        ColorBlock cb = boton.colors;
        cb.normalColor = spriteMarco != null ? new Color(0.6f, 0.95f, 1f) : new Color(0.2f, 0.16f, 0.4f);
        cb.highlightedColor = spriteMarco != null ? Color.white : new Color(0.3f, 0.24f, 0.55f);
        cb.selectedColor = cb.highlightedColor;
        cb.pressedColor = new Color(0.75f, 0.75f, 0.75f);
        boton.colors = cb;
        boton.onClick.AddListener(Cerrar);

        GameObject go = new GameObject("Texto", typeof(RectTransform));
        go.transform.SetParent(botonRT, false);
        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        if (fuente != null) tmp.font = fuente;
        tmp.text = textoBoton;
        tmp.fontSize = 44f;
        tmp.color = Color.white;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.raycastTarget = false;
        Estirar(tmp.rectTransform);

        l.interior = botonRT;
    }

    // ====================== Estrellas ======================

    void CrearEstrellas(RectTransform zona)
    {
        if (framesEstrella == null || framesEstrella.Length == 0) return;

        for (int i = 0; i < 12; i++)
        {
            Image img = NuevoImage("Estrella", zona);
            img.preserveAspect = true;
            img.raycastTarget = false;
            img.enabled = false;

            // a los lados de la tarjeta, nunca encima del texto
            bool izquierda = i % 2 == 0;
            float x = izquierda ? Random.Range(0.04f, 0.22f) : Random.Range(0.78f, 0.96f);
            Vector2 ancla = new Vector2(x, Random.Range(0.08f, 0.92f));
            RectTransform rt = img.rectTransform;
            rt.anchorMin = rt.anchorMax = ancla;
            rt.anchoredPosition = Vector2.zero;
            float lado = 16f * Random.Range(3, 6);
            rt.sizeDelta = new Vector2(lado, lado);

            StartCoroutine(Titilar(img));
        }
    }

    IEnumerator Titilar(Image img)
    {
        yield return new WaitForSecondsRealtime(Random.Range(0f, 2.5f));
        WaitForSecondsRealtime espera = new WaitForSecondsRealtime(1f / 12f);
        while (true)
        {
            img.enabled = true;
            foreach (Sprite f in framesEstrella)
            {
                img.sprite = f;
                yield return espera;
            }
            img.enabled = false;
            yield return new WaitForSecondsRealtime(Random.Range(0.4f, 2.5f));
        }
    }

    // ====================== Utilidades ======================

    static RectTransform NuevoRT(string nombre, Transform padre)
    {
        GameObject go = new GameObject(nombre, typeof(RectTransform));
        go.transform.SetParent(padre, false);
        return go.GetComponent<RectTransform>();
    }

    static Image NuevoImage(string nombre, Transform padre)
    {
        GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(padre, false);
        Image img = go.GetComponent<Image>();
        img.raycastTarget = false;
        return img;
    }

    static void Estirar(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = Vector2.zero;
    }

    static void Centrar(RectTransform rt, Vector2 tamano)
    {
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = tamano;
    }
}