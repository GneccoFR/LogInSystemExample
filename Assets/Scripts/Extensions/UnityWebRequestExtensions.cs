using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace Extensions
{
    public static class UnityWebRequestExtensions
    {
        public static Task<UnityWebRequest> SendWebRequestAsync(this UnityWebRequest request)
        {
            try
            {
                var tcs = new TaskCompletionSource<UnityWebRequest>();
                var operation = request.SendWebRequest();
                Debug.Log("Operation progress: " + operation.progress);
                Debug.Log("Operation.webRequest.downloadHandler" + operation.webRequest.downloadHandler.text);

                operation.completed += _ => { tcs.TrySetResult(request); };

                return tcs.Task;

            }
            catch (Exception ex)
            {
                Debug.LogError($"Exception during web request: {ex.Message}");
                return null;
            }
            
        }
    }
}
