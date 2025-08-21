using System;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGOllamaRequestCheckConnection : BGOllamaRequestA
    {
        public const string RequestText = "Do you read me? Answer yes or no.";
        private bool running;

        public bool Running => running;

        public void GetAnswer(Action<string> action)
        {
            if (running) return;
            var settings = BGSettingsLocalization.Model;
            var requestModel = new RequestModel(settings.OllamaUrl + "/generate")
            {
                method = RequestModel.RequestModelMethod.Post,
                body = GetRequestBody()
            };
            requestModel.AddHeader("Content-Type", "application/json");
            Send(requestModel,
                (message, isError) =>
                {
                    running = false;
                    if (!isError)
                    {
                        var json = JsonUtility.FromJson<Response>(message);
                        action(json.response);
                    }
                    else action("Error: " + error);
                });
            running = true;
        }

        private string GetRequestBody()
        {
            var jsonRequest = BaseRequest();
            jsonRequest.Add("prompt", RequestText);
            return jsonRequest.ToString();
        }


        [Serializable]
        private class Response
        {
            public string response;
        }
    }
}