using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using TheAshBot.Assets.TextAndVoiceGenerationToolkit.AzureSpeech.Core;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class Line
{
    public string role;
    public string dialogue;
    public string stageDirectionPreLine;
}

public class Scene
{
    public string actNum;
    public string sceneNum;
    public string synopsis;
    public string characters;
    public List<Line> scripts = new List<Line>();
    string _filePath;

    public void Parse(string filePath)
    {
        _filePath = filePath;
        // TODO: portable way of streaming text (android uses UnityWebRequest)
        string scriptText;
        if (Application.platform == RuntimePlatform.Android)
        {
            UnityWebRequest www = UnityWebRequest.Get(filePath);
            www.SendWebRequest();
            while (!www.isDone) ;
            scriptText = www.downloadHandler.text;
        }
        else
        {
            scriptText = File.ReadAllText(filePath);
        }
        DoParse(scriptText);
    }
    public void Parse(TextAsset fileContent)
    {
        DoParse(fileContent.text);
    }

    void DoParse(string scriptText)
    {
        using (var reader = new StringReader(scriptText))
        {
            string line;
            // Parse preamble
            line = reader.ReadLine();
            Debug.Assert(line == "=====");

            line = reader.ReadLine();
            string[] parts = line.Split(':');
            Debug.Assert(parts[0].Trim() ==  "act");
            actNum = parts[1].Trim();

            line = reader.ReadLine();
            parts = line.Split(':');
            Debug.Assert(parts[0].Trim() ==  "scene");
            sceneNum = parts[1].Trim();

            line = reader.ReadLine();
            parts = line.Split(':');
            Debug.Assert(parts[0].Trim() ==  "synopsis");
            synopsis = parts[1].Trim();

            line = reader.ReadLine();
            parts = line.Split(':');
            Debug.Assert(parts[0].Trim() ==  "characters");
            characters = parts[1].Trim();

            line = reader.ReadLine();
            Debug.Assert(line == "=====");
            scripts.Add(new Line
            {
                role = "Narrator",
                stageDirectionPreLine = "",
                dialogue = $"Act {actNum}, Scene {sceneNum}"
            });
            scripts.Add(new Line
            {
                role = "Narrator",
                stageDirectionPreLine = "",
                dialogue = synopsis
            });
            scripts.Add(new Line
            {
                role = "Narrator",
                stageDirectionPreLine = "",
                dialogue = "Start Scene"
            });

            // Parse script
            // Find first role (discard all texts before first role appears)
            string currRole = "";
            string currStageDirection = "";
            string currDialogue = "";
            while ((line = reader.ReadLine()) != null)
            {
                (currRole, currStageDirection, currDialogue) = ParseLine(line);
                if (currRole != "")
                {
                    break;
                }
            }

            while ((line = reader.ReadLine()) != null)
            {
                Debug.Assert(currRole != "");
                (var newRole, var newStageDirection, var newDialogue) = ParseLine(line);
                if (newRole != "")
                {
                    scripts.Add(new Line
                    {
                        role = currRole,
                        stageDirectionPreLine = currStageDirection,
                        dialogue = currDialogue
                    });
                    currRole = newRole;
                    currStageDirection = newStageDirection;
                    currDialogue = newDialogue;
                }
                else
                {
                    currDialogue += " " + line.Trim();
                }
            }
            scripts.Add(new Line
            {
                role = currRole,
                stageDirectionPreLine = currStageDirection,
                dialogue = currDialogue
            });
            scripts.Add(new Line
            {
                role = "Narrator",
                stageDirectionPreLine = "",
                dialogue = "End Scene"
            });
        }

    }

    Tuple<string, string, string> ParseLine(string line)
    {
        int colonIndex = line.IndexOf(':');
        if (colonIndex > -1)
        {
            string dialogue = line.Substring(colonIndex + 1).Trim();
            string roleAndDirection = line.Substring(0, colonIndex + 1).Trim();
            var match = Regex.Match(roleAndDirection, @"(.*?)(\([^)]*\))?\s*:");
            if (match.Success)
            {
                Debug.Assert(match.Groups.Count >= 2);
                var role = match.Groups[1].Value.ToString().Trim();
                string stageDirection = "";
                if (match.Groups.Count == 3)
                {
                    stageDirection = match.Groups[2].Value.ToString().Trim();
                }
                return Tuple.Create(role, stageDirection, dialogue);
            }
        }
        return Tuple.Create("", "", "");
    }

    public void Print()
    {
        Debug.Log("=====");
        Debug.Log("Act: " + actNum);
        Debug.Log("Scene: " + sceneNum);
        Debug.Log("synopsis: " + synopsis);
        Debug.Log("characters: " + characters);
        Debug.Log("=====");

        foreach (var line in scripts)
        {
            // var lineTxt = line.role;
            // if (line.stageDirectionPreLine != "")
            // {
            //     lineTxt += $" ({line.stageDirectionPreLine}) ";
            // }
            // lineTxt += ": " + line.dialogue;
            // Debug.Log(lineTxt);
            Debug.Log("------------");
            Debug.Log(line.role);
            Debug.Log(line.stageDirectionPreLine);
            Debug.Log(line.dialogue);
            Debug.Log("------------");
        }
    }

