using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

// Menú de pausa y salida para los minijuegos que no tienen uno propio.
// Se crea automáticamente al entrar a cada minijuego (botón "II" arriba a la derecha o tecla ESC).
// Opciones: CONTINUAR, REINICIAR y SALIR AL MAPA.
public class MenuSalirMinijuego : MonoBehaviour
{
    public static bool Pausado { get; private set; }
    public static bool SobreBotonPausa { get; private set; }

    // Escenas donde se activa y a qué mapa regresan al salir
    static readonly (string minijuego, string regreso, float offsetDer, float offsetArr)[] ConfigEscenas =
    {
        ("MinijuegoGitCatch",       "Salones",    36f, 50f),
        ("memoryMatch",             "Salones",    36f, 50f),
        ("FlappyVR",                "Biblioteca", 36f, 50f),
        ("FastTyperScene",          "Salones",    36f, 50f),
        ("MiniJuego_Laberinto",     "PlantaAlta", 36f, 50f),
        ("Minijuego_Oracle",        "PlantaAlta", 36f, 50f),
        ("Minijuego_Rompecabezas",  "PlantaAlta", 405f, 45f),
    };

    const float BarraAncho = 10f;
    const float BarraAlto = 36f;
    const float BarraSeparacion = 22f;
    const float DuracionFade = 0.18f;

    static readonly Color Oro = new Color(0.925f, 0.784f, 0.431f);
    static readonly Color Blanco = new Color(0.94f, 0.94f, 0.97f);
    static readonly Color Apagado = new Color(0.55f, 0.55f, 0.59f);
    static readonly Color RojoSuave = new Color(0.95f, 0.42f, 0.42f);

    string escenaRegreso = "Salones";
    float distDerecha = 36f;
    float distArriba = 50f;

    TMP_FontAsset fuente;
    GameObject panel, botonPausaGO;
    CanvasGroup panelCG;
    RectTransform botonPausaRT;
    Image botonBarra1, botonBarra2;
    readonly RectTransform[] botonesRT = new RectTransform[3];
    readonly TextMeshProUGUI[] botonesTxt = new TextMeshProUGUI[3];
    readonly string[] etiquetas = { "CONTINUAR", "REINICIAR", "SALIR AL MAPA" };

    bool abierto;
    int seleccion;
    float fade;
    float timeScaleAnterior = 1f;
    bool cursorVisibleAnterior;
    CursorLockMode lockAnterior;

    // Referencias opcionales a managers de la escena actual
    MinijuegoManager laberintoMgr;
    OracleGame oracleMgr;
    RompecabezasManager rompecabezasMgr;
    FastTyperManager fastTyperMgr;
    Puntaje flappyMgr;
    GitCatchManager gitCatchMgr;
    MemoryMatchManager memoryMgr;

    // ---------------- Creación automática ----------------

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ReiniciarEstaticos()
    {
        Pausado = false;
        SobreBotonPausa = false;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Arrancar()
    {
        SceneManager.sceneLoaded -= AlCargarEscena;
        SceneManager.sceneLoaded += AlCargarEscena;
        CrearSiCorresponde(SceneManager.GetActiveScene().name);
    }

    static void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        Pausado = false;
        SobreBotonPausa = false;
        CrearSiCorresponde(escena.name);
    }

    static void CrearSiCorresponde(string nombreEscena)
    {
        if (FindFirstObjectByType<MenuSalirMinijuego>() != null) return;

        for (int i = 0; i < ConfigEscenas.Length; i++)
        {
            if (ConfigEscenas[i].minijuego == nombreEscena)
            {
                GameObject go = new GameObject("MenuSalirMinijuego");
                MenuSalirMinijuego m = go.AddComponent<MenuSalirMinijuego>();
                m.escenaRegreso = ConfigEscenas[i].regreso;
                m.distDerecha = ConfigEscenas[i].offsetDer;
                m.distArriba = ConfigEscenas[i].offsetArr;
                return;
            }
        }
    }

    void Start()
    {
        laberintoMgr = FindFirstObjectByType<MinijuegoManager>();
        oracleMgr = FindFirstObjectByType<OracleGame>();
        rompecabezasMgr = FindFirstObjectByType<RompecabezasManager>();
        fastTyperMgr = FindFirstObjectByType<FastTyperManager>();
        flappyMgr = FindFirstObjectByType<Puntaje>();
        gitCatchMgr = FindFirstObjectByType<GitCatchManager>();
        memoryMgr = FindFirstObjectByType<MemoryMatchManager>();

        if (memoryMgr != null && memoryMgr.panelPausa != null)
            memoryMgr.panelPausa.SetActive(false);

        // Usa la escena de regreso configurada en el manager si existe y es válida
        if (flappyMgr != null && !string.IsNullOrEmpty(flappyMgr.escenaRegreso))
            escenaRegreso = flappyMgr.escenaRegreso;
        else if (fastTyperMgr != null && !string.IsNullOrEmpty(fastTyperMgr.escenaSalon))
            escenaRegreso = fastTyperMgr.escenaSalon;
        else if (oracleMgr != null && !string.IsNullOrEmpty(oracleMgr.escenaDeRegreso))
            escenaRegreso = oracleMgr.escenaDeRegreso;
        else if (rompecabezasMgr != null && !string.IsNullOrEmpty(rompecabezasMgr.escenaDeRegreso))
            escenaRegreso = rompecabezasMgr.escenaDeRegreso;

        Construir();
        panel.SetActive(false);
    }

