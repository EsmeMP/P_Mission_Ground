using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Pone estrellitas que brillan en el cielo del menú.
// Va en un objeto de UI (dentro del Canvas) que cubra toda la pantalla.
public class EstrellasCielo : MonoBehaviour
{
    [Header("Arrastra aquí los 12 frames de estrella_brillo, en orden")]
    public Sprite[] frames;

    [Header("Cuántas estrellas y qué tan rápido brillan")]
    public int cantidad = 14;
    public float fps = 12f;

    [Header("Tamaño: múltiplos de 16 para que se vean nítidas (2 = 32 px, 4 = 64 px)")]
    public int tamanoMin = 2;
    public int tamanoMax = 4;

    [Header("Parte de la pantalla donde salen (desde arriba). 0.45 = el 45% de arriba")]
    [Range(0.1f, 1f)] public float zonaCielo = 0.45f;

    [Header("Segundos de espera entre un brillo y otro")]
    public float pausaMin = 0.5f;
    public float pausaMax = 3f;

    void Start()
    {
        if (frames == null || frames.Length == 0)
        {
            Debug.LogWarning("EstrellasCielo: falta asignar los frames de la estrella.");
            return;
        }

        for (int i = 0; i < cantidad; i++)
        {
            GameObject go = new GameObject("Estrella", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(transform, false);

            Image img = go.GetComponent<Image>();
            img.raycastTarget = false;   // para que no bloquee los clics de los botones
            img.preserveAspect = true;

            // Posición al azar dentro de la zona del cielo
            RectTransform rt = go.GetComponent<RectTransform>();
            Vector2 ancla = new Vector2(Random.Range(0.03f, 0.97f), Random.Range(1f - zonaCielo, 0.97f));
            rt.anchorMin = ancla;
            rt.anchorMax = ancla;
            rt.anchoredPosition = Vector2.zero;

            float lado = 16f * Random.Range(tamanoMin, tamanoMax + 1);
            rt.sizeDelta = new Vector2(lado, lado);

            StartCoroutine(Titilar(img));
        }
    }

    IEnumerator Titilar(Image img)
    {
        img.enabled = false;
        // Cada estrella empieza en un momento distinto para que no brillen todas juntas
        yield return new WaitForSeconds(Random.Range(0f, pausaMax));

        WaitForSeconds espera = new WaitForSeconds(1f / fps);
        while (true)
        {
            img.enabled = true;
            foreach (Sprite f in frames)
            {
                img.sprite = f;
                yield return espera;
            }
            img.enabled = false;
            yield return new WaitForSeconds(Random.Range(pausaMin, pausaMax));
        }
    }
}
