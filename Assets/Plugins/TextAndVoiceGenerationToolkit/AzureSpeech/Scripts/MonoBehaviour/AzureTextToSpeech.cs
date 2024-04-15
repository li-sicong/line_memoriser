using System;
using System.Threading.Tasks;

using UnityEditor;

using UnityEngine;

using TheAshBot.Assets.TextAndVoiceGenerationToolkit.AzureSpeech.Core;
using TheAshBot.Assets.TextAndVoiceGenerationToolkit.AzureSpeech.ScriptableObjects;
using TheAshBot.Assets.TextAndVoiceGenerationToolkit.AzureKeyVault.MonoBehaviours;
using NUnit.Framework.Constraints;

namespace TheAshBot.Assets.TextAndVoiceGenerationToolkit.AzureSpeech.MonoBehaviours
{
    public class AzureTextToSpeech : MonoBehaviour
    {


        #region variables

        [SerializeField] public AzureSpeechDefaultSO defaultValues;

        [Space(5)]

        [TextArea(1, 10)]
        [SerializeField] public string input = "enter what you want the AI to say here.";

        [SerializeField] public AzureSpeechEnums.languages language = AzureSpeechEnums.languages.en_US;

        public AzureSpeechEnums.ShortNames shortName = AzureSpeechEnums.ShortNames.en_US_AIGenerate1Neural;

        public AzureSpeechEnums.LocalNames localName = AzureSpeechEnums.LocalNames.AIGenerate1;

        public AzureSpeechEnums.DisplayNames displayName = AzureSpeechEnums.DisplayNames.AIGenerate1;


        [HideInInspector] public AudioClip audioClip;


        private void OnValidate()
        {
#if UNITY_EDITOR
            if (defaultValues == null)
            {
                string[] strings = AssetDatabase.FindAssets("Azure Speech Default Values t:AzureSpeechDefaultSO");
                string path = AssetDatabase.GUIDToAssetPath(strings[0]);
                defaultValues = AssetDatabase.LoadAssetAtPath<AzureSpeechDefaultSO>(path);
            }
#endif
            if (language == default && defaultValues != null)
            {
                language = defaultValues.language;
            }
        }

        #endregion
        public async Task<AudioClip> CallAzure()
        {
            return await CallAzure(input, shortName);
        }
        public async Task<AudioClip> CallAzure(string text)
        {
            return await CallAzure(text, shortName);
        }

        public async Task<AudioClip> CallAzure(string text, AzureSpeechEnums.ShortNames providedShortName)
        {

            string subscriptionKey;
#if UNITY_EDITOR
            string[] strings = AssetDatabase.FindAssets("Azure Speech Key t:AzureSpeechKeysSO");
            string path = AssetDatabase.GUIDToAssetPath(strings[0]);
            AzureSpeechKeysSO key = AssetDatabase.LoadAssetAtPath<AzureSpeechKeysSO>(path);
            subscriptionKey = key.subscriptionKey;
#else
            // subscriptionKey = await GameObject.Find("AzureSpeech_Key_Vualt_Manager").GetComponent<KeyVualtManager>().keyVault.GetSecret();
            subscriptionKey = "cd239a2251764d9e939c0aef4fb92f4c";
#endif

            TextToSpeech textToSpeech = new TextToSpeech(language, defaultValues.region, subscriptionKey);
            audioClip = await textToSpeech.CallAzure(text, (AzureSpeechEnums.ShortNames)providedShortName);
            return audioClip;
        }

    }
}
