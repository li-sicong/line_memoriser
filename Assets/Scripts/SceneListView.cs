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

    SceneHeader _selectedScene;
    // Start is called before the first frame update
    void Start()
    {
        // var scriptFolderPath = Path.Combine(Application.streamingAssetsPath, "scripts");
        // Get all files in the directory
        // string[] files = Directory.GetFiles(scriptFolderPath);

        // Load all TextAssets from the specified path
        TextAsset[] textFiles = Resources.LoadAll<TextAsset>("scripts");
        foreach (var file in textFiles)
        {
            // Process each file. (Replace this with your own logic.)
            SceneHeader header = new SceneHeader();
            header.Parse(file);
            GameObject item = Instantiate(sceneItemPrefab);
            item.GetComponentInChildren<TextMeshProUGUI>().text = $"A{header.actNum}S{header.sceneNum}";
            // item.GetComponentInChildren<SceneLoader>().header = header;
            item.GetComponentInChildren<Button>().onClick.AddListener(() => SelectScene(header)); 
            item.transform.SetParent(sceneListContent, false);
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
        var characters = new List<string>();
        foreach (var item in header.characters)
        {
            characters.Add(item);
        }
        characters.Add("None");
        _sceneLoaderController.SetCharacters(characters);
        _sceneLoaderController.gameObject.SetActive(true);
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
        PersistentData.Instance.SelectedRole = _sceneLoaderController.SelectedRole();
        SceneManager.LoadScene("Main");
    }

}
