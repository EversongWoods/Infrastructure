using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGOllamaRequestTranslate : BGHttpRequests
    {
                // private const string TranslateUrl = BGTranslationServiceWatson.BaseUrl + "translate";

        public BGOllamaRequestTranslate()
        {
            RequestModelPostProcess = model => model.AddHeader("Content-Type", "application/json");
        }

        public void Request(BGTranslationServiceA.TranslateRequest request, Action onComplete)
        {
            if (InProgress) return;

            var parameters = new List<RequestParamsA>();
            request.ForEachText((id, text) =>
            {
                var parameter = new RequestParamsBody()
                {
                    Id = id,
                    Body = GetRequestBody(request.SourceLanguage, request.GetDestination(id), text)
                };
                parameters.Add(parameter);
            });

            var settings = BGSettingsLocalization.Model;

            Send(settings.OllamaUrl + "/generate", parameters, () =>
            {
                foreach (var parameter in parameters)
                    if (parameter.ResponseCode != 200) request.AddError(parameter.Id, parameter.ResponseCode, parameter.Response);
                    else
                    {
                        request.AddResult(parameter.Id, JsonUtility.FromJson<JsonResponse>(parameter.Response).response);
                        /*
                        var response = JsonUtility.FromJson<JsonResponse>(parameter.Response);
                        var result = "";
                        if (response != null && response.response != null) result = JsonUtility.FromJson<TranslationResponse>(response.response).translation;
                        request.AddResult(parameter.Id, result);
                    */
                    }

                onComplete();
            });
        }
        
        private string GetRequestBody(string source, string target, string text)
        {
            var jsonRequest = BGOllamaRequestA.BaseRequest(true);
            // jsonRequest.Add("prompt", $"[INST]Translate the following text from {source} to {target}[/INST] {text}");
            jsonRequest.Add("prompt", $"[INST]Translate the following text from {source} to {target} without any additional comments, details or symbols[/INST] {text}");
            /*
            //this seems like unnecessary complication
            var formatJson = BGOllamaRequestA.AddObject(jsonRequest, "format");
            formatJson.Add("type", "object");
            var propsJson = BGOllamaRequestA.AddObject(formatJson, "properties");
            var tranlslationJson = BGOllamaRequestA.AddObject(propsJson, "translation");
            tranlslationJson.Add("type", "string");
            */
            return jsonRequest.ToString();
        }


        [Serializable]
        private class JsonResponse
        {
            public string response;
        }
        [Serializable]
        private class TranslationResponse
        {
            public string translation;
        }
    }
}