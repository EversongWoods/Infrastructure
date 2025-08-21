using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGOllamaRequestUnloadModel : BGOllamaRequestA
    {
        public void Unload(Action done)
        {
            var settings = BGSettingsLocalization.Model;
            if (string.IsNullOrEmpty(settings.OllamaUrl)) throw new Exception("Ollama server URL is not set");
            if (string.IsNullOrEmpty(settings.OllamaModel)) throw new Exception("Ollama model is not set");
            var requestModel = new RequestModel(settings.OllamaUrl + "/generate")
            {
                method = RequestModel.RequestModelMethod.Post,
                body = GetRequestBody()
            };
            requestModel.AddHeader("Content-Type", "application/json");

            Send(requestModel,
                (message, isError) =>
                {
                    if (isError)
                    {
                        Debug.Log("error:" + error);
                        BGEditorUtility.Exit("Error while unloading model: see the log for more details");
                    }
                    else done();
                });
        }
        
        private string GetRequestBody()
        {
            var jsonRequest = BaseRequest();
            // no prompt and keep_alive=0
            // https://github.com/ollama/ollama/blob/main/docs/api.md#unload-a-model
            jsonRequest["keep_alive"].AsInt = 0;
            jsonRequest.Remove("stream");
            return jsonRequest.ToString();
        }
    }
}