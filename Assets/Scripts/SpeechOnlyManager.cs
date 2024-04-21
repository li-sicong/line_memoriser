using UnityEngine;
using UnityEngine.UI;

using TheAshBot.Assets.TextAndVoiceGenerationToolkit.AzureSpeech.Core;
using TheAshBot.Assets.TextAndVoiceGenerationToolkit.AzureSpeech.MonoBehaviours;
using TMPro;
using System.Collections;

/// <summary>
/// Have the same interface as an STT manager, but without the actual ability to transcribe text
/// </summary>
public class SpeechOnlyManager : MonoBehaviour
{

    bool _readyForNextInput;
    bool _inputObtained;


    private void Awake()
    {
        _readyForNextInput = false;
        _inputObtained = false;
    }

    public void StartRecording()
    {
        if (_readyForNextInput)
        {
            Debug.Log("StartRecording");
        }
    }

    public void StopRecording()
    {
        if (_readyForNextInput)
        {
            Debug.Log("StopRecording");
            _inputObtained = true;
        }
    }

    public IEnumerator WaitForInput()
    {
        _readyForNextInput = true;
        yield return new WaitUntil(() => _inputObtained);
        _readyForNextInput = false;
        _inputObtained = false;
        yield return null;
    }


}