    void OnDestroy()
    {
        if (abierto)
        {
            Time.timeScale = timeScaleAnterior;
            Cursor.visible = cursorVisibleAnterior;
            Cursor.lockState = lockAnterior;
        }
        Pausado = false;
        SobreBotonPausa = false;
    }

    // ---------------- Lógica ----------------

    bool MinijuegoTerminado()
    {
        if (laberintoMgr != null && !laberintoMgr.Jugando) return true;
        if (oracleMgr != null && oracleMgr.EnFin) return true;
        if (rompecabezasMgr != null && !rompecabezasMgr.Jugando) return true;
        if (gitCatchMgr != null && gitCatchMgr.panelGameOver != null && gitCatchMgr.panelGameOver.activeInHierarchy) return true;
        if (memoryMgr != null && memoryMgr.panelGameOver != null && memoryMgr.panelGameOver.activeInHierarchy) return true;
        if (flappyMgr != null && flappyMgr.panelResultado != null && flappyMgr.panelResultado.activeInHierarchy) return true;
        if (fastTyperMgr != null)
        {
            if (fastTyperMgr.panelVictoria != null && fastTyperMgr.panelVictoria.activeInHierarchy) return true;
            if (fastTyperMgr.panelDerrota != null && fastTyperMgr.panelDerrota.activeInHierarchy) return true;
        }
        return false;
    }

    bool PuedePausar()
    {
        if (Pausado) return false;
        if (MinijuegoTerminado()) return false;
        if (Time.timeScale == 0f) return false;
        return true;
    }

    void Update()
    {
        Keyboard k = Keyboard.current;
        Mouse m = Mouse.current;

        bool mostrarBoton = !abierto && PuedePausar();
        botonPausaGO.SetActive(mostrarBoton);

        if (mostrarBoton)
        {
            bool sobre = Sobre(botonPausaRT);
            SobreBotonPausa = sobre;
            Hover(botonPausaRT, 1f);
            Color cb = sobre ? Oro : Blanco;
            botonBarra1.color = cb;
            botonBarra2.color = cb;
        }
        else
        {
            SobreBotonPausa = false;
        }

        bool teclaEsc = k != null && k.escapeKey.wasPressedThisFrame;

        // ----- Jugando -----
        if (!abierto)
        {
            if (teclaEsc && PuedePausar()) { Pausar(); return; }
            if (mostrarBoton && Clic(botonPausaRT)) Pausar();
            return;
        }

        // ----- Menú abierto -----
        fade = Mathf.MoveTowards(fade, 1f, Time.unscaledDeltaTime / DuracionFade);
        panelCG.alpha = fade;

        if (teclaEsc) { Reanudar(); return; }

        if (k != null)
        {
            if (k.upArrowKey.wasPressedThisFrame || k.wKey.wasPressedThisFrame
             || k.leftArrowKey.wasPressedThisFrame || k.aKey.wasPressedThisFrame)
                Seleccionar(seleccion - 1);
            if (k.downArrowKey.wasPressedThisFrame || k.sKey.wasPressedThisFrame
             || k.rightArrowKey.wasPressedThisFrame || k.dKey.wasPressedThisFrame)
                Seleccionar(seleccion + 1);
        }

        if (m != null && m.delta.ReadValue() != Vector2.zero)
        {
            for (int i = 0; i < botonesRT.Length; i++)
                if (Sobre(botonesRT[i])) Seleccionar(i);
        }

        for (int i = 0; i < botonesRT.Length; i++)
            if (Clic(botonesRT[i])) { Seleccionar(i); Activar(i); return; }

        if (k != null && (k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame
                       || k.spaceKey.wasPressedThisFrame || k.eKey.wasPressedThisFrame))
        {
            Activar(seleccion);
            return;
        }

        for (int i = 0; i < botonesRT.Length; i++)
        {
            bool sel = (i == seleccion);
            string txt = sel ? "> " + etiquetas[i] + " <" : etiquetas[i];
            if (botonesTxt[i].text != txt) botonesTxt[i].text = txt;
            Color colorSel = (i == 2) ? RojoSuave : Oro;
            botonesTxt[i].color = sel ? colorSel : Apagado;
            botonesRT[i].localScale = Vector3.Lerp(botonesRT[i].localScale,
                Vector3.one * (sel ? 1.06f : 1f), Time.unscaledDeltaTime * 14f);
        }
    }

