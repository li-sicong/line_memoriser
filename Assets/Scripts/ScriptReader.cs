using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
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
    public List<string> characters;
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
    public void ParseContents(string fileContent)
    {
        DoParse(fileContent);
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
            characters = parts[1].Trim().ToLower().Split(",").ToList();
            characters = Enumerable.Select(characters, (chr) => chr.Trim() ).ToList();

            line = reader.ReadLine();
            Debug.Assert(line == "=====");

            // scripts.Add(new Line
            // {
            //     role = "Narrator",
            //     stageDirectionPreLine = "",
            //     dialogue = $"Act {actNum}, Scene {sceneNum}"
            // });
            // scripts.Add(new Line
            // {
            //     role = "Narrator",
            //     stageDirectionPreLine = "",
            //     dialogue = synopsis
            // });
            // scripts.Add(new Line
            // {
            //     role = "Narrator",
            //     stageDirectionPreLine = "",
            //     dialogue = "Start Scene"
            // });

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
            // scripts.Add(new Line
            // {
            //     role = "Narrator",
            //     stageDirectionPreLine = "",
            //     dialogue = "End Scene"
            // });
        }

    }

    static public Tuple<string, string, string> ParseLine(string line)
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

    public override string ToString()
    {
        var script = new List<string>();
        script.Add("=====");
        script.Add("Act: " + actNum);
        script.Add("Scene: " + sceneNum);
        script.Add("synopsis: " + synopsis);
        script.Add("characters: " + string.Join(",", characters));
        script.Add("=====");

        foreach (var line in scripts)
        {
            // var lineTxt = line.role;
            // if (line.stageDirectionPreLine != "")
            // {
            //     lineTxt += $" ({line.stageDirectionPreLine}) ";
            // }
            // lineTxt += ": " + line.dialogue;
            // Debug.Log(lineTxt);
            script.Add($"{line.role} {line.stageDirectionPreLine}: {line.dialogue}");
        }
        return string.Join(Environment.NewLine, script);
    }
    public void Write()
    {
        string folderPath = Path.Combine(Application.persistentDataPath, "LatestScripts");
        string filePath = Path.Combine(folderPath, $"A{actNum}S{sceneNum}.txt");
        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
            Debug.Log("Directory created: " + folderPath);
        }
        File.WriteAllText(filePath, ToString());
        Debug.Log("Scene saved to: " + filePath);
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

public static class RoleNameResolver
{
    static Dictionary<string, string> _roleNicknames = new Dictionary<string, string> 
    {
        {"narrator", "narrator"},
        {"zhou puyuan", "zhou puyuan"},
        {"zhou ping", "zhou ping"},
        {"voice outside", "zhou ping"}, // A3S5
        {"zhou fanyi", "zhou fanyi"},
        {"zhou fanyi's voice", "zhou fanyi"}, // A2S4
        {"zhou chong", "zhou chong"},
        {"zhou chong's voice", "zhou chong"}, // A1S3
        {"lu gui", "lu gui"},
        {"lu gui's voice", "lu gui"}, // A3S4
        {"lu shiping", "lu shiping"},
        {"mrs. lu", "lu shiping"}, // A3S5
        {"mrs. lu's voice", "lu shiping"}, // A3S5
        {"lu sifeng", "lu sifeng"},
        {"lu sifeng's voice", "lu sifeng"}, // A4S6
        {"lu dahai", "lu dahai"},
        {"lu dahai's voice", "lu dahai"}, // A3S5
        {"servant", "servant"},
        {"old servant", "servant"}, // A4S9
        {"none", "none"}, // No role selection, just play script
    };

    public static string ResolveRoleName(string name)
    {
        return _roleNicknames[name.Trim().ToLower()];
    }

