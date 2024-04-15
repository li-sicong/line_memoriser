using UnityEngine;
using UnityEngine.UI;
using KKSpeech;
using TMPro;

public class RecordingCanvas : MonoBehaviour
{
  [SerializeField]
  GameObject _startRecordingButton;
  // public TextMeshProUGUI resultText;
  [SerializeField]
  SpeechRecognizerListener _listener;
  [SerializeField]
  TMP_Text _resultText;


  void Start()
  {
    _startRecordingButton.SetActive(true);
    if (SpeechRecognizer.ExistsOnDevice())
    {
      _listener.onAuthorizationStatusFetched.AddListener(OnAuthorizationStatusFetched);
      _listener.onAvailabilityChanged.AddListener(OnAvailabilityChange);
      _listener.onErrorDuringRecording.AddListener(OnError);
      _listener.onErrorOnStartRecording.AddListener(OnError);
      _listener.onFinalResults.AddListener(OnFinalResult);
      _listener.onPartialResults.AddListener(OnPartialResult);
      _listener.onEndOfSpeech.AddListener(OnEndOfSpeech);
      SpeechRecognizer.RequestAccess();
    }
    else
    {
      _resultText.text = "Sorry, but this device doesn't support speech recognition";
#if !UNITY_EDITOR
      // startRecordingButton.enabled = false;
      _startRecordingButton.SetActive(false);
#endif
    }


  }

  public void OnFinalResult(string result)
  {
    Debug.Log("OnFinalResult");
    // startRecordingButton.GetComponentInChildren<TextMeshProUGUI>().text = "Speak";
    _resultText.text = result;
    _startRecordingButton.SetActive(true);
  }

  public void OnPartialResult(string result)
  {
    Debug.Log("OnPartialResult");
    _resultText.text = result;
  }

  public void OnAvailabilityChange(bool available)
  {
    Debug.Log("OnAvailabilityChange");
    _startRecordingButton.SetActive(available);
    if (!available)
    {
      _resultText.text = "Speech Recognition not available";
    }
    else
    {
      _resultText.text = "(Listening...)";
    }
  }

  public void OnAuthorizationStatusFetched(AuthorizationStatus status)
  {
    Debug.Log("OnAuthorizationStatusFetched");
    switch (status)
    {
      case AuthorizationStatus.Authorized:
        // startRecordingButton.enabled = true;
        break;
      default:
        // startRecordingButton.enabled = false;
        _resultText.text = "Cannot use Speech Recognition, authorization status is " + status;
        _startRecordingButton.SetActive(false);
        break;
    }
  }

  public void OnEndOfSpeech()
  {
    Debug.Log("OnEndOfSpeech");
    // startRecordingButton.gameObject.SetActive(true);
    // startRecordingButton.GetComponentInChildren<TextMeshProUGUI>().text = "Speak";
  }

  public void OnError(string error)
  {
    Debug.LogError(error);
    // startRecordingButton.GetComponentInChildren<TextMeshProUGUI>().text = "Speak";
    // startRecordingButton.gameObject.SetActive(true);
    // startRecordingButton.enabled = true;
  }

  public void OnStartRecordingPressed()
  {
    Debug.Log("OnStartRecordingPressed");
    if (SpeechRecognizer.IsRecording())
    {
#if UNITY_IOS && !UNITY_EDITOR
			SpeechRecognizer.StopIfRecording();
			// startRecordingButton.GetComponentInChildren<TextMeshProUGUI>().text = "Stopping";
      // startRecordingButton.gameObject.SetActive(false);
			// startRecordingButton.enabled = false;
#elif UNITY_ANDROID && !UNITY_EDITOR
			SpeechRecognizer.StopIfRecording();
			// startRecordingButton.GetComponentInChildren<TextMeshProUGUI>().text = "Speak";
#endif
    }
    else
    {
      SpeechRecognizer.StartRecording(true);
      // startRecordingButton.GetComponentInChildren<TextMeshProUGUI>().text = "Stop";
      // startRecordingButton.gameObject.SetActive(false);
      _resultText.text = "Say something :-)";
    }
  }
}