    void Seleccionar(int i)
    {
        int n = botonesRT.Length;
        int nuevo = (i + n) % n;
        if (nuevo == seleccion) return;
        seleccion = nuevo;
        Click();
    }

    void Activar(int i)
    {
        if (i == 0) Reanudar();
        else if (i == 1) Reiniciar();
        else SalirAlMapa();
    }

    public void Pausar()
    {
        if (abierto || !PuedePausar()) return;

        abierto = true;
        Pausado = true;
        seleccion = 0;

        timeScaleAnterior = Time.timeScale;
        Time.timeScale = 0f;

        cursorVisibleAnterior = Cursor.visible;
        lockAnterior = Cursor.lockState;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        if (fastTyperMgr != null && fastTyperMgr.inputRespuesta != null)
        {
            fastTyperMgr.inputRespuesta.DeactivateInputField();
            fastTyperMgr.inputRespuesta.interactable = false;
        }

        fade = 0f;
        panelCG.alpha = 0f;
        panel.SetActive(true);
        Click();
    }

    public void Reanudar()
    {
        if (!abierto) return;

        abierto = false;
        panel.SetActive(false);
        Time.timeScale = timeScaleAnterior;
        Cursor.visible = cursorVisibleAnterior;
        Cursor.lockState = lockAnterior;

        if (fastTyperMgr != null && fastTyperMgr.inputRespuesta != null)
        {
            fastTyperMgr.inputRespuesta.interactable = true;
            fastTyperMgr.inputRespuesta.ActivateInputField();
        }

        Click();
        StartCoroutine(SoltarBloqueo());
    }

