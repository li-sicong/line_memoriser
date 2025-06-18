using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneHeader
{
    public string actNum;
    public string sceneNum;
    public string synopsis;
    public List<string> characters;
    public TextAsset initialFileContent;
    /// <summary>
    /// Parse scene header from a file
    /// </summary>
    /// <param name="filePath"></param>
    public void Parse(string filePath)
    {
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
    /// <summary>
    /// Parse scene header from a file
    /// </summary>
    /// <param name="filePath"></param>
    public void Parse(TextAsset fileContent)
    {
        initialFileContent = fileContent;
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
            characters = parts[1].Trim().Split(",").ToList();
            characters = Enumerable.Select(characters, (character) => RoleNameResolver.ResolveRoleName(character) ).ToList();

            line = reader.ReadLine();
            Debug.Assert(line == "=====");
        }

    }

}

public class SceneListView : MonoBehaviour
{
    [SerializeField]
    GameObject sceneItemPrefab;
    [SerializeField]
    Transform sceneListContent;
    [SerializeField]
    SceneLoaderWindowController _sceneLoaderController;
    [SerializeField]
    TMP_Dropdown _roleDropdown;

    SceneHeader _selectedScene;
    struct SceneOverviewInfo
    {
        public GameObject sceneItem;
        public HashSet<string> characters;
    }
    List<SceneOverviewInfo> _sceneOverviewInfos;


    // Start is called before the first frame update
    void Start()
    {
        // var scriptFolderPath = Path.Combine(Application.streamingAssetsPath, "scripts");
        // Get all files in the directory
        // string[] files = Directory.GetFiles(scriptFolderPath);

        // Load all TextAssets from the specified path
        _sceneOverviewInfos = new List<SceneOverviewInfo>();
        var allRoles = new HashSet<string>();
        TextAsset[] textFiles = Resources.LoadAll<TextAsset>("scripts");
        foreach (var file in textFiles)
        {
            // Process each file. (Replace this with your own logic.)
            SceneHeader header = new SceneHeader();
            header.Parse(file);
            GameObject item = Instantiate(sceneItemPrefab);
            item.GetComponentInChildren<TextMeshProUGUI>().text = $"A{header.actNum}S{header.sceneNum}";
            var characters = new HashSet<string>(header.characters);
            _sceneOverviewInfos.Add(new SceneOverviewInfo { characters = characters, sceneItem = item });
            allRoles.AddRange(characters);
            // item.GetComponentInChildren<SceneLoader>().header = header;
            item.GetComponentInChildren<Button>().onClick.AddListener(() => SelectScene(header)); 
            item.transform.SetParent(sceneListContent, false);
        }
        // var roleOptions = new List<string>{
        //     "None",
        //     "Zhou Puyuan",
        //     "Zhou Fanyi",
        //     "Zhou Ping",
        //     "Zhou Chong",
        //     "Lu Gui",
        //     "Lu Shiping",
        //     "Lu Dahai",
        //     "Lu Sifeng",
        //     "Servant",
        // };
        var roleOptions = allRoles.ToList();
        roleOptions.Insert(0, "None");
        
        _roleDropdown.ClearOptions();
        _roleDropdown.AddOptions(roleOptions);
        if (PersistentData.Instance.SelectedRole != "")
        {
            _roleDropdown.value = _roleDropdown.options.FindIndex((i) => i.text.Equals(PersistentData.Instance.SelectedRole));
        }
        BackToSceneList();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void BackToSceneList()
    {
        _sceneLoaderController.gameObject.SetActive(false);
    }

    public void SelectScene(SceneHeader header)
    {
        _selectedScene = header;
        _sceneLoaderController.SetSceneName($"Act {header.actNum}, Scene {header.sceneNum}");
        _sceneLoaderController.SetSynopsis(header.synopsis);
        if (PersistentData.Instance.SelectedRole == null || PersistentData.Instance.SelectedRole == "")
        {
            PersistentData.Instance.SelectedRole = "None";
        }
        _sceneLoaderController.SetSelectedRole(PersistentData.Instance.SelectedRole);
        _sceneLoaderController.gameObject.SetActive(true);
    }

    static Tuple<List<SceneOverviewInfo>, List<SceneOverviewInfo>> FindScenesThatContainRole(string role, List<SceneOverviewInfo> scenes)
    {
        if (role == "None")
        {
            return Tuple.Create(scenes, new List<SceneOverviewInfo>()); 
        }
        role = RoleNameResolver.ResolveRoleName(role);
        var scenesWithRole = new List<SceneOverviewInfo>();
        var scenesWithoutRole = new List<SceneOverviewInfo>();
        foreach (var scene in scenes)
        {
            if (scene.characters.Contains(role))
            {
                scenesWithRole.Add(scene);
            }
            else
            {
                scenesWithoutRole.Add(scene);
            }
        }

        return Tuple.Create(scenesWithRole, scenesWithoutRole);
    }

    public void SelectRole(int optionInd)
    {
        PersistentData.Instance.SelectedRole = _roleDropdown.options[optionInd].text.Trim();
        
        // Update the scene list based on the selected role
        (var scenesWithRole, var scenesWithoutRole) = FindScenesThatContainRole(PersistentData.Instance.SelectedRole, _sceneOverviewInfos);
        foreach (var scene in scenesWithRole)
        {
            scene.sceneItem.GetComponentInChildren<Button>().interactable = true; 
        }
        foreach (var scene in scenesWithoutRole)
        {
            scene.sceneItem.GetComponentInChildren<Button>().interactable = false; 
        }
    }

    public void LoadScene()
    {
        var scene = new Scene();
        string folderPath = Path.Combine(Application.persistentDataPath, "LatestScripts");
        string filePath = Path.Combine(folderPath, _selectedScene.initialFileContent.name + ".txt");
        Debug.Log($"Trying to load latest script: {filePath}");
        if (File.Exists(filePath))
        {
            Debug.Log($"Loading latest script: {filePath}");
            string contents = File.ReadAllText(filePath);
            scene.ParseContents(contents);
        }
        else
        {
            Debug.Log($"Loading initial script: {_selectedScene.initialFileContent.name}");
            scene.ParseContents(_selectedScene.initialFileContent.text);
        }

        PersistentData.Instance.Scene = scene;
        SceneManager.LoadScene("Main");
    }

}
