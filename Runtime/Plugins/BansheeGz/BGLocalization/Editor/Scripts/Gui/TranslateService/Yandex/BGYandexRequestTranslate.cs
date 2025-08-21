/*
<copyright file="BGYandexRequestTranslate.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGYandexRequestTranslate : BGHttpRequests
    {
        private const string TranslateUrl = BGTranslationServiceYandex.BaseUrl + "translate";

        public BGYandexRequestTranslate()
        {
            RequestModelPostProcess = model =>
            {
                model.AddHeader("Content-Type", "application/json");
                model.AddHeader("Authorization", "Api-Key " + BGSettingsLocalization.Model.YandexAPIKey);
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
                    Body = JsonUtility.ToJson(new YandexRequest
                    {
                        sourceLanguageCode = request.SourceLanguage,
                        targetLanguageCode = request.GetDestination(id),
                        texts = new[] { text }
                    })
                };
                parameters.Add(parameter);
            });

            Send(TranslateUrl, parameters, () =>
            {
                foreach (var parameter in parameters)
                    if (parameter.ResponseCode != 200) request.AddError(parameter.Id, parameter.ResponseCode, parameter.Response);
                    else
                    {
                        var json = JsonUtility.FromJson<YandexResponse>(parameter.Response);
                        if (json != null && json.translations != null && json.translations.Length > 0 && !string.IsNullOrEmpty(json.translations[0].text))
                            request.AddResult(parameter.Id, json.translations[0].text);
                    }

                onComplete();
            });
        }

        [Serializable]
        private class YandexRequest
        {
#pragma warning disable 0649
            public string sourceLanguageCode;
            public string targetLanguageCode;
            public string[] texts;
#pragma warning restore 0649
        }

        [Serializable]
        private class YandexResponse
        {
#pragma warning disable 0649
            public YandexResponseItem[] translations;
#pragma warning restore 0649
        }

        [Serializable]
        private class YandexResponseItem
        {
#pragma warning disable 0649
            public string text;
#pragma warning restore 0649
        }
    }
}