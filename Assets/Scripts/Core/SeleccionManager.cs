using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class SeleccionManager : MonoBehaviour
{
    [Header("Credencial central")]
    public Image imagenCredencial;
    public Button botonCredencial;

    [Header("Botones de nombres")]
    public Button botonCassandra;
    public Button botonLeo;

    [Header("Imagenes de credenciales")]
    public Sprite imagenCassandra;
    public Sprite imagenLeo;

    [Header("Escena del videojuego")]
    public string nombreEscenaJuego;

    private string personajeSeleccionado;
    Vector3 escalaBaseCassandra = Vector3.one;
    Vector3 escalaBaseLeo = Vector3.one;

    void Start()
    {
        // Conectar el boton de Cassandra
        if (botonCassandra != null)
        {
            escalaBaseCassandra = botonCassandra.transform.localScale;
            botonCassandra.onClick.RemoveAllListeners();
            botonCassandra.onClick.AddListener(SeleccionarCassandra);
        }

        // Conectar el boton de Leo
        if (botonLeo != null)
        {
            escalaBaseLeo = botonLeo.transform.localScale;
            botonLeo.onClick.RemoveAllListeners();
            botonLeo.onClick.AddListener(SeleccionarLeo);
        }

        // Conectar la credencial central
        if (botonCredencial != null)
        {
            botonCredencial.onClick.RemoveAllListeners();
            botonCredencial.onClick.AddListener(IniciarJuego);
        }

        // Mostrar Cassandra al iniciar
        SeleccionarCassandra();
    }

    void Update()
    {
        Keyboard k = Keyboard.current;
        if (k != null)
        {
            if (k.leftArrowKey.wasPressedThisFrame || k.aKey.wasPressedThisFrame)
            {
                if (personajeSeleccionado != "Cassandra")
                {
                    if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
                    SonidoBotonesGlobal.ReproducirClick();
                    SeleccionarCassandra();
                }
            }
            else if (k.rightArrowKey.wasPressedThisFrame || k.dKey.wasPressedThisFrame)
            {
                if (personajeSeleccionado != "Leo")
                {
                    if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
                    SonidoBotonesGlobal.ReproducirClick();
                    SeleccionarLeo();
                }
            }
            else if (k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame || k.spaceKey.wasPressedThisFrame)
            {
                if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
                SonidoBotonesGlobal.ReproducirClick();
                IniciarJuego();
                return;
            }
        }

        if (botonCassandra != null)
        {
            float mult = (personajeSeleccionado == "Cassandra") ? 1.08f : 1f;
            botonCassandra.transform.localScale = Vector3.Lerp(
                botonCassandra.transform.localScale, escalaBaseCassandra * mult, Time.unscaledDeltaTime * 14f);
        }
        if (botonLeo != null)
        {
            float mult = (personajeSeleccionado == "Leo") ? 1.08f : 1f;
            botonLeo.transform.localScale = Vector3.Lerp(
                botonLeo.transform.localScale, escalaBaseLeo * mult, Time.unscaledDeltaTime * 14f);
        }
    }

    public void SeleccionarCassandra()
    {
        personajeSeleccionado = "Cassandra";

        if (imagenCredencial != null && imagenCassandra != null)
            imagenCredencial.sprite = imagenCassandra;

        Debug.Log("Seleccionaste a Cassandra");
    }

    public void SeleccionarLeo()
    {
        personajeSeleccionado = "Leo";

        if (imagenCredencial != null && imagenLeo != null)
            imagenCredencial.sprite = imagenLeo;

        Debug.Log("Seleccionaste a Leo");
    }

    public void IniciarJuego()
    {
        if (string.IsNullOrEmpty(personajeSeleccionado))
        {
            Debug.LogWarning("Selecciona un personaje primero");
            return;
        }

        // Guardar personaje seleccionado (PlayerPrefs + referencia estática del proyecto)
        SeleccionPersonaje.EstablecerPersonaje(personajeSeleccionado);

        // Reiniciar progreso de medallas y estados para nueva sesión
        ContadorMedallas.total = 0;
        GitCatchManager.MedallaGanada = false;
        MemoryMatchManager.MedallaGanada = false;
        FastTyperManager.MedallaGanada = false;
        Puntaje.MedallaGanada = false;
        Medallas.Reiniciar();
        EstadoJuego.Reiniciar();

        Debug.Log("Iniciando juego con: " +
                  personajeSeleccionado);

        // Cargar escena del videojuego
        SceneManager.LoadScene(string.IsNullOrEmpty(nombreEscenaJuego) ? "Salones" : nombreEscenaJuego);
    }
}
