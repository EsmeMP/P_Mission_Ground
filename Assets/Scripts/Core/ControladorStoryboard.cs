using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class ControladorStoryboard : MonoBehaviour
{
    [Header("Historia")]
    public Image imagenHistoria;      // arrastra imageStoryBoard
    public Sprite[] paginas;          // las imágenes del storyboard, en orden

    [Header("Audio")]
    public AudioClip[] audiosPaginas; // Los audios correspondientes a cada página (opcional)
    private AudioSource audioSource;

    [Header("Botón Saltar (opcional en esta escena)")]
    public Button botonSkip;          // arrastra btn_Skip solo si está aquí

    [Header("Botones (se crean solos)")]
    public TMP_FontAsset fuente;                          // opcional: tu fuente pixel
    public string textoContinuar = "CONTINUAR  >";
    public string textoUltimaPagina = "COMENZAR  >";      // en la última página
    public string textoSaltar = "SALTAR  >>";
    public bool estilizarBotonSaltar = true;              // le da el mismo estilo a btn_Skip
    public bool bordeSutil = true;                        // línea gris muy tenue alrededor de las cajas

    [Header("Siguiente escena")]
    public string escenaSiguiente = "Salones";

    int indice = 0;
    bool terminado = false;
    float tCambio = 1f;

    Button botonContinuar, botonAnterior;
    TMP_Text textoBoton;
    Image[] puntos;

    static readonly Color Negro = new Color(0.02f, 0.02f, 0.02f, 1f);      // negro sólido
    static readonly Color ColorBorde = new Color(0.24f, 0.24f, 0.24f, 1f);  // borde gris oscuro
    static readonly Color PuntoActual = Color.white;
    static readonly Color PuntoVisto = new Color(0.55f, 0.55f, 0.55f);
    static readonly Color PuntoPendiente = new Color(0.25f, 0.25f, 0.25f);

    void Start()
    {
        // Configuramos o buscamos el AudioSource
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        // Aseguramos que el objeto esté en la raíz para usar DontDestroyOnLoad sin advertencias
        if (transform.parent == null)
            DontDestroyOnLoad(gameObject);

        // Clic en la imagen = siguiente página
        if (imagenHistoria != null)
        {
            Button botonImagen = imagenHistoria.GetComponent<Button>();
            if (botonImagen == null)
                botonImagen = imagenHistoria.gameObject.AddComponent<Button>();
            botonImagen.transition = Selectable.Transition.None;   // que la imagen no se oscurezca al hacer clic
            QuitarNavegacion(botonImagen);
            botonImagen.onClick.AddListener(() => { Deseleccionar(); Siguiente(); });
        }

        // Skip = solo se conecta si el botón realmente fue asignado en el Inspector
        if (botonSkip != null)
            botonSkip.onClick.AddListener(Saltar);

        CrearInterfaz();

        if (paginas.Length > 0)
            MostrarPagina();
    }

    void Update()
    {
        if (terminado) return;

        // La página nueva aparece con un desvanecido rápido
        if (imagenHistoria != null && tCambio < 1f)
        {
            tCambio += Time.unscaledDeltaTime / 0.25f;
            Color c = imagenHistoria.color;
            c.a = Mathf.Clamp01(tCambio);
            imagenHistoria.color = c;
        }

        Keyboard k = Keyboard.current;
        if (k == null) return;

        if (k.leftArrowKey.wasPressedThisFrame || k.aKey.wasPressedThisFrame)
        {
            if (indice > 0)
            {
                Deseleccionar();
                SonidoBotonesGlobal.ReproducirClick();
                Anterior();
            }
        }
        else if (k.rightArrowKey.wasPressedThisFrame || k.dKey.wasPressedThisFrame || k.spaceKey.wasPressedThisFrame
              || k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame)
        {
            Deseleccionar();
            SonidoBotonesGlobal.ReproducirClick();
            Siguiente();
        }
        else if (k.escapeKey.wasPressedThisFrame)
        {
            Deseleccionar();
            SonidoBotonesGlobal.ReproducirClick();
            Saltar();
        }
    }

    // ====================== Páginas ======================

    public void Anterior()
    {
        if (terminado || indice <= 0) return;
        indice--;
        MostrarPagina();
    }

    public void Siguiente()
    {
        if (terminado) return;

        indice++;
        if (indice >= paginas.Length)
        {
            Saltar();
            return;
        }
        MostrarPagina();
    }

    void MostrarPagina()
    {
        if (imagenHistoria != null && indice < paginas.Length)
        {
            imagenHistoria.sprite = paginas[indice];
            tCambio = 0f;
        }

        ReproducirAudioActual();

        bool ultima = indice >= paginas.Length - 1;
        if (textoBoton != null) textoBoton.text = ultima ? textoUltimaPagina : textoContinuar;
        if (botonAnterior != null) botonAnterior.interactable = indice > 0;   // en la primera página se ve apagado

        if (puntos != null)
            for (int i = 0; i < puntos.Length; i++)
                puntos[i].color = i == indice ? PuntoActual : (i < indice ? PuntoVisto : PuntoPendiente);
    }

    void ReproducirAudioActual()
    {
        if (audioSource == null) return;
        audioSource.Stop();   // así no se enciman los audios si pasas rápido las páginas

        if (audiosPaginas != null && indice < audiosPaginas.Length && audiosPaginas[indice] != null)
        {
            audioSource.clip = audiosPaginas[indice];
            audioSource.Play();
        }
    }

    public void Saltar()
    {
        if (terminado) return;
        terminado = true;

        SceneManager.LoadScene(escenaSiguiente);

        // Destruimos el objeto del storyboard después de cambiar de escena para limpiar memoria
        Destroy(gameObject, 1.5f);
    }

    // ====================== Interfaz ======================

    const float Alto = 64f;
    const float Margen = 40f;

    void CrearInterfaz()
    {
        Canvas canvas = imagenHistoria != null ? imagenHistoria.canvas.rootCanvas : FindFirstObjectByType<Canvas>();
        if (canvas == null) return;

        int n = Mathf.Max(paginas.Length, 1);

        // Caja negra abajo a la derecha:  cuadritos   <   CONTINUAR >
        float anchoPuntos = n * 22f;
        float ancho = 28f + anchoPuntos + 20f + 50f + 16f + 230f + 20f;

        RectTransform caja = CrearCaja("NavegacionStoryboard", canvas.transform, new Vector2(1f, 0f),
                                       new Vector2(-Margen, 36f), new Vector2(ancho, Alto));

        // Cuadritos de página
        puntos = new Image[n];
        float x = 28f;
        for (int i = 0; i < n; i++)
        {
            Image p = NuevoImage("Pagina" + (i + 1), caja);
            RectTransform rt = p.rectTransform;
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 0.5f);
            rt.pivot = new Vector2(0f, 0.5f);
            rt.anchoredPosition = new Vector2(x + i * 22f, 0f);
            rt.sizeDelta = new Vector2(12f, 12f);
            puntos[i] = p;
        }
        x += anchoPuntos + 20f;

        botonAnterior = CrearBotonTexto("BotonAnterior", caja, "<", 30f, x, 50f, out _);
        botonAnterior.onClick.AddListener(() => { Deseleccionar(); Anterior(); });
        x += 50f + 16f;

        botonContinuar = CrearBotonTexto("BotonContinuar", caja, textoContinuar, 28f, x, 230f, out textoBoton);
        botonContinuar.onClick.AddListener(() => { Deseleccionar(); Siguiente(); });

        // Saltar: misma caja negra, abajo a la izquierda
        if (botonSkip != null && estilizarBotonSaltar)
            EstilizarSaltar();
    }

    RectTransform CrearCaja(string nombre, Transform padre, Vector2 esquina, Vector2 pos, Vector2 tamano)
    {
        Image img = NuevoImage(nombre, padre);
        img.color = Negro;
        img.raycastTarget = true;   // que el clic en la caja no pase a la imagen

        RectTransform rt = img.rectTransform;
        rt.anchorMin = rt.anchorMax = rt.pivot = esquina;
        rt.anchoredPosition = pos;
        rt.sizeDelta = tamano;

        if (bordeSutil) AgregarBorde(rt);
        return rt;
    }

    // Botón de solo texto: gris normalmente y blanco al pasar el mouse
    Button CrearBotonTexto(string nombre, RectTransform caja, string texto, float tamano, float x, float ancho, out TMP_Text etiqueta)
    {
        Image zona = NuevoImage(nombre, caja);
        zona.color = new Color(0f, 0f, 0f, 0f);   // invisible, solo para recibir el clic
        zona.raycastTarget = true;
        RectTransform rt = zona.rectTransform;
        rt.anchorMin = new Vector2(0f, 0f);
        rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0f, 0.5f);
        rt.anchoredPosition = new Vector2(x, 0f);
        rt.sizeDelta = new Vector2(ancho, 0f);

        etiqueta = CrearTexto("Texto", rt, texto, tamano);
        Button b = zona.gameObject.AddComponent<Button>();
        PrepararBotonTexto(b, etiqueta);
        return b;
    }

    void PrepararBotonTexto(Button b, TMP_Text etiqueta)
    {
        b.targetGraphic = etiqueta;
        ColorBlock cb = b.colors;
        cb.normalColor = new Color(0.78f, 0.78f, 0.78f);
        cb.highlightedColor = Color.white;
        cb.selectedColor = new Color(0.78f, 0.78f, 0.78f);
        cb.pressedColor = new Color(0.55f, 0.55f, 0.55f);
        cb.disabledColor = new Color(0.35f, 0.35f, 0.35f);
        cb.fadeDuration = 0.08f;
        b.colors = cb;
        QuitarNavegacion(b);
    }

    void EstilizarSaltar()
    {
        RectTransform rtS = (RectTransform)botonSkip.transform;
        rtS.anchorMin = rtS.anchorMax = rtS.pivot = new Vector2(0f, 0f);
        rtS.anchoredPosition = new Vector2(Margen, 36f);
        rtS.sizeDelta = new Vector2(210f, Alto);
        rtS.localScale = Vector3.one;
        rtS.localRotation = Quaternion.identity;

        // Quita sombras/contornos viejos que traiga el botón (le cambiaban el color)
        foreach (BaseMeshEffect efecto in botonSkip.GetComponents<BaseMeshEffect>())
            Destroy(efecto);

        Image img = botonSkip.GetComponent<Image>();
        if (img == null) img = botonSkip.gameObject.AddComponent<Image>();
        img.sprite = null;
        img.material = null;
        img.type = Image.Type.Simple;
        img.color = Negro;
        img.canvasRenderer.SetColor(Color.white);   // borra el tinte que le haya dejado el botón
        img.raycastTarget = true;
        if (bordeSutil) AgregarBorde(rtS);

        TMP_Text ts = botonSkip.GetComponentInChildren<TMP_Text>();
        if (ts != null)
        {
            if (fuente != null) ts.font = fuente;
            ts.text = textoSaltar;
            ts.fontSize = 24f;
            ts.fontStyle = FontStyles.Bold;
            ts.color = Color.white;
            ts.alignment = TextAlignmentOptions.Center;
            ts.textWrappingMode = TextWrappingModes.NoWrap;
            RectTransform rt = ts.rectTransform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.sizeDelta = Vector2.zero; rt.anchoredPosition = Vector2.zero;
            PrepararBotonTexto(botonSkip, ts);
        }
        else
        {
            QuitarNavegacion(botonSkip);
        }
    }

    // Borde: una caja gris 2 px más grande, dibujada detrás de la caja negra
    static void AgregarBorde(RectTransform caja)
    {
        Image borde = NuevoImage("Borde", caja);
        borde.color = ColorBorde;
        borde.transform.SetAsFirstSibling();
        RectTransform rt = borde.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(-2f, -2f);
        rt.offsetMax = new Vector2(2f, 2f);

        // Para que quede detrás, la caja negra se dibuja con un "relleno" hijo encima del borde
        Image relleno = NuevoImage("Relleno", caja);
        relleno.color = Negro;
        relleno.transform.SetSiblingIndex(1);
        RectTransform rr = relleno.rectTransform;
        rr.anchorMin = Vector2.zero;
        rr.anchorMax = Vector2.one;
        rr.offsetMin = Vector2.zero;
        rr.offsetMax = Vector2.zero;
    }

    TMP_Text CrearTexto(string nombre, Transform padre, string texto, float tamano)
    {
        GameObject go = new GameObject(nombre, typeof(RectTransform));
        go.transform.SetParent(padre, false);
        TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
        if (fuente != null) t.font = fuente;
        t.text = texto;
        t.fontSize = tamano;
        t.color = Color.white;
        t.alignment = TextAlignmentOptions.Center;
        t.fontStyle = FontStyles.Bold;
        t.raycastTarget = false;
        t.textWrappingMode = TextWrappingModes.NoWrap;
        RectTransform rt = t.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.sizeDelta = Vector2.zero;
        rt.anchoredPosition = Vector2.zero;
        return t;
    }

    static Image NuevoImage(string nombre, Transform padre)
    {
        GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(padre, false);
        Image img = go.GetComponent<Image>();
        img.raycastTarget = false;
        return img;
    }

    // Que los botones no se queden "seleccionados" (si no, ESPACIO pasaría dos páginas)
    static void QuitarNavegacion(Button b)
    {
        Navigation nav = b.navigation;
        nav.mode = Navigation.Mode.None;
        b.navigation = nav;
    }

    static void Deseleccionar()
    {
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
    }
}