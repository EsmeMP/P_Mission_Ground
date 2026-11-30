using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ControladorStoryboard : MonoBehaviour
{
    [Header("Historia")]
    public Image imagenHistoria;      // arrastra imageStoryBoard
    public Sprite[] paginas;          // las imágenes del storyboard, en orden

    [Header("Audio")]
    public AudioClip[] audiosPaginas; // Los audios correspondientes a cada página (opcional)
    private AudioSource audioSource;

    [Header("Botón (Opcional en esta escena)")]
    public Button botonSkip;          // arrastra btn_Skip solo si está aquí

    [Header("Siguiente escena")]
    public string escenaSiguiente = "Salones";

    int indice = 0;
    bool terminado = false;

    void Start()
    {
        // Configuramos o buscamos el AudioSource
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        // Aseguramos que el objeto esté en la raíz para usar DontDestroyOnLoad sin advertencias
        if (transform.parent == null)
        {
            DontDestroyOnLoad(gameObject);
        }

        if (paginas.Length > 0 && imagenHistoria != null)
        {
            imagenHistoria.sprite = paginas[0];
            ReproducirAudioActual();
        }

        // Clic en la imagen = siguiente página
        if (imagenHistoria != null)
        {
            Button botonImagen = imagenHistoria.GetComponent<Button>();
            if (botonImagen == null)
                botonImagen = imagenHistoria.gameObject.AddComponent<Button>();
            botonImagen.onClick.AddListener(Siguiente);
        }

        // Skip = solo se conecta si el botón realmente fue asignado en el Inspector
        if (botonSkip != null)
        {
            botonSkip.onClick.AddListener(Saltar);
        }
    }

    void Update()
    {
        if (terminado) return;

        Keyboard k = Keyboard.current;
        if (k == null) return;

        if (k.leftArrowKey.wasPressedThisFrame || k.aKey.wasPressedThisFrame)
        {
            if (indice > 0)
            {
                if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
                SonidoBotonesGlobal.ReproducirClick();
                Anterior();
            }
        }
        else if (k.rightArrowKey.wasPressedThisFrame || k.dKey.wasPressedThisFrame || k.spaceKey.wasPressedThisFrame)
        {
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
            SonidoBotonesGlobal.ReproducirClick();
            Siguiente();
        }
        else if (k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame || k.escapeKey.wasPressedThisFrame)
        {
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
            SonidoBotonesGlobal.ReproducirClick();
            Saltar();
        }
    }

    public void Anterior()
    {
        if (terminado || indice <= 0) return;

        indice--;
        if (imagenHistoria != null && indice < paginas.Length)
        {
            imagenHistoria.sprite = paginas[indice];
        }

        ReproducirAudioActual();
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

        if (imagenHistoria != null)
        {
            imagenHistoria.sprite = paginas[indice];
        }

        ReproducirAudioActual();
    }

    void ReproducirAudioActual()
    {
        if (audiosPaginas != null && indice < audiosPaginas.Length && audiosPaginas[indice] != null && audioSource != null)
        {
            audioSource.PlayOneShot(audiosPaginas[indice]);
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
}