    // public List<Tuple<string, string, string>> BuildNarration()
    // {
    //     var narration = new List<Tuple<string, string, string>>{
    //         Tuple.Create("Narrator", "", $"Act {actNum}, Scene {sceneNum}"),
    //         Tuple.Create("Narrator", "", synopsis),
    //         Tuple.Create("Narrator", "", "Start scene"),
    //     };
    //     foreach (var line in _scripts)
    //     {
    //         narration.Add(
    //             Tuple.Create(line.role, line.stageDirectionPreLine, line.dialogue)
    //         );
    //     }
    //     narration.Add(Tuple.Create("Narrator", "", "End scene"));
    //     return narration;
    // }
}

public class ScriptReader : MonoBehaviour
{
    [SerializeField]
    TextToSpeechManager _tts;
    [SerializeField]
    SpeechOnlyManager _stt;
    [SerializeField]
    TextMeshProUGUI _lineText;
    [SerializeField]
    TextMeshProUGUI _titleText;
    [SerializeField]
    TextMeshProUGUI _selectedRoleText;
    [SerializeField]
    TextMeshProUGUI _playButtonText;
    bool _play;
    int _currLine;
    bool _startScript = false;
    float _touchDuration;
    Touch _touch;
    static Dictionary<string,AzureSpeechEnums.ShortNames> _voices = new Dictionary<string, AzureSpeechEnums.ShortNames> 
    {
        {"narrator", AzureSpeechEnums.ShortNames.en_GB_SoniaNeural},
        {"zhou puyuan", AzureSpeechEnums.ShortNames.en_GB_ElliotNeural},
        {"zhou ping", AzureSpeechEnums.ShortNames.en_GB_OliverNeural},
        {"zhou fanyi", AzureSpeechEnums.ShortNames.en_GB_AbbiNeural},
        {"zhou chong", AzureSpeechEnums.ShortNames.en_GB_NoahNeural},
        {"lu gui", AzureSpeechEnums.ShortNames.en_AU_TimNeural},
        {"lu shiping", AzureSpeechEnums.ShortNames.en_AU_FreyaNeural},
        {"lu sifeng", AzureSpeechEnums.ShortNames.en_GB_HollieNeural},
        {"lu dahai", AzureSpeechEnums.ShortNames.en_GB_EthanNeural},
        {"default", AzureSpeechEnums.ShortNames.en_GB_RyanNeural},
    };
    static Dictionary<string, string> _roleNicknames = new Dictionary<string, string> 
    {
        {"narrator", "narrator"},
        {"zhou puyuan", "zhou puyuan"},
        {"zhou ping", "zhou ping"},
        {"voice outside", "zhou ping"}, // A3S5
        {"zhou fanyi", "zhou fanyi"},
        {"zhou chong", "zhou chong"},
        {"lu gui", "lu gui"},
        {"lu shiping", "lu shiping"},
        {"mrs. lu", "lu shiping"}, // A3S5
        {"mrs. lu's voice", "lu shiping"}, // A3S5
        {"lu sifeng", "lu sifeng"},
        {"lu dahai", "lu dahai"},
        {"lu dahai's voice", "lu dahai"}, // A3S5
    };
    // Start is called before the first frame update
    void Start()
    {
        // _script = new List<Tuple<string, string>>{
        //     Tuple.Create("Narrator", "Act 1, Scene 7"),
        //     Tuple.Create("Narrator", "Zhou Puyuan reminisces about his old lover to Zhou Ping"),
        //     Tuple.Create("Narrator", "Start scene"),
        //     Tuple.Create("Zhou Puyuan", "Oh, no! Who's been opening these windows?"),
        //     Tuple.Create("Zhou Ping", "Chong and I opened them."),
        //     Tuple.Create("Zhou Puyuan", "Shut them. (Taking off his spectacles and wiping them) I don't want the servants running in and out of this room all the time. I'll be resting in here shortly and I don't want to be disturbed."),
        //     Tuple.Create("Zhou Ping", "Sure"),
        //     Tuple.Create("Narrator", "End scene"),
        // };
        // _scene = new Scene();
        // _scene.Parse(Path.Combine(Application.streamingAssetsPath, "scripts", "A1S1.txt"));
        // _sceneA2S1 = new Scene();
        // _sceneA2S1.Parse(Path.Combine(Application.streamingAssetsPath, "scripts", "A2S1.txt"));

        // _sceneA2S8 = new Scene();
        // _sceneA2S8.Parse(Path.Combine(Application.streamingAssetsPath, "scripts", "A2S8.txt"));

        // _sceneA3S5 = new Scene();
        // _sceneA3S5.Parse(Path.Combine(Application.streamingAssetsPath, "scripts", "A3S5.txt"));

        // _scene.Print();
        _currLine = 0;
        _play = true;
        _playButtonText.text = "Pause";
        RestartScene();
    }

    public void StartScript()
    {
        _startScript = true;
    }

    void StopPlaying()
    {
        _tts.StopPlaying();
        _stt.StopAllCoroutines();
        StopAllCoroutines();
    }

