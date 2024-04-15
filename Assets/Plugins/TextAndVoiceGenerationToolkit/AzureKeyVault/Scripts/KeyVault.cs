using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using UnityEngine;

namespace TheAshBot.Assets.TextAndVoiceGenerationToolkit.AzureKeyVault.Core
{
    public class KeyVault
    {
        public string clientId;

        public string clientSecret;

        public string tenantId;

        public string vaultName;

        public string secretName;

        private string accessToken;

        private async Task GetAccsessToken()
        {
            string requestUri = "https://login.microsoftonline.com/" + tenantId + "/oauth2/token";
            Dictionary<string, string> dictionary = new Dictionary<string, string>();
            dictionary["grant_type"] = "client_credentials";
            dictionary["client_id"] = clientId;
            dictionary["client_secret"] = clientSecret;
            dictionary["resource"] = "https://vault.azure.net";
            using HttpClient httpClient = new HttpClient();
            HttpResponseMessage response = await httpClient.PostAsync(requestUri, new FormUrlEncodedContent(dictionary));
            string json = await response.Content.ReadAsStringAsync();
            if (response.IsSuccessStatusCode)
            {
                AccsessToken accsessToken = JsonUtility.FromJson<AccsessToken>(json);
                accessToken = accsessToken.access_token;
            }
            else
            {
                Debug.Log("AZURE KEY VAULT ERROR. please contact me about this error by going to theashbot.com and sending me an email thank you.\n\n" + await response.Content.ReadAsStringAsync() + "\n\n" + response.ReasonPhrase);
            }
        }

        public async Task<string> GetSecret()
        {
            await GetAccsessToken();
            string requestUri = string.Concat("https://" + vaultName + ".vault.azure.net/", "/secrets/", secretName, "?api-version=2016-10-01");
            Debug.Log("GetSecret: Request_URI!!!! " + requestUri);
            using HttpClient httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + accessToken);
            HttpResponseMessage response = await httpClient.GetAsync(requestUri);
            if (response.IsSuccessStatusCode)
            {
                return JsonUtility.FromJson<SecretResponse>(await response.Content.ReadAsStringAsync()).value;
            }

            Debug.Log("AZURE KEY VAULT ERROR. please contact me about this error by going to theashbot.com and sending me an email thank you.\n\n" + await response.Content.ReadAsStringAsync() + "\n\n" + response.ReasonPhrase);
            return "";
        }

        public async Task SetSecret(string value)
        {
            await GetAccsessToken();
            string requestUri = string.Concat("https://" + vaultName + ".vault.azure.net/", "secrets/", secretName, "/?api-version=7.3");
            Debug.Log("SetSecret: Request_URI!!!! " + requestUri);
            new Dictionary<string, string>()["value"] = value;
            using HttpClient httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + accessToken);
            HttpContent httpContent = new StringContent("{\"value\": \"" + value + "\"}");
            httpContent.Headers.ContentType = MediaTypeHeaderValue.Parse("application/json");
            HttpResponseMessage response = await httpClient.PutAsync(requestUri, httpContent);
            if (response.IsSuccessStatusCode)
            {
                Debug.Log("Sucses");
            }
            else
            {
                Debug.Log("AZURE KEY VAULT ERROR. please contact me about this error by going to theashbot.com and sending me an email thank you.\n\n" + await response.Content.ReadAsStringAsync() + "\n\n" + response.ReasonPhrase);
            }
        }
    }
}