
using UnityEngine;
using UnityEngine.EventSystems;

public class BotonMenu : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    public float escalaEncima = 1.08f;
    public float escalaPulsado = 0.95f;
    public float velocidad = 12f;

    public AudioClip sonidoEncima;
    public AudioClip sonidoClic;

    private Vector3 escalaNormal;
    private float escalaObjetivo = 1f;
    private AudioSource audioSource;

    void Start()
    {
        escalaNormal = transform.localScale;

        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
    }

    void Update()
    {
        transform.localScale = Vector3.Lerp(
            transform.localScale,
            escalaNormal * escalaObjetivo,
            velocidad * Time.unscaledDeltaTime
        );
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        escalaObjetivo = escalaEncima;

        if (sonidoEncima != null && audioSource != null)
            audioSource.PlayOneShot(sonidoEncima);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        escalaObjetivo = 1f;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        escalaObjetivo = escalaPulsado;

        if (sonidoClic != null && audioSource != null)
            audioSource.PlayOneShot(sonidoClic);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        escalaObjetivo = escalaEncima;
    }
}
