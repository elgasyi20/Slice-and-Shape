using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using System.Collections;

public class CarPedal : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{

    public Sprite defaultGraphic;
    public Sprite pressedGraphic;

    public Image graphicComponent;

    public UnityEvent onMouse;
    
    //sound
    public AudioSource audioSource;
    public float fadeOutDuration = 1f; // durasi fade out dalam detik
    private Coroutine fadeOutCoroutine;

    bool isMouseDown;

    void Start()
    {
        graphicComponent.sprite = defaultGraphic;

        if (audioSource != null)
        {
            audioSource.loop = true;  // Set audio looping
            audioSource.volume = 0.5f;
        }
    }

    void Update()
    {
        if(isMouseDown)
        {
            onMouse.Invoke();
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        isMouseDown = true;
        graphicComponent.sprite = pressedGraphic;

        if (fadeOutCoroutine != null)
        {
            StopCoroutine(fadeOutCoroutine);
            fadeOutCoroutine = null;
        }
        if (audioSource != null && !audioSource.isPlaying)
        {
            audioSource.volume = 0.5f; // volume saat mulai
            audioSource.Play();
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isMouseDown = false;
        graphicComponent.sprite = defaultGraphic;

        if (audioSource != null && audioSource.isPlaying)
        {
            if (fadeOutCoroutine != null)
                StopCoroutine(fadeOutCoroutine);
            fadeOutCoroutine = StartCoroutine(FadeOutAudio());
        }
    }

    private IEnumerator FadeOutAudio()
    {
        float startVolume = audioSource.volume;
        float time = 0f;
        while (time < fadeOutDuration)
        {
            time += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(startVolume, 0f, time / fadeOutDuration);
            yield return null;
        }
        audioSource.Stop();
        audioSource.volume = 0.5f; // reset volume untuk pemutaran berikutnya
        fadeOutCoroutine = null;
    }

}
