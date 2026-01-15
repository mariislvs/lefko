using UnityEngine;
using System.Collections;

public class MusicZoneTrigger : MonoBehaviour
{
    public AudioClip musicaDestaFase;
    public float tempoDeFade = 1.5f; // Tempo em segundos para a transição

    private AudioSource audioSource;
    private bool jaTocou = false;

    // Referência estática para controlar a música globalmente
    private static MusicZoneTrigger instanciaAtiva;

    void Awake()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.clip = musicaDestaFase;
        audioSource.loop = true;
        audioSource.playOnAwake = false;
        audioSource.volume = 0; // Começa mudo para o Fade In
        audioSource.spatialBlend = 0f;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !jaTocou)
        {
            // Se houver uma música tocando, inicia o Fade Out dela
            if (instanciaAtiva != null)
            {
                instanciaAtiva.PararMusicaComFade();
            }

            // Inicia a nova música com Fade In
            jaTocou = true;
            instanciaAtiva = this;
            StartCoroutine(FadeIn());
            Debug.Log("Iniciando Fade In: " + musicaDestaFase.name);
        }
    }

    public void PararMusicaComFade()
    {
        StartCoroutine(FadeOut());
    }

    IEnumerator FadeIn()
    {
        audioSource.Play();
        float fluxo = 0;
        while (fluxo < tempoDeFade)
        {
            fluxo += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(0, 1, fluxo / tempoDeFade);
            yield return null;
        }
        audioSource.volume = 1;
    }

    IEnumerator FadeOut()
    {
        float volumeInicial = audioSource.volume;
        float fluxo = 0;
        while (fluxo < tempoDeFade)
        {
            fluxo += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(volumeInicial, 0, fluxo / tempoDeFade);
            yield return null;
        }
        audioSource.Stop();
        audioSource.volume = 0;
    }
}