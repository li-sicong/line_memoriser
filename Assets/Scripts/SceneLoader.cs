using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public SceneHeader header;
    string _selectedRole;
    // Start is called before the first frame update
    void Start()
    {
        _selectedRole = "Zhou Ping";
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void DisplaySceneLoader()
    {

    }
    public void LoadScene()
    {
        var scene = new Scene();
        scene.Parse(header.fileContent);
        PersistentData.Instance.Scene = scene;
        SceneManager.LoadScene("Main");
    }
}
