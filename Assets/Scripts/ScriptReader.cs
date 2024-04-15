using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using TheAshBot.Assets.TextAndVoiceGenerationToolkit.AzureSpeech.Core;
using Unity.VisualScripting;
using UnityEngine;

public class ScriptReader : MonoBehaviour
{
    [SerializeField]
    TextToSpeechManager _tts;
    List<Tuple<string, string>> _script; // Role, Line
    string _role;
    int _currLine;
    bool _startScript = false;
    // Start is called before the first frame update
    void Start()
    {
        _script = new List<Tuple<string, string>>{
            Tuple.Create("Narrator", "Act 1, Scene 7"),
            Tuple.Create("Narrator", "Zhou Puyuan reminisces about his old lover to Zhou Ping"),
            Tuple.Create("Narrator", "Start scene"),
            Tuple.Create("Zhou Puyuan", "Oh, no! Who’s been opening these windows?"),
            Tuple.Create("Zhou Ping", "Chong and I opened them."),
            Tuple.Create("Zhou Puyuan", "Shut them. (Taking off his spectacles and wiping them) I don’t want the servants running in and out of this room all the time. I’ll be resting in here shortly and I don’t want to be disturbed."),
            Tuple.Create("Zhou Ping", "Sure"),
            Tuple.Create("Narrator", "End scene"),
        };
        _role = "Zhou Ping";
        _currLine = 0;
    }

    public void StartScript()
    {
        _startScript = true;
    }

    public IEnumerator DoStartScript()
    {
        for (int i = 0; i < _script.Count; ++i)
        {
            (var role, var line) = _script[i];
            Debug.Log(role + ": " + line);
            yield return _tts.GetAudio(line, AzureSpeechEnums.ShortNames.en_GB_RyanNeural);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (_startScript)
        {
            StartCoroutine(DoStartScript());
            _startScript = false;
        }
        
    }
}