    public static bool ContainName(string name)
    {
        return _roleNicknames.ContainsKey(name.ToLower());
    }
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
    [SerializeField]
    TextMeshProUGUI _listenModeButtonText;
    bool _listenMode;
    [SerializeField]
    Slider _progressSlider;
    [SerializeField]
    GameObject _displayArea;
    [SerializeField]
    GameObject _editArea;
    [SerializeField]
    GameObject _confirmEditWindow;
    [SerializeField]
    GameObject _confirmAddWindow;
    [SerializeField]
    GameObject _confirmDeletionWindow;
    [SerializeField]
    GameObject _notifyEditErrorWindow;
    int _currLine;
    int currLine
    {
        get => _currLine;
        set
        {
            _currLine = value; 
            _progressSlider.SetValueWithoutNotify(value); // Do not set value directly, otherwise triggering a cascade of PlaySceneAtLine
        }
    }
    int _endLine;
    int endLine
    {
        get => _endLine;
        set
        {
            _endLine = value; 
        }
    }
    float _touchDuration;
    Touch _touch;

    // All the lines that belong to the selected role
    List<int> _roleLines;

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
        {"servant", AzureSpeechEnums.ShortNames.en_GB_RyanNeural},
    };
    // Start is called before the first frame update
    void Start()
    {
        currLine = 0;
        _play = true;
        _playButtonText.text = "Pause";
        _listenMode = false;
        _listenModeButtonText.text = "Listen Mode";
        RestartScene();
        _progressSlider.wholeNumbers = true;
        BuildRoleLines();
        ExitEditMode();
    }

    /// <summary>
    /// Build the list of lines belonging to the selected role
    /// </summary>
    void BuildRoleLines()
    {
        _roleLines = new List<int>();
        var lineInd = 0;
        foreach (var line in PersistentData.Instance.Scene.scripts)
        {
            var realRole = ProcessLine(line.role);
            realRole = ResolveRoleName(realRole);
            var selectedRole = ResolveRoleName(PersistentData.Instance.SelectedRole);
            if (realRole == "none" || selectedRole == realRole)
            {
                _roleLines.Add(lineInd);
            }
            lineInd++;
        }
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
            endLine = PersistentData.Instance.Scene.scripts.Count;
            StartCoroutine(DoStartScript(PersistentData.Instance.Scene));
        }
        _play = !_play;
        _playButtonText.text = _play? "Pause" : "Play";
    }

    public void ToggleListenMode()
    {
        _listenMode = !_listenMode;
        _listenModeButtonText.text = _listenMode? "Interact Mode" : "Listen Mode";
    }

    string RemoveStageDirections(string line)
    {
        return Regex.Replace(line, @"\([^)]*\)", " ");;
    }
    string ReplaceHardPronunciations(string line)
    {
        return Regex.Replace(line, @"ma'am", "mam", RegexOptions.IgnoreCase);;
    }

    /// <summary>
    /// Find the nearest next value in vals, starting from currVal.
    /// If no such value is found (i.e. currVal is larger than all vals),
    ///     then clip against (return) the largest val in vals
    /// </summary>
    /// <param name="currVal"></param>
    /// <param name="vals">Sorted ascending</param>
    /// <returns></returns>
    static int FindNextNearest(int currVal, IEnumerable<int> vals)
    {
        if (vals.Count() == 0)
        {
            return currVal;
        }
        /// TODO: binary search?
        foreach (var v in vals)
        {
            if (v > currVal)
            {
                return v;
            }
        }

        // If not found, clip against the largest in vals
        return vals.Last();
    }
    /// <summary>
    /// Find the nearest previous value in vals, starting from currVal.
    /// If no such value is found (i.e. currVal is smaller than all vals),
    ///     then clip against (return) the smallest val in vals
    /// </summary>
    /// <param name="currVal"></param>
    /// <param name="vals">Sorted ascending</param>
    /// <returns></returns>
    static int FindPrevNearest(int currVal, IEnumerable<int> vals)
    {
        if (vals.Count() == 0)
        {
            return currVal;
        }
        /// TODO: binary search?
        foreach (var v in vals.Reverse())
        {
            if (v < currVal)
            {
                return v;
            }
        }

        // If not found, clip against the largest in vals
        return vals.First();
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
        if (currLine < PersistentData.Instance.Scene.scripts.Count)
        {
            currLine += 1;
        }
        PlaySceneAtLine(currLine);
    }
    public void PrevLine()
    {
        if (currLine > 0)
        {
            currLine -= 1;
        }
        PlaySceneAtLine(currLine);
    }

    public void NextRoleLine()
    {
        currLine = FindNextNearest(currLine, _roleLines);
        PlaySceneAtLine(currLine);
    }
    public void PrevRoleLine()
    {
        currLine = FindPrevNearest(currLine, _roleLines);
        PlaySceneAtLine(currLine);
    }
    public void RestartScene()
    {
        currLine = 0;
        _titleText.text = $"A{PersistentData.Instance.Scene.actNum}S{PersistentData.Instance.Scene.sceneNum}: {PersistentData.Instance.Scene.synopsis}";
        _selectedRoleText.text = $"Selected Role: {PersistentData.Instance.SelectedRole}";
        _progressSlider.minValue = 0;
        _progressSlider.maxValue = PersistentData.Instance.Scene.scripts.Count - 1;
        PlaySceneAtLine(currLine);
    }

    public void PlaySceneAtLine(float line)
    {
        var lineInt = (int)line;
        if (PersistentData.Instance.Scene == null)
        {
            return;
        }
        if (lineInt < 0 || lineInt >= PersistentData.Instance.Scene.scripts.Count)
        {
            return;
        }
        StopPlaying();
        currLine = lineInt;
        if (_play)
        {
            endLine = PersistentData.Instance.Scene.scripts.Count;
        }
        else
        {
            endLine = currLine + 1;
        }
        StartCoroutine(DoStartScript(PersistentData.Instance.Scene));
    }

    string ResolveRoleName(string name)
    {
        return RoleNameResolver.ResolveRoleName(name);
    }

    IEnumerator DoStartScript(Scene scene)
    {
        Debug.Log($"{currLine} , {endLine}");
        while (currLine < endLine)
        {
            var line = scene.scripts[currLine];
            var voiceDialogue = ProcessLine(line.dialogue);
            var realRole = ProcessLine(line.role);
            realRole = ResolveRoleName(realRole);
            var voice = _voices[realRole];
            // Debug.Log(role + ": " + line);

            // Display line
            if (!_listenMode && realRole == ResolveRoleName(PersistentData.Instance.SelectedRole))
            {
                _lineText.text = $"{line.role}: (Long hold to reveal)";
            }
            else
            {
                _lineText.text = $"{line.role} {line.stageDirectionPreLine}: {line.dialogue}";
            }

            // Voice line
            if (realRole != "none" && realRole == ResolveRoleName(PersistentData.Instance.SelectedRole))
            {
                if (_listenMode)
                {
                    yield return new WaitForSeconds(3);
                }
                else
                {
                    yield return _stt.WaitForInput();
                }
            }
            else
            {
                yield return _tts.GetAudio(voiceDialogue, voice);
            }
            currLine++;
        }
    }

    void RevealSelectedRoleLine()
    {
        var line = PersistentData.Instance.Scene.scripts[currLine];
        var realRole = ProcessLine(line.role);
        // Display line
        _lineText.text = $"{line.role} {line.stageDirectionPreLine}: {line.dialogue}";

    }
    void ConcealSelectedRoleLine()
    {
        var line = PersistentData.Instance.Scene.scripts[currLine];
        var realRole = ProcessLine(line.role);
        realRole = ResolveRoleName(realRole);
        // Display line
        if (realRole != "none" && !_listenMode && realRole == ResolveRoleName(PersistentData.Instance.SelectedRole))
        {
            _lineText.text = $"{line.role}: (Long hold to reveal)";
        }
        else
        {
            _lineText.text = $"{line.role} {line.stageDirectionPreLine}: {line.dialogue}";
        }
    }

    public void StartEditLine()
    {
        EnterEditMode();
        var inputField = _editArea.transform.Find("EditInputField").GetComponent<TMP_InputField>();
        inputField.gameObject.SetActive(true);
        var line = PersistentData.Instance.Scene.scripts[currLine];
        inputField.SetTextWithoutNotify($"{line.role} {line.stageDirectionPreLine}: {line.dialogue}");
    }
    public void EndEditLine()
    {
        _confirmEditWindow.SetActive(true);
    }
    public void ConfirmEndEditLine()
    {
        var inputField = _editArea.transform.Find("EditInputField").GetComponent<TMP_InputField>();
        (var newRole, var newStageDirection, var newDialogue) = Scene.ParseLine(inputField.text.Replace(Environment.NewLine, " "));
        newRole = newRole.Trim();
        if (newRole == "" || !RoleNameResolver.ContainName(newRole))
        {
            var realName =  RoleNameResolver.ResolveRoleName(newRole);
            if (!PersistentData.Instance.Scene.characters.Contains(realName))
            {
                _confirmEditWindow.SetActive(false);
                _notifyEditErrorWindow.SetActive(true);
                return;
            }
        }
        PersistentData.Instance.Scene.scripts[currLine] = new Line{role = newRole, dialogue = newDialogue, stageDirectionPreLine = newStageDirection};
        SaveScene();
        ExitEditMode();
    }
    public void ExitEditMode()
    {
        _confirmEditWindow.SetActive(false);
        _confirmAddWindow.SetActive(false);
        _confirmDeletionWindow.SetActive(false);
        _notifyEditErrorWindow.SetActive(false);
        _editArea.SetActive(false);
        _displayArea.SetActive(true);
        PlaySceneAtLine(currLine);
    }
    public void EnterEditMode()
    {
        StopPlaying();
        if (_play)
        {
            TogglePlay();
        }
        _editArea.SetActive(true);
        _displayArea.SetActive(false);
    }
    public void ExitConfirmEditWindow()
    {
        _confirmEditWindow.SetActive(false);
    }

    public void StartAddLine()
    {
        EnterEditMode();
        var inputField = _editArea.transform.Find("AddInputField").GetComponent<TMP_InputField>();
        inputField.gameObject.SetActive(true);
        inputField.SetTextWithoutNotify("");
    }
    public void EndAddLine()
    {
        _confirmAddWindow.SetActive(true);
    }
    public void ConfirmEndAddLine()
    {
        var inputField = _editArea.transform.Find("AddInputField").GetComponent<TMP_InputField>();
        (var newRole, var newStageDirection, var newDialogue) = Scene.ParseLine(inputField.text.Replace(Environment.NewLine, " "));
        newRole = newRole.Trim();
        if (newRole == "" || !RoleNameResolver.ContainName(newRole))
        {
            var realName =  RoleNameResolver.ResolveRoleName(newRole);
            if (!PersistentData.Instance.Scene.characters.Contains(realName))
            {
                _confirmAddWindow.SetActive(false);
                _notifyEditErrorWindow.SetActive(true);
                return;
            }
        }
        PersistentData.Instance.Scene.scripts.Insert(currLine, new Line{role = newRole, dialogue = newDialogue, stageDirectionPreLine = newStageDirection});
        SaveScene();
        ExitEditMode();
    }
    public void ExitConfirmAddWindow()
    {
        _confirmAddWindow.SetActive(false);
    }

    public void DeleteLine()
    {
        _confirmDeletionWindow.SetActive(true);
    }
    public void ConfirmDeleteLine()
    {
        PersistentData.Instance.Scene.scripts.RemoveAt(currLine);
        SaveScene();
        ExitEditMode();
    }
    public void ExitConfirmDeleteWindow()
    {
        _confirmDeletionWindow.SetActive(false);
    }

    public void ExitNotifyEditErrorWindow()
    {
        _notifyEditErrorWindow.SetActive(false);
    }

    public void SaveScene()
    {
        if (PersistentData.Instance.Scene == null)
        {
            return;
        }
        PersistentData.Instance.Scene.Write();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.touchCount > 0)
        {
            _touch = Input.GetTouch(0);

            if (_touch.phase == TouchPhase.Began)
            {
                _touchDuration = 0;
                if (_touch.tapCount == 2)
                {
                    NextLine();
                }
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