    void Reiniciar()
    {
        Click();
        Time.timeScale = 1f;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        abierto = false;
        Pausado = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void SalirAlMapa()
    {
        Click();
        SonidosLaberinto.PararMusica();
        Time.timeScale = 1f;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        abierto = false;
        Pausado = false;
        SceneManager.LoadScene(escenaRegreso);
    }

    IEnumerator SoltarBloqueo()
    {
        yield return null;
        yield return null;
        Pausado = false;
    }

    void Click()
    {
        SonidoBotonesGlobal.ReproducirClick();
    }

    // ---------------- Mouse ----------------

    static bool Sobre(RectTransform rt)
    {
        return Mouse.current != null &&
            RectTransformUtility.RectangleContainsScreenPoint(rt, Mouse.current.position.ReadValue(), null);
    }

    static bool Clic(RectTransform rt)
    {
        return Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && Sobre(rt);
    }

    static void Hover(RectTransform rt, float escalaBase)
    {
        rt.localScale = Vector3.Lerp(rt.localScale,
            Vector3.one * escalaBase * (Sobre(rt) ? 1.08f : 1f), Time.unscaledDeltaTime * 14f);
    }

    // ---------------- Interfaz por código ----------------

    void Construir()
    {
        fuente = FuenteDialogos.Obtener();

        GameObject cgo = new GameObject("CanvasMenuSalirMinijuego", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        cgo.transform.SetParent(transform, false);
        Canvas canvas = cgo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 500; // arriba de los HUD de minijuegos, abajo de MenuFinal (1000)

        CanvasScaler cs = cgo.GetComponent<CanvasScaler>();
        cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        cs.referenceResolution = new Vector2(1920f, 1080f);
        cs.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

        // --- Botón de pausa "II" arriba a la derecha ---
        botonPausaGO = Hijo("BotonPausaMinijuego", cgo.transform, typeof(Image));
        Image bgBtn = botonPausaGO.GetComponent<Image>();
        bgBtn.color = new Color(0f, 0f, 0f, 0.45f);
        bgBtn.raycastTarget = true;

        botonPausaRT = botonPausaGO.GetComponent<RectTransform>();
        botonPausaRT.anchorMin = botonPausaRT.anchorMax = new Vector2(1f, 1f);
        botonPausaRT.pivot = new Vector2(1f, 0.5f);
        botonPausaRT.anchoredPosition = new Vector2(-distDerecha, -distArriba);
        botonPausaRT.sizeDelta = new Vector2(72f, 64f);

        botonBarra1 = NuevaBarra(botonPausaGO.transform, -BarraSeparacion / 2f);
        botonBarra2 = NuevaBarra(botonPausaGO.transform, BarraSeparacion / 2f);

        // --- Fondo oscuro (bloquea clics al minijuego) ---
        panel = Hijo("PanelPausaMinijuego", cgo.transform, typeof(Image), typeof(CanvasGroup));
        Estirar(panel.GetComponent<RectTransform>());
        Image bgPanel = panel.GetComponent<Image>();
        bgPanel.color = new Color(0f, 0f, 0f, 0.92f);
        bgPanel.raycastTarget = true;
        panelCG = panel.GetComponent<CanvasGroup>();

        GameObject vin = Hijo("Vineta", panel.transform, typeof(Image));
        Estirar(vin.GetComponent<RectTransform>());
        Image vi = vin.GetComponent<Image>();
        vi.sprite = CrearVineta();
        vi.raycastTarget = false;

        // --- Título ---
        TextMeshProUGUI sombra = NuevoTexto("TituloSombra", panel.transform, 104f, new Color(0.04f, 0.05f, 0.12f, 1f));
        Centrar(sombra.rectTransform, new Vector2(6f, 204f), new Vector2(1000f, 150f));
        sombra.text = "PAUSA";

        TextMeshProUGUI titulo = NuevoTexto("Titulo", panel.transform, 104f, Blanco);
        Centrar(titulo.rectTransform, new Vector2(0f, 210f), new Vector2(1000f, 150f));
        titulo.text = "PAUSA";

        GameObject linea = Hijo("Linea", panel.transform, typeof(Image));
        Centrar(linea.GetComponent<RectTransform>(), new Vector2(0f, 140f), new Vector2(240f, 6f));
        Image li = linea.GetComponent<Image>();
        li.color = Oro;
        li.raycastTarget = false;

        // --- Opciones ---
        CrearOpcion(0, 56f, 20f);
        CrearOpcion(1, 52f, -80f);
        CrearOpcion(2, 52f, -180f);

        // --- Ayuda abajo ---
        TextMeshProUGUI hint = NuevoTexto("Hint", panel.transform, 28f, new Color(1f, 1f, 1f, 0.5f));
        hint.fontStyle = FontStyles.Normal;
        Centrar(hint.rectTransform, new Vector2(0f, -430f), new Vector2(1400f, 50f));
        hint.text = "ESC para continuar   ·   ENTER o CLIC para elegir";
    }

    void CrearOpcion(int indice, float size, float y)
    {
        TextMeshProUGUI t = NuevoTexto("Opcion" + indice, panel.transform, size, Apagado);
        Centrar(t.rectTransform, new Vector2(0f, y), new Vector2(850f, 90f));
        t.text = etiquetas[indice];
        botonesRT[indice] = t.rectTransform;
        botonesTxt[indice] = t;
    }

    Image NuevaBarra(Transform padre, float x)
    {
        GameObject sh = Hijo("Sombra", padre, typeof(Image));
        Centrar(sh.GetComponent<RectTransform>(), new Vector2(x + 3f, -3f), new Vector2(BarraAncho, BarraAlto));
        Image si = sh.GetComponent<Image>();
        si.color = new Color(0f, 0f, 0f, 0.55f);
        si.raycastTarget = false;

        GameObject go = Hijo("Barra", padre, typeof(Image));
        Centrar(go.GetComponent<RectTransform>(), new Vector2(x, 0f), new Vector2(BarraAncho, BarraAlto));
        Image img = go.GetComponent<Image>();
        img.color = Blanco;
        img.raycastTarget = false;
        return img;
    }

    static Sprite CrearVineta()
    {
        int n = 128;
        Texture2D tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        Color32[] px = new Color32[n * n];
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float dx = (x / (n - 1f) - 0.5f) * 2f;
                float dy = (y / (n - 1f) - 0.5f) * 2f;
                float r = Mathf.Sqrt(dx * dx + dy * dy);
                float a = Mathf.Pow(Mathf.Clamp01((r - 0.55f) / 0.9f), 1.5f) * 0.67f;
                px[y * n + x] = new Color32(0, 0, 0, (byte)(a * 255f));
            }
        tex.SetPixels32(px);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f));
    }

    TextMeshProUGUI NuevoTexto(string nombre, Transform padre, float size, Color color)
    {
        GameObject go = Hijo(nombre, padre, typeof(TextMeshProUGUI));
        TextMeshProUGUI t = go.GetComponent<TextMeshProUGUI>();
        t.fontSize = size;
        t.fontStyle = FontStyles.Bold;
        t.alignment = TextAlignmentOptions.Center;
        t.color = color;
        t.raycastTarget = false;
        if (fuente != null) t.font = fuente;
        return t;
    }

    static GameObject Hijo(string nombre, Transform padre, params System.Type[] comps)
    {
        GameObject go = new GameObject(nombre, typeof(RectTransform));
        foreach (System.Type c in comps) go.AddComponent(c);
        go.transform.SetParent(padre, false);
        return go;
    }

    static void Estirar(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }

    static void Centrar(RectTransform rt, Vector2 pos, Vector2 tam)
    {
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = tam;
    }
}
