using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.Events;

public class TTSController : MonoBehaviour {

    // public TMP_Text replyText;
    TextToSpeech tts;
    // [SerializeField]
    // private ChatTrigger c_Trigger;
    
    void Start()
    {
        tts = GetComponent<TextToSpeech>();
    }

    public void Speak(string verbal)
    {   
        /*  Change these settings to alter the Voice qualities
            tts.SetDefault(false);    Retrieves default voice on device.
            ChangeLanguage();         Defaults to US locale.
            ChangeSpeed();            Between 0 and 2 with 1 being the normal speed.
            ChangePitch();            Between 0 and 2 with 1 being the normal pitch.
            ChangeQuality();          Between 1 and 5 with higher being better.
        */

        tts.Speak(verbal, (string errorMsg) =>
        {
            // tts.ShowToast(errorMsg);
            Debug.Log(errorMsg);
            // c_Trigger.ReplyDispatchChat(verbal);
        });
    }

    public void ChangeQuality(int quality)
    {
        tts.SetQuality((int)((quality * 100)));
    }
    public void ChangeSpeed(float speed)
    {
        tts.SetSpeed(speed);
    }
    public void ChangeLanguage()
    {
        tts.SetLanguage(TextToSpeech.Locale.UK);
    }   
    public void ChangePitch(float pitch)
    {
        tts.SetPitch(pitch);
    }

}
