using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class PuertaInteraccion : MonoBehaviour
{
    [Header("Configuración de Escena")]
    public string nombreEscenaDestino = "Biblioteca";
    [TextArea(2, 3)]
    public string mensajePregunta = "¿Deseas ir a la Biblioteca?";

    [Header("Referencias del Jugador y Rango")]
    public Transform jugador;
    public float radioInteraccion = 3f;
    public GameObject avisoTeclaE;

    [Header("Efecto de Iluminación / Pulso")]
    public SpriteRenderer spriteIluminado;
    public bool pulsarColor = true;
    public Color colorNormal = Color.white;
    public Color colorBrillo = new Color(0.12f, 0.78f, 0.15f, 1f); // Verde brillante del letrero
    public float velocidadPulso = 3f;

    [Header("Efecto Flotante Opcional (ej. Flecha sobre la puerta)")]
    public Transform objetoFlotante;
    public float amplitudFlote = 0.15f;
    public float velocidadFlote = 4f;

    [Header("Panel de Confirmación (UI)")]
    public GameObject panelConfirmacion;
    public TMP_Text textoPregunta;
    public Button botonSi;
    public Button botonNo;

    [Header("Requisito de Medallas (Opcional, ej. subir a Planta Alta)")]
    public int medallasRequeridas = 0;
    [TextArea(2, 3)]
    public string mensajeFaltanMedallas = "Consigue las 4 medallas para subir";

    Vector3 posInicialFlotante;
    bool panelAbierto = false;
    bool bloqueadoPorMedallas = false;
    string textoOriginalBotonNo;
    TMP_Text labelBotonNo;

    void Reset()
    {
        // Se ejecuta automáticamente al añadir el componente o darle a "Reset" en el Inspector
        nombreEscenaDestino = "Biblioteca";
        mensajePregunta = "¿Deseas ir a la Biblioteca?";
        radioInteraccion = 3f;
        pulsarColor = true;
        colorNormal = Color.white;
        colorBrillo = new Color(0.12f, 0.78f, 0.15f, 1f);
        velocidadPulso = 3f;
        amplitudFlote = 0.15f;
        velocidadFlote = 4f;

        // Auto-encontrar jugador si existe
        if (jugador == null)
        {
            GameObject p = GameObject.Find("cassandra") ?? GameObject.FindWithTag("Player");
            if (p != null) jugador = p.transform;
        }

        // Auto-asignar sprite del mismo objeto si tiene uno
        if (spriteIluminado == null)
            spriteIluminado = GetComponent<SpriteRenderer>();

        // Auto-asignar avisoTeclaE si existe en escena
        if (avisoTeclaE == null)
            avisoTeclaE = GameObject.Find("AvisoInteraccion");

        // Auto-asignar panel de confirmación si existe
        if (panelConfirmacion == null)
        {
            panelConfirmacion = GameObject.Find("PanelConfirmacionPuerta");
            if (panelConfirmacion != null)
            {
                textoPregunta = panelConfirmacion.GetComponentInChildren<TMP_Text>();
                Button[] botones = panelConfirmacion.GetComponentsInChildren<Button>(true);
                foreach (var b in botones)
                {
                    if (b.gameObject.name.ToLower().Contains("si")) botonSi = b;
                    else if (b.gameObject.name.ToLower().Contains("no")) botonNo = b;
                }
            }
        }
    }

    void Start()
    {
        // Por seguridad, si no se arrastró el jugador o aviso en el Inspector, los busca al inicio
        if (jugador == null)
        {
            GameObject p = GameObject.Find("cassandra") ?? GameObject.FindWithTag("Player");
            if (p != null) jugador = p.transform;
        }

        if (avisoTeclaE == null)
            avisoTeclaE = GameObject.Find("AvisoInteraccion");

        if (avisoTeclaE != null) avisoTeclaE.SetActive(false);
        if (panelConfirmacion != null) panelConfirmacion.SetActive(false);

        if (objetoFlotante != null)
            posInicialFlotante = objetoFlotante.localPosition;

        if (botonNo != null)
        {
            labelBotonNo = botonNo.GetComponentInChildren<TMP_Text>(true);
            if (labelBotonNo != null)
                textoOriginalBotonNo = labelBotonNo.text;
        }

        if (panelConfirmacion != null && SceneManager.GetActiveScene().name == "Salones")
            AplicarEstiloEleccionPlantaAlta();

        if (botonSi != null)
            botonSi.onClick.AddListener(ConfirmarCambio);
        if (botonNo != null)
            botonNo.onClick.AddListener(CerrarPanel);
    }

    // Copia la composición de PanelEleccion de Planta Alta, escalada a la
    // referencia 320x180 de Salones, y deja la pregunta en la franja inferior.
    void AplicarEstiloEleccionPlantaAlta()
    {
        RectTransform panelRT = panelConfirmacion.GetComponent<RectTransform>();
        if (panelRT == null) return;

        Canvas canvas = panelConfirmacion.GetComponentInParent<Canvas>();
        CanvasScaler scaler = canvas != null ? canvas.GetComponent<CanvasScaler>() : null;
        Vector2 referencia = scaler != null ? scaler.referenceResolution : new Vector2(320f, 180f);
        float escalaX = referencia.x / 1920f;
        float escalaY = referencia.y / 1080f;

        Transform opcionesExistentes = panelConfirmacion.transform.Find("PanelOpcionesPlantaAlta");
        RectTransform opcionesRT;
        if (opcionesExistentes != null)
        {
            opcionesRT = opcionesExistentes.GetComponent<RectTransform>();
        }
        else
        {
            GameObject opciones = new GameObject("PanelOpcionesPlantaAlta",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            opciones.transform.SetParent(panelConfirmacion.transform, false);
            opciones.transform.SetAsFirstSibling();
            opcionesRT = opciones.GetComponent<RectTransform>();
            Image fondoOpciones = opciones.GetComponent<Image>();
            Image fondoDialogo = panelConfirmacion.GetComponent<Image>();
            fondoOpciones.sprite = fondoDialogo != null ? fondoDialogo.sprite : null;
            if (fondoOpciones.sprite == null)
            {
                Image imagenBoton = botonSi != null ? botonSi.targetGraphic as Image : null;
                if (imagenBoton != null) fondoOpciones.sprite = imagenBoton.sprite;
            }
            fondoOpciones.type = Image.Type.Sliced;
            fondoOpciones.color = new Color(0f, 0f, 0f, 0.5882353f);
            fondoOpciones.raycastTarget = false;
        }

        opcionesRT.anchorMin = opcionesRT.anchorMax = opcionesRT.pivot = new Vector2(1f, 0f);
        opcionesRT.anchoredPosition = new Vector2(-11f * escalaX, 225f * escalaY);
        opcionesRT.sizeDelta = new Vector2(340f * escalaX, 94.624f * escalaY);

        PrepararBotonEleccion(botonSi, opcionesRT, 0f, 0.5f);
        PrepararBotonEleccion(botonNo, opcionesRT, 0.5f, 1f);

        TMP_Text labelSi = botonSi != null ? botonSi.GetComponentInChildren<TMP_Text>(true) : null;
        if (labelSi != null) labelSi.text = "Si";
        if (labelBotonNo != null) labelBotonNo.text = "No";
    }

    static void PrepararBotonEleccion(Button boton, RectTransform opciones, float minX, float maxX)
    {
        if (boton == null || opciones == null) return;

        RectTransform rt = boton.GetComponent<RectTransform>();
        if (rt == null) return;
        rt.SetParent(opciones, false);
        rt.anchorMin = new Vector2(minX, 0f);
        rt.anchorMax = new Vector2(maxX, 1f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        rt.localScale = Vector3.one;

        boton.transition = Selectable.Transition.None;
        Navigation navegacion = new Navigation { mode = Navigation.Mode.None };
        boton.navigation = navegacion;

        Image imagen = boton.targetGraphic as Image;
        if (imagen != null) imagen.color = new Color(0f, 0f, 0f, 0.47058824f);

        TMP_Text texto = boton.GetComponentInChildren<TMP_Text>(true);
        if (texto != null)
        {
            TMP_FontAsset fuente = Resources.Load<TMP_FontAsset>("Fonts & Materials/Electronic Highway Sign SDF");
            if (fuente != null) texto.font = fuente;
            texto.fontSize = 6f; // 36 px como en Planta Alta, adaptado al canvas 320x180 de Salones.
            texto.color = Color.white;
            texto.fontStyle = FontStyles.Normal;
            texto.alignment = TextAlignmentOptions.Center;
        }
    }

    void Update()
    {
        // 1. Efecto de luz / respiración
        if (pulsarColor && spriteIluminado != null)
        {
            float t = (Mathf.Sin(Time.time * velocidadPulso) + 1f) * 0.5f;
            spriteIluminado.color = Color.Lerp(colorNormal, colorBrillo, t);
        }

        // Efecto flotante
        if (objetoFlotante != null)
        {
            float nuevoY = posInicialFlotante.y + Mathf.Sin(Time.time * velocidadFlote) * amplitudFlote;
            objetoFlotante.localPosition = new Vector3(posInicialFlotante.x, nuevoY, posInicialFlotante.z);
        }

        if (panelAbierto)
        {
            var kb = Keyboard.current;
            if (kb != null && (kb.escapeKey.wasPressedThisFrame
                || (bloqueadoPorMedallas && (kb.enterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame))))
                CerrarPanel();
            return;
        }
        if (jugador == null) return;

        // 2. Detección de distancia
        float distancia = Vector2.Distance(jugador.position, transform.position);
        bool cerca = distancia <= radioInteraccion;

        if (cerca)
        {
            GestorAvisoInteraccion.MostrarSobre(transform);
            if (avisoTeclaE != null) avisoTeclaE.SetActive(true);
        }
        else
        {
            GestorAvisoInteraccion.OcultarSiEs(transform);
            if (avisoTeclaE != null && avisoTeclaE != GestorAvisoInteraccion.Instancia?.gameObject)
                avisoTeclaE.SetActive(false);
        }

        // 3. Abrir con tecla E o Ctrl
        var k = Keyboard.current;
        if (k != null && cerca && (k.eKey.wasPressedThisFrame || k.leftCtrlKey.wasPressedThisFrame))
        {
            AbrirPanel();
        }
    }

    void AbrirPanel()
    {
        panelAbierto = true;
        DialogoNPC.Activo = true; // Detiene el movimiento del jugador

        GestorAvisoInteraccion.OcultarSiEs(transform);
        if (avisoTeclaE != null) avisoTeclaE.SetActive(false);

        bloqueadoPorMedallas = medallasRequeridas > 0 && ContadorMedallas.total < medallasRequeridas;

        if (bloqueadoPorMedallas)
        {
            if (textoPregunta != null)
                textoPregunta.text = mensajeFaltanMedallas + " (" + ContadorMedallas.total + "/" + medallasRequeridas + ")";
            if (botonSi != null)
                botonSi.gameObject.SetActive(false);
            if (labelBotonNo != null)
                labelBotonNo.text = "OK";
        }
        else
        {
            if (textoPregunta != null)
                textoPregunta.text = mensajePregunta;
            if (botonSi != null)
                botonSi.gameObject.SetActive(true);
            if (labelBotonNo != null && !string.IsNullOrEmpty(textoOriginalBotonNo))
                labelBotonNo.text = textoOriginalBotonNo;
        }

        if (panelConfirmacion != null)
        {
            FuenteDialogos.Aplicar(textoPregunta);
            panelConfirmacion.SetActive(true);
            NavegadorBotonesPanel.Activar(panelConfirmacion, true);
        }
    }

    public void ConfirmarCambio()
    {
        if (!panelAbierto || bloqueadoPorMedallas) return;
        panelAbierto = false;
        DialogoNPC.Activo = false;
        SceneManager.LoadScene(nombreEscenaDestino);
    }

    public void CerrarPanel()
    {
        if (!panelAbierto) return;
        panelAbierto = false;
        bloqueadoPorMedallas = false;
        DialogoNPC.Activo = false; // Le devuelve el control al jugador

        if (botonSi != null)
            botonSi.gameObject.SetActive(true);
        if (labelBotonNo != null && !string.IsNullOrEmpty(textoOriginalBotonNo))
            labelBotonNo.text = textoOriginalBotonNo;

        if (panelConfirmacion != null)
            panelConfirmacion.SetActive(false);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, radioInteraccion);
    }
}
