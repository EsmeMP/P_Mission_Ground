using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class DialogoNPC : MonoBehaviour
{
    public Transform jugador;
    public GameObject cajaDialogo;
    public TMP_Text textoDialogo;
    public GameObject aviso;
    public float radioInteraccion = 1.5f;

    [Header("Minijuego (opcional)")]
    public bool abreMinijuego = false;
    public string nombreEscenaMinijuego = "MinijuegoGitCatch";

    public string[] lineas =
    {
        "Hola! Soy la maestra Diana Lizeth Ahuatzi Reyes.",
        "Me encargo de dar materias como Gestion de Procesos de Desarrollo de Software, Ética y Legislación en Tecnologías, etc.",
        "Dato curioso:"
    };

    public static bool Activo;
    static bool hayPosicionGuardada;
    static Vector3 posicionGuardada;
    int indice;
    bool miDialogo; // CAMBIO 1: solo este maestro controla su diálogo

    void Start()
    {
        Time.timeScale = 1f;
        FuenteDialogos.Aplicar(textoDialogo);
        cajaDialogo.SetActive(false);
        if (aviso != null) aviso.SetActive(false);
        Activo = false;;

        if (hayPosicionGuardada && jugador != null)
        {
            jugador.position = posicionGuardada;
            Rigidbody2D rb = jugador.GetComponent<Rigidbody2D>();
            if (rb != null) rb.position = posicionGuardada;
            Physics2D.SyncTransforms();
            hayPosicionGuardada = false;
        }
    }

    void Update()
    {
        if (PausaMenu.Pausado) return;

        var k = Keyboard.current;
        if (k == null) return;

        bool interactuar = k.eKey.wasPressedThisFrame || k.leftCtrlKey.wasPressedThisFrame;
        bool avanzar = interactuar || k.spaceKey.wasPressedThisFrame || k.enterKey.wasPressedThisFrame
                    || k.numpadEnterKey.wasPressedThisFrame || k.rightArrowKey.wasPressedThisFrame || k.dKey.wasPressedThisFrame;
        bool retroceder = k.leftArrowKey.wasPressedThisFrame || k.aKey.wasPressedThisFrame;

        if (!Activo)
        {
            float distancia = Vector2.Distance(jugador.position, transform.position);
            bool cerca = distancia <= radioInteraccion;

            if (cerca)
            {
                GestorAvisoInteraccion.MostrarSobre(transform);
                if (aviso != null) aviso.SetActive(true);
            }
            else
            {
                GestorAvisoInteraccion.OcultarSiEs(transform);
                if (aviso != null && aviso != GestorAvisoInteraccion.Instancia?.gameObject) aviso.SetActive(false);
            }

            if (cerca && interactuar)
                Abrir();
        }
        else if (miDialogo) // CAMBIO 2: solo navega el que abrió
        {
            if (retroceder && indice > 0)
                Anterior();
            else if (avanzar)
                Siguiente();
        }
    }

    void Abrir()
    {
        Activo = true;
        miDialogo = true; // CAMBIO 3
        indice = 0;
        SonidoBotonesGlobal.ReproducirClick();
        GestorAvisoInteraccion.OcultarSiEs(transform);
        if (aviso != null) aviso.SetActive(false);
        cajaDialogo.SetActive(true);
        textoDialogo.text = lineas[indice];
    }

    void Anterior()
    {
        if (indice <= 0) return;
        indice--;
        SonidoBotonesGlobal.ReproducirClick();
        textoDialogo.text = lineas[indice];
    }

    void Siguiente()
    {
        SonidoBotonesGlobal.ReproducirClick();
        indice++;
        if (indice >= lineas.Length)
            Cerrar();
        else
            textoDialogo.text = lineas[indice];
    }

    void Cerrar()
    {
        Activo = false;
        miDialogo = false; // CAMBIO 4
        cajaDialogo.SetActive(false);

        if (abreMinijuego)
        {
            posicionGuardada = jugador.position;
            hayPosicionGuardada = true;
            SceneManager.LoadScene(nombreEscenaMinijuego);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, radioInteraccion);
    }
}