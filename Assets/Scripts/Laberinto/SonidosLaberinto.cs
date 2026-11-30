using UnityEngine;

// Reproduce los sonidos del minijuego del laberinto.
// Desde cualquier script se usa así:
//   SonidosLaberinto.Paso();   SonidosLaberinto.Estrella();   SonidosLaberinto.Choque();
//   SonidosLaberinto.PararMusica();
public class SonidosLaberinto : MonoBehaviour
{
    public AudioClip paso;
    public AudioClip estrella;
    public AudioClip choque;
    [Range(0f, 1f)] public float volumen = 1f;
    [Range(0f, 1f)] public float volumenPasos = 0.6f; // los pasos suenan más bajito

    [Header("Música de fondo (si lo dejas vacío, busca el objeto 'MusicaFondo')")]
    public AudioSource musica;
    public float duracionApagado = 0.6f; // segundos que tarda en apagarse la música

    static SonidosLaberinto instancia;
    AudioSource fuente;
    float volumenMusicaInicial;
    float apagando = -1f;

    void Awake()
    {
        instancia = this;
        fuente = gameObject.AddComponent<AudioSource>();
        fuente.playOnAwake = false;
        fuente.spatialBlend = 0f;
    }

    void Start()
    {
        if (musica == null)
        {
            GameObject go = GameObject.Find("MusicaFondo");
            if (go != null) musica = go.GetComponent<AudioSource>();
        }
        if (musica != null) volumenMusicaInicial = musica.volume;
    }

    void Update()
    {
        // Baja el volumen de la música poco a poco hasta pararla
        if (apagando < 0f || musica == null) return;

        apagando += Time.unscaledDeltaTime;
        float t = duracionApagado > 0f ? apagando / duracionApagado : 1f;
        musica.volume = Mathf.Lerp(volumenMusicaInicial, 0f, t);
        if (t >= 1f)
        {
            musica.Stop();
            apagando = -1f;
        }
    }

    void OnDestroy()
    {
        if (instancia == this) instancia = null;
    }

    public static void Paso() { Sonar(instancia != null ? instancia.paso : null, true); }
    public static void Estrella() { Sonar(instancia != null ? instancia.estrella : null, false); }
    public static void Choque() { Sonar(instancia != null ? instancia.choque : null, false); }

    public static void PararMusica()
    {
        if (instancia == null || instancia.musica == null || !instancia.musica.isPlaying) return;
        instancia.volumenMusicaInicial = instancia.musica.volume;
        instancia.apagando = 0f;
    }

    static void Sonar(AudioClip clip, bool esPaso)
    {
        if (instancia == null || clip == null) return;
        float v = instancia.volumen * (esPaso ? instancia.volumenPasos : 1f);
        instancia.fuente.PlayOneShot(clip, v);
    }
}