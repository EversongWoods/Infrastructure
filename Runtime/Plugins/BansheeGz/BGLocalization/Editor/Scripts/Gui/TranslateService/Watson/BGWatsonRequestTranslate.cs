/*
<copyright file="BGWatsonRequestTranslate.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGWatsonRequestTranslate : BGHttpRequests
    {
        // private const string TranslateUrl = BGTranslationServiceWatson.BaseUrl + "translate";

        public BGWatsonRequestTranslate()
        {
            RequestModelPostProcess = model =>
            {
                model.AddHeader("Content-Type", "application/json");
            };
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
                    Body = JsonUtility.ToJson(new JsonRequest
                    {
                        text = new[] { text },
                        source = request.SourceLanguage,
                        target = request.GetDestination(id)
                    })
                };
                parameters.Add(parameter);
            });

            var settings = BGSettingsLocalization.Model;

            Send(settings.WatsonTranslatorUrl + "/v3/translate?version=2018-05-01", "apikey", settings.WatsonTranslatorPassword, parameters, () =>
            {
                foreach (var parameter in parameters)
                    if (parameter.ResponseCode != 200) request.AddError(parameter.Id, parameter.ResponseCode, parameter.Response);
                    else
                    {
                        var response = JsonUtility.FromJson<JsonResponse>(parameter.Response);
                        var result = "";
                        if (response != null && response.translations != null && response.translations.Length > 0) result = response.translations[0].translation;
                        request.AddResult(parameter.Id, result);
                    }

                onComplete();
            });
        }

        [Serializable]
        private class JsonRequest
        {
            public string[] text;
            public string source;
            public string target;
        }

        [Serializable]
        private class JsonResponse
        {
            public JsonResponseItem[] translations;
        }

        [Serializable]
        private class JsonResponseItem
        {
            public string translation;
        }
    }
}