    public void TogglePlay()
    {
        if (_play)
        {
            StopPlaying();
        }
        else
        {
            StartCoroutine(DoStartScript(PersistentData.Instance.Scene));
        }
        _play = !_play;
        _playButtonText.text = _play? "Pause" : "Play";
    }

    string RemoveStageDirections(string line)
    {
        return Regex.Replace(line, @"\([^)]*\)", " ");;
    }
    string ReplaceHardPronunciations(string line)
    {
        return Regex.Replace(line, @"ma'am", "mam", RegexOptions.IgnoreCase);;
    }


    string ProcessLine(string line)
    {
        line = RemoveStageDirections(line);
        line = ReplaceHardPronunciations(line);
        return line;
    }

    public void BackToSceneList()
    {
        SceneManager.LoadScene("SceneList");
    }


    public void NextLine()
    {
        if (PersistentData.Instance.Scene == null)
        {
            return;
        }
        StopPlaying();
        if (_currLine < PersistentData.Instance.Scene.scripts.Count)
        {
            _currLine += 1;
        }
        StartCoroutine(DoStartScript(PersistentData.Instance.Scene));
    }
    public void PrevLine()
    {
        if (PersistentData.Instance.Scene == null)
        {
            return;
        }
        StopPlaying();
        if (_currLine > 0)
        {
            _currLine -= 1;
        }
        StartCoroutine(DoStartScript(PersistentData.Instance.Scene));
    }
    public void RestartScene()
    {
        if (PersistentData.Instance.Scene == null)
        {
            return;
        }
        StopPlaying();
        _currLine = 0;
        _titleText.text = $"A{PersistentData.Instance.Scene.actNum}S{PersistentData.Instance.Scene.sceneNum}: {PersistentData.Instance.Scene.synopsis}";
        _selectedRoleText.text = $"Selected Role: {PersistentData.Instance.SelectedRole}";
        StartCoroutine(DoStartScript(PersistentData.Instance.Scene));
    }

    IEnumerator DoStartScript(Scene scene)
    {
        while (_currLine < scene.scripts.Count)
        {
            var line = scene.scripts[_currLine];
            var voiceDialogue = ProcessLine(line.dialogue);
            var realRole = ProcessLine(line.role);
            realRole = _roleNicknames[realRole.ToLower().Trim()];
            var voice = _voices[realRole];
            // Debug.Log(role + ": " + line);

            // Display line
            if (realRole == PersistentData.Instance.SelectedRole.ToLower())
            {
                _lineText.text = $"{line.role}:";
            }
            else
            {
                if (line.stageDirectionPreLine != "")
                {
                    _lineText.text = $"{line.role} {line.stageDirectionPreLine}: {line.dialogue}";
                }
                else
                {
                    _lineText.text = $"{line.role}: {line.dialogue}";
                }
            }

            // Voice line
            if (realRole == PersistentData.Instance.SelectedRole.ToLower())
            {
                yield return _stt.WaitForInput();
            }
            else
            {
                yield return _tts.GetAudio(voiceDialogue, voice);
            }
            _currLine++;
        }
    }

    void RevealSelectedRoleLine()
    {
        var line = PersistentData.Instance.Scene.scripts[_currLine];
        var realRole = ProcessLine(line.role);
        realRole = _roleNicknames[realRole.ToLower().Trim()];
        // Display line
        if (line.stageDirectionPreLine != "")
        {
            _lineText.text = $"{line.role} {line.stageDirectionPreLine}: {line.dialogue}";
        }
        else
        {
            _lineText.text = $"{line.role}: {line.dialogue}";
        }

    }
    void ConcealSelectedRoleLine()
    {
        var line = PersistentData.Instance.Scene.scripts[_currLine];
        var realRole = ProcessLine(line.role);
        realRole = _roleNicknames[realRole.ToLower().Trim()];
        // Display line
        if (realRole == PersistentData.Instance.SelectedRole.ToLower())
        {
            _lineText.text = $"{line.role}:";
        }
        else
        {
            if (line.stageDirectionPreLine != "")
            {
                _lineText.text = $"{line.role} {line.stageDirectionPreLine}: {line.dialogue}";
            }
            else
            {
                _lineText.text = $"{line.role}: {line.dialogue}";
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        // if (_startScript)
        // {
        //     // TODO: disable start until the script is finished
        //     StartCoroutine(DoStartScript());
        //     _startScript = false;
        // }
        if (Input.touchCount > 0)
        {
            _touch = Input.GetTouch(0);

            if (_touch.phase == TouchPhase.Began)
            {
                _touchDuration = 0;
            }

            if (_touch.phase == TouchPhase.Stationary || _touch.phase == TouchPhase.Moved)
            {
                _touchDuration += Time.deltaTime;

                // Trigger event X if touch is held for more than 1 second
                if (_touchDuration > 1.0f)
                {
                    RevealSelectedRoleLine();
                }
            }

            if (_touch.phase == TouchPhase.Ended)
            {
                // Trigger event Y when touch is released after a hold
                if (_touchDuration > 1.0f)
                {
                    ConcealSelectedRoleLine();
                }
            }
        }
        
    }
}
