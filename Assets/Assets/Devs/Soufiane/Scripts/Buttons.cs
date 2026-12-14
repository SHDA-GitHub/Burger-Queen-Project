using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Buttons : MonoBehaviour
{
    [Header("Audio / Visual")]
    [SerializeField] private FadeScript fade;
    [SerializeField] private AudioClip confirm;
    [SerializeField] private AudioSource audioSource;


    private void Awake()
    {
        fade = FindAnyObjectByType<FadeScript>();
    }

    public void StartGame()
    {
        TryChangeScene(StartGameSequence());
    }

    public void Quit()
    {
        StartCoroutine(QuitSequence());
    }
    private void TryChangeScene(IEnumerator sequence)
    {
        StartCoroutine(sequence);
    }

    private IEnumerator StartGameSequence()
    {
        PlayConfirmEffect();
        yield return fade.ImageFadeInFlash();
        yield return new WaitForSeconds(0.9f);
        SceneManager.LoadScene("Main");
    }

    private IEnumerator QuitSequence()
    {
        PlayConfirmEffect();
        yield return fade.ImageFadeInFlash();
        yield return new WaitForSeconds(0.9f);
        Application.Quit();
        Debug.Log("Quit!");
    }

    private void PlayConfirmEffect()
    {
        if (audioSource != null && confirm != null)
            audioSource.PlayOneShot(confirm);
    }
}
