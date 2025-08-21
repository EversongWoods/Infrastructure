using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGOllamaRequestGetModels : BGHttpRequest
    {
        public void GetModels(Action<List<string>> action)
        {
            var settings = BGSettingsLocalization.Model;
            if (string.IsNullOrEmpty(settings.OllamaUrl)) throw new Exception("Ollama server URL is not set");
            var requestModel = new RequestModel(settings.OllamaUrl + "/tags")
            {
                method = RequestModel.RequestModelMethod.Get
            };
            Send(requestModel,
                (message, isError) =>
                {
                    if (isError)
                    {
                        Debug.Log("error:" + error);
                        BGEditorUtility.Exit("Error while retrieving available models: see the log for more details");
                    }
                    var json = JsonUtility.FromJson<Response>(message);
                    var models = new List<string>();
                    if (json.models != null) models.AddRange(from model in json.models where !string.IsNullOrEmpty(model.model) select model.model);
                    action(models);
                });
        }

        [Serializable]
        private class Response
        {
            public List<Model> models;
        }

        [Serializable]
        private class Model
        {
            public string model;
        }
    }
}