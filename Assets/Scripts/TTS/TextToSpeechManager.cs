using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using TheAshBot.Assets.TextAndVoiceGenerationToolkit.AzureSpeech.Core;
using TheAshBot.Assets.TextAndVoiceGenerationToolkit.AzureSpeech.MonoBehaviours;
using UnityEngine;

public class TextToSpeechManager : MonoBehaviour
{
    private AzureTextToSpeech azureTextToSpeech;

    private AudioSource audioSource;


    private void Awake()
    {
        azureTextToSpeech = GetComponent<AzureTextToSpeech>();
        audioSource = GetComponent<AudioSource>();
    }

    public void StopPlaying()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
        }
        StopAllCoroutines();
    }

    public IEnumerator GetAudio(string inputText, AzureSpeechEnums.ShortNames voiceName)
    {
        Task<AudioClip> task = azureTextToSpeech.CallAzure(inputText, voiceName);
        yield return new WaitUntil(() => task.IsCompleted);

        AudioClip clip = task.Result;
        audioSource.clip = clip;
        audioSource.Play();

        yield return new WaitUntil(() => !audioSource.isPlaying);
    }

}
