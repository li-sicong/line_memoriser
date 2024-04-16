using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using TheAshBot.Assets.TextAndVoiceGenerationToolkit.AzureSpeech.Core;
using Unity.VisualScripting;
using UnityEngine;


class Line
{
    public string role;
    public string dialogue;
    public string stageDirectionPreLine;
}

class Scene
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
        // string sJson;
        // if (Application.platform == RuntimePlatform.Android)
        // {
        //     UnityWebRequest www = UnityWebRequest.Get(filePath);
        //     www.SendWebRequest();
        //     while (!www.isDone) ;
        //     sJson = www.downloadHandler.text;
        // }
        // else
        // {
        //     sJson = File.ReadAllText(filePath);
        // }

        using (StreamReader reader = new StreamReader(filePath))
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
    SpeechToTextManager _stt;
    Scene _scene;
    string _selectedRole;
    int _currLine;
    bool _startScript = false;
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
    // Start is called before the first frame update
    void Start()
    {
        // _script = new List<Tuple<string, string>>{
        //     Tuple.Create("Narrator", "Act 1, Scene 7"),
        //     Tuple.Create("Narrator", "Zhou Puyuan reminisces about his old lover to Zhou Ping"),
        //     Tuple.Create("Narrator", "Start scene"),
        //     Tuple.Create("Zhou Puyuan", "Oh, no! Who’s been opening these windows?"),
        //     Tuple.Create("Zhou Ping", "Chong and I opened them."),
        //     Tuple.Create("Zhou Puyuan", "Shut them. (Taking off his spectacles and wiping them) I don’t want the servants running in and out of this room all the time. I’ll be resting in here shortly and I don’t want to be disturbed."),
        //     Tuple.Create("Zhou Ping", "Sure"),
        //     Tuple.Create("Narrator", "End scene"),
        // };
        _scene = new Scene();
        _scene.Parse(Path.Combine(Application.streamingAssetsPath, "scripts", "A1S1.txt"));
        _scene.Print();
        _selectedRole = "Lu Sifeng";
        _currLine = 0;
    }

    public void StartScript()
    {
        _startScript = true;
    }

    string RemoveStageDirections(string line)
    {
        return Regex.Replace(line, @"\([^)]*\)", " ");;
    }

    string ProcessLine(string line)
    {
        line = RemoveStageDirections(line);
        return line;
    }

    public IEnumerator DoStartScript()
    {
        for (int i = 0; i < _scene.scripts.Count; ++i)
        {
            var line = _scene.scripts[i];
            line.role = ProcessLine(line.role);
            line.dialogue = ProcessLine(line.dialogue);
            var voice = _voices[line.role.ToLower()];
            // Debug.Log(role + ": " + line);
            if (line.role == _selectedRole)
            {
                yield return _stt.WaitForInput();
            }
            else
            {
                yield return _tts.GetAudio(line.dialogue, voice);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (_startScript)
        {
            // TODO: disable start until the script is finished
            StartCoroutine(DoStartScript());
            _startScript = false;
        }
        
    }
}
