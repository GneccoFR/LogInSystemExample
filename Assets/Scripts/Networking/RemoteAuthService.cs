using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using Extensions;
using UnityEngine;
using UnityEngine.Networking;

namespace Networking
{
    public class RemoteAuthService
    {
        private string baseUrl = "http://127.0.0.1:8000";
        private string accessToken;

        public async Task<bool> Register(string username, string email, string password)
        {
            WWWForm form = new WWWForm();
            form.AddField("username", username);
            form.AddField("email", email);
            form.AddField("password", password);

            using (var req = UnityWebRequest.Post($"{baseUrl}/register", form))
            {
                await req.SendWebRequestAsync();

                if (req.result == UnityWebRequest.Result.Success)
                {
                    Debug.Log("Registered successfully!");
                    return true;
                }
                else
                {
                    Debug.LogError($"Register failed: {req.error} - {req.downloadHandler.text}");
                    return false;
                }
            }
        }

        public async UniTask<bool> Login(string usernameOrEmail, string password)
        {
            WWWForm form = new WWWForm();
            form.AddField("username", usernameOrEmail);
            form.AddField("password", password);

            using (var req = UnityWebRequest.Post($"{baseUrl}/login", form))
            {
                //var op = req.SendWebRequest();
                await req.SendWebRequestAsync();

                if (req.result == UnityWebRequest.Result.Success)
                {
                    var json = req.downloadHandler.text;
                    var wrapper = JsonUtility.FromJson<TokenWrapper>(json);
                    accessToken = wrapper.access_token;
                    Debug.Log("Login successful, token: " + accessToken);
                    return true;
                }
                else
                {
                    Debug.LogError($"Login failed: {req.error} - {req.downloadHandler.text}");
                    return false;
                }
            }
        }

        [System.Serializable]
        private class TokenWrapper
        {
            public string access_token;
            public string token_type;
        }
    }
}
