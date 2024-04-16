using UnityEngine;
using UnityEngine.UI;

using TheAshBot.Assets.TextAndVoiceGenerationToolkit.AzureSpeech.Core;
using TheAshBot.Assets.TextAndVoiceGenerationToolkit.AzureSpeech.MonoBehaviours;
using TMPro;
using System.Collections;

public class SpeechToTextManager : MonoBehaviour
{


    [SerializeField] private TextMeshProUGUI Text;
    [SerializeField] private int microphoneIndex;


    private AudioClip audioClip;
    private MicrophoneUtils microphone;
    private AzureSpeechToText speechToText;

    bool _readyForNextText;
    bool _textObtained;


    private void Awake()
    {
        microphone = new MicrophoneUtils(microphoneIndex);
        speechToText = GetComponent<AzureSpeechToText>();
        _readyForNextText = false;
        _textObtained = false;
    }

    public void StartRecording()
    {
        if (_readyForNextText)
        {
            Debug.Log("StartRecording");
            microphone.StartRecording();
        }
    }

    public void StopRecording()
    {
        if (_readyForNextText)
        {
            Debug.Log("StopRecording");
            audioClip = microphone.StopRecording();
            GetText();
        }
    }

    private async void GetText()
    {
        Debug.Log("Getting Text");
        Text.text = await speechToText.CallAzure(audioClip);
        Debug.Log("Got Text");
        _textObtained = true;
    }

    public IEnumerator WaitForInput()
    {
        _readyForNextText = true;
        yield return new WaitUntil(() => _textObtained);
        _readyForNextText = false;
        _textObtained = false;
        yield return null;
    }


}