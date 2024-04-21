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
    TMP_Dropdown _characterDropdown;
    void Awake()
    {
        _sceneName = this.transform.Find("SceneName").gameObject.GetComponent<TextMeshProUGUI>();
        _synopsis = this.transform.Find("Synopsis").gameObject.GetComponent<TextMeshProUGUI>();
        _characterDropdown = this.transform.Find("CharacterDropdown").GetComponent<TMP_Dropdown>();
    }

    public void SetSceneName(string name)
    {
        _sceneName.text = name;
    }
    public void SetSynopsis(string synopsis)
    {
        _synopsis.text = synopsis;
    }
    public void SetCharacters(List<string> characters)
    {
        _characterDropdown.ClearOptions();
        _characterDropdown.AddOptions(characters);
    }

    public string SelectedRole()
    {
        return _characterDropdown.options[_characterDropdown.value].text.Trim();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

}
