using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;

public class SceneHeader
{
    public string actNum;
    public string sceneNum;
    public string synopsis;
    public List<string> characters;
    public string filePath;
    public TextAsset fileContent;
    /// <summary>
    /// Parse scene header from a file
    /// </summary>
    /// <param name="filePath"></param>
    public void Parse(string filePath)
    {
        this.filePath = filePath;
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
        this.fileContent = fileContent;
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
            item.GetComponentInChildren<SceneLoader>().header = header;
            item.transform.SetParent(sceneListContent, false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
