/*
<copyright file="BGYandexRequestGetLanguages.cs" company="Origine">
    Copyright (c) 2018-2025 All Rights Reserved
</copyright>
*/

using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGYandexRequestGetLanguages : BGHttpRequest
    {
        private const string LanguagesUrl = BGTranslationServiceYandex.BaseUrl + "languages";

        private static readonly List<BGTranslationServiceA.Language> languages = new List<BGTranslationServiceA.Language>();

        public List<BGTranslationServiceA.Language> Languages
        {
            get
            {
                if (languages.Count == 0)
                {
                    var settings = BGSettingsLocalization.Model;
                    var req = new RequestModel(LanguagesUrl);
                    req.AddHeader("Authorization", "Api-Key " + settings.YandexAPIKey);
                    Send(req, (message, isError) =>
                    {
                        if (isError)
                        {
                            Debug.Log("error:" + error);
//                            BGEditorUtility.ShowError("Error while retrieving languages: see log for more details");
                            return;
                        }

                        var json = JSON.Parse(message);
                        var langs = json["languages"];
                        if (langs != null && langs is JSONArray array)
                        {
                            foreach (var node in array.Children) languages.Add(new BGTranslationServiceA.Language(node["code"], node["name"]));
                        }
                    });
                }

                return languages;
            }
        }
    }
}