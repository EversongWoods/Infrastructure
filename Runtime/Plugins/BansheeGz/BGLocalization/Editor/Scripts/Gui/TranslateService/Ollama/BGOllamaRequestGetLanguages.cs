using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public class BGOllamaRequestGetLanguages : BGOllamaRequestA
    {
        private static readonly List<BGTranslationServiceA.Language> languages = new List<BGTranslationServiceA.Language>();
        public List<BGTranslationServiceA.Language> Languages
        {
            get
            {
                if (languages.Count == 0)
                {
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
                            if (isError)
                            {
                                Debug.Log("error:" + error);
                                BGEditorUtility.Exit("Error while retrieving languages: see log for more details");
                            }

                            List<string> jsonLanguages = null;
                            var json = JsonUtility.FromJson<LanguagesResponse>(message);
                            if (json?.response != null) jsonLanguages = JsonUtility.FromJson<Response>(json.response).languages;
                            if (jsonLanguages == null || jsonLanguages.Count == 0) Debug.LogError("No languages in the response: response=" + message);
                            else
                            {
                                foreach (var language in jsonLanguages) languages.Add(new BGTranslationServiceA.Language(language, language));
                            }
                        });
                }

                return languages;
            }
        }

        public static void Reset() => languages.Clear();

        private string GetRequestBody()
        {
            var jsonRequest = BaseRequest();
            jsonRequest.Add("prompt", "List all human languages that you are capable of reading and writing");
            // jsonRequest.Add("prompt", "Which languages do you understand?"); //<-- not working on some LLMs
            var formatJson = AddObject(jsonRequest, "format");
            formatJson.Add("type", "object");
            var propsJson = AddObject(formatJson, "properties");
            var languagesJson = AddObject(propsJson, "languages");
            languagesJson.Add("type", "array");
            var itemsJson = AddObject(languagesJson, "items");
            itemsJson.Add("type", "string");
            return jsonRequest.ToString();
        }

        [Serializable]
        private class LanguagesResponse
        {
            public string response;
        }

        [Serializable]
        private class Response
        {
#pragma warning disable 0649
            public List<string> languages;
#pragma warning restore 0649
        }
    }
}