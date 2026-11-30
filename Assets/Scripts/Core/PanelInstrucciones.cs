using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using TMPro;

/// <summary>
/// Panel de instrucciones por paginas (titulo + imagen + texto + flechas + continuar).
/// Poner este script en un objeto que SIEMPRE este activo (por ejemplo el Canvas
/// o un objeto vacio "GestorInstrucciones"), NO en el panel que se desactiva.
/// </summary>
public class PanelInstrucciones : MonoBehaviour
{
    [Serializable]
    public class Pagina
    {
        public string titulo;
        [TextArea(2, 6)] public string texto;
        public Sprite imagen;              
         // opcional: si esta vacio se oculta la imagen
    }

    [Header("Contenido (una entrada = una pagina)")]
    public Pagina[] paginas;

    [Header("Referencias de UI")]
    public GameObject panel;                // el objeto PanelInstrucciones
    public TMP_Text textoTitulo;
    public TMP_Text textoCuerpo;
    public Image imagenPagina;
    public Button botonAnterior;
    public Button botonSiguiente;
    public Button botonContinuar;           // cierra el panel

    [Header("Opciones")]
    public bool mostrarAlIniciar = true;    // aparece al empezar la partida (solo la primera vez)
    public bool pausarJuego = true;         // Time.timeScale = 0 mientras esta abierto
    public bool soloContinuarEnUltimaPagina = false;

    [Header("Ocultar mientras el panel esta abierto (opcional)")]
    public GameObject[] ocultarMientrasAbierto;   
    // AvisoInteraccion, Minimapa, TextoMedallas

    public static bool yaSeMostro;
    public static bool Abierto { get; private set; }
    // se conserva al cambiar de escena

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reiniciar()
    {
        yaSeMostro = false;
        Abierto = false;
    }

    int indice;
    bool abierto;
    float escalaPrevia = 1f;
    bool[] estadoPrevio;

    void Awake()
    {
        Time.timeScale = 1f;              
          // la escena siempre empieza sin pausa

        if (botonAnterior)   botonAnterior.onClick.AddListener(Anterior);
        if (botonSiguiente)  botonSiguiente.onClick.AddListener(Siguiente);
        if (botonContinuar)  botonContinuar.onClick.AddListener(Cerrar);

        if (panel) panel.SetActive(false);
    }

    void Start()
    {
        if (!mostrarAlIniciar) return;
        if (yaSeMostro) return;             
        //  despues de la primera vez ya no sale
        yaSeMostro = true;
        Abrir();
    }

    void Update()
    {
        if (!abierto) return;

        Keyboard k = Keyboard.current;
        if (k == null) return;

        if (k.leftArrowKey.wasPressedThisFrame || k.aKey.wasPressedThisFrame)
        {
            if (indice > 0)
            {
                SonidoBotonesGlobal.ReproducirClick();
                Anterior();
            }
        }
        else if (k.rightArrowKey.wasPressedThisFrame || k.dKey.wasPressedThisFrame)
        {
            if (indice < paginas.Length - 1)
            {
                SonidoBotonesGlobal.ReproducirClick();
                Siguiente();
            }
        }
        else if (k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame)
        {
            SonidoBotonesGlobal.ReproducirClick();
            Cerrar();
        }
    }

    /// <summary>Se puede llamar desde otros scripts o desde un boton de ayuda.</summary>
    public void Abrir()
    {
        if (paginas == null || paginas.Length == 0 || panel == null) return;

        indice = 0;
        abierto = true;
        Abierto = true;

        if (pausarJuego)
        {
            escalaPrevia = 1f;              
            //  nunca guardar una pausa como "normal"
            Time.timeScale = 0f;
        }

        // Ocultar otros elementos de la UI y recordar como estaban
        estadoPrevio = new bool[ocultarMientrasAbierto.Length];
        for (int i = 0; i < ocultarMientrasAbierto.Length; i++)
        {
            if (!ocultarMientrasAbierto[i]) continue;
            estadoPrevio[i] = ocultarMientrasAbierto[i].activeSelf;
            ocultarMientrasAbierto[i].SetActive(false);
        }

        FuenteDialogos.AplicarEnPanel(panel);
        FuenteDialogos.Aplicar(textoTitulo);
        FuenteDialogos.Aplicar(textoCuerpo);
        panel.SetActive(true);
        Refrescar();
    }

    public void Cerrar()
    {
        if (!abierto) return;
        abierto = false;
        Abierto = false;

        panel.SetActive(false);

        for (int i = 0; i < ocultarMientrasAbierto.Length; i++)
            if (ocultarMientrasAbierto[i]) ocultarMientrasAbierto[i].SetActive(estadoPrevio[i]);

        if (pausarJuego) Time.timeScale = escalaPrevia;
    }

    public void Siguiente()
    {
        if (indice < paginas.Length - 1) { indice++; Refrescar(); }
    }

    public void Anterior()
    {
        if (indice > 0) { indice--; Refrescar(); }
    }

    void Refrescar()
    {
        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);

        Pagina p = paginas[indice];

        if (textoTitulo) textoTitulo.text = p.titulo;
        if (textoCuerpo) textoCuerpo.text = p.texto;

        if (imagenPagina)
        {
            imagenPagina.sprite = p.imagen;
            imagenPagina.gameObject.SetActive(p.imagen != null);
        }

        bool ultima = indice == paginas.Length - 1;

        if (botonContinuar != null)
        {
            TMP_Text etiquetaContinuar = botonContinuar.GetComponentInChildren<TMP_Text>(true);
            if (etiquetaContinuar != null)
            {
                etiquetaContinuar.text = ultima ? "CONTINUAR" : "SALTAR INSTRUCCIONES";
                etiquetaContinuar.fontSizeMax = ultima ? 8f : 6f;
            }
        }

        if (botonAnterior)  botonAnterior.gameObject.SetActive(indice > 0);
        if (botonSiguiente) botonSiguiente.gameObject.SetActive(!ultima);
        if (botonContinuar) botonContinuar.gameObject.SetActive(!soloContinuarEnUltimaPagina || ultima);
    }

    // Seguridad: si cambia de escena con el panel abierto, no deja el juego pausado.
    void OnDestroy()
    {
        if (abierto)
        {
            Abierto = false;
            if (pausarJuego) Time.timeScale = 1f;
        }
    }
}
