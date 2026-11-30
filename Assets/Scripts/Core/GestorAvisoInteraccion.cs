using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GestorAvisoInteraccion : MonoBehaviour
{
    public static GestorAvisoInteraccion Instancia;

    [Header("Letrero estilo Planta Alta")]
    public string mensajeAviso = "Presiona la tecla E para interactuar";

    [Header("Campos heredados (ya no se usan con el letrero fijo)")]
    public float velocidadRebote = 6f;
    public float alturaRebote = 0.15f;
    public Vector3 offsetSobreObjeto = new Vector3(0, 1.2f, 0);

    Transform objetoActual;
    GameObject canvasBannerGO;
    GameObject panelBannerGO;

    void Awake()
    {
        Instancia = this;

        // Ocultar los gráficos viejos de la tecla E flotante en este objeto
        foreach (Graphic g in GetComponentsInChildren<Graphic>(true))
            g.enabled = false;
        foreach (SpriteRenderer sr in GetComponentsInChildren<SpriteRenderer>(true))
            sr.enabled = false;

        ConstruirLetreroPlantaAlta();
        Ocultar();
    }

    void ConstruirLetreroPlantaAlta()
    {
        canvasBannerGO = new GameObject("CanvasAvisoPlantaAlta", typeof(Canvas), typeof(CanvasScaler));
        Canvas canvas = canvasBannerGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 15;

        CanvasScaler cs = canvasBannerGO.GetComponent<CanvasScaler>();
        cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        cs.referenceResolution = new Vector2(1920f, 1080f);
        cs.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        cs.matchWidthOrHeight = 0f;

        // Mismo diseño y posición que PanelPrompt en PlantaAlta.unity
        panelBannerGO = new GameObject("PanelPrompt", typeof(RectTransform), typeof(Image));
        panelBannerGO.transform.SetParent(canvasBannerGO.transform, false);

        RectTransform prt = panelBannerGO.GetComponent<RectTransform>();
        prt.anchorMin = new Vector2(0f, 0.5f);
        prt.anchorMax = new Vector2(1f, 0.5f);
        prt.pivot = new Vector2(0.5f, 0.5f);
        prt.anchoredPosition = new Vector2(0f, 260f);
        prt.sizeDelta = new Vector2(0f, 80f);

        Image bg = panelBannerGO.GetComponent<Image>();
        bg.color = new Color(0.21960786f, 0.21960786f, 0.21960786f, 0.27450982f);
        bg.raycastTarget = false;

        GameObject txtGO = new GameObject("TextoPrompt", typeof(RectTransform), typeof(TextMeshProUGUI));
        txtGO.transform.SetParent(panelBannerGO.transform, false);

        RectTransform trt = txtGO.GetComponent<RectTransform>();
        trt.anchorMin = new Vector2(0.5f, 0.5f);
        trt.anchorMax = new Vector2(0.5f, 0.5f);
        trt.pivot = new Vector2(0.5f, 0.5f);
        trt.anchoredPosition = Vector2.zero;
        trt.sizeDelta = new Vector2(1200f, 60f);

        TextMeshProUGUI tmp = txtGO.GetComponent<TextMeshProUGUI>();
        tmp.text = mensajeAviso;
        tmp.fontSize = 50f;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = Color.white;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.raycastTarget = false;

        panelBannerGO.SetActive(false);
    }

    void LateUpdate()
    {
        if (objetoActual == null || DialogoNPC.Activo || PausaMenu.Pausado || PanelInstrucciones.Abierto)
        {
            if (panelBannerGO != null && panelBannerGO.activeSelf)
                panelBannerGO.SetActive(false);
            return;
        }

        if (panelBannerGO != null && !panelBannerGO.activeSelf)
            panelBannerGO.SetActive(true);
    }

    void OnDisable()
    {
        if (panelBannerGO != null)
            panelBannerGO.SetActive(false);
    }

    void OnDestroy()
    {
        if (Instancia == this) Instancia = null;
        if (canvasBannerGO != null) Destroy(canvasBannerGO);
    }

    /// <summary>
    /// Pide mostrar el aviso sobre un objeto interactuable (NPC o Puerta)
    /// </summary>
    public static void MostrarSobre(Transform objetivo)
    {
        if (Instancia == null) return;
        if (DialogoNPC.Activo || PausaMenu.Pausado || PanelInstrucciones.Abierto)
        {
            Instancia.Ocultar();
            return;
        }

        Instancia.objetoActual = objetivo;
        Instancia.gameObject.SetActive(true);
        if (Instancia.panelBannerGO != null)
            Instancia.panelBannerGO.SetActive(true);
    }

    /// <summary>
    /// Pide ocultar si el objeto que se aleja es el que lo estaba usando
    /// </summary>
    public static void OcultarSiEs(Transform objetivo)
    {
        if (Instancia == null) return;
        if (Instancia.objetoActual == objetivo)
        {
            Instancia.Ocultar();
        }
    }

    public void Ocultar()
    {
        objetoActual = null;
        if (panelBannerGO != null) panelBannerGO.SetActive(false);
        if (gameObject != null) gameObject.SetActive(false);
    }
}
