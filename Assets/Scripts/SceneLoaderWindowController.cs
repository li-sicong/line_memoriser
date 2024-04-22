using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneLoaderWindowController : MonoBehaviour
{
    TextMeshProUGUI _sceneName;
    TextMeshProUGUI _synopsis;
    TextMeshProUGUI _selectedRole;
    void Awake()
    {
        _sceneName = this.transform.Find("SceneName").gameObject.GetComponent<TextMeshProUGUI>();
        _synopsis = this.transform.Find("Synopsis").gameObject.GetComponent<TextMeshProUGUI>();
        _selectedRole = this.transform.Find("SelectedRoleLabel").GetComponent<TextMeshProUGUI>();
    }

    public void SetSceneName(string name)
    {
        _sceneName.text = name;
    }
    public void SetSynopsis(string synopsis)
    {
        _synopsis.text = synopsis;
    }
    public void SetSelectedRole(string role)
    {
        _selectedRole.text = $"Selected role: {role}";
    }


    // Update is called once per frame
    void Update()
    {
        
    }

}
