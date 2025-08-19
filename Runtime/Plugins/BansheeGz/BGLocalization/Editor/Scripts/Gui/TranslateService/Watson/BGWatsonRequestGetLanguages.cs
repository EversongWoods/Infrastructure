/*
<copyright file="BGWatsonRequestGetLanguages.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGWatsonRequestGetLanguages : BGHttpRequest
    {
        private static readonly List<BGTranslationServiceA.Language> languages = new List<BGTranslationServiceA.Language>();

        public List<BGTranslationServiceA.Language> Languages
        {
            get
            {
                if (languages.Count == 0)
                {
                    var settings = BGSettingsLocalization.Model;
                    var requestModel = new RequestModel(settings.WatsonTranslatorUrl + "/v3/languages?version=2018-05-01")
                    {
                        User = "apikey",
                        Password = settings.WatsonTranslatorPassword,
                        method = RequestModel.RequestModelMethod.Get
                    };
                    Send(requestModel,
                        (message, isError) =>
                        {
                            if (isError)
                            {
                                Debug.Log("error:" + error);
                                BGEditorUtility.Exit("Error while retrieving languages: see log for more details");
                            }

                            var json = JsonUtility.FromJson<LanguagesResponse>(message);
                            foreach (var language in json.languages) languages.Add(new BGTranslationServiceA.Language(language.language, language.language_name));
                        });
                }

                return languages;
            }
        }


        [Serializable]
        private class LanguagesResponse
        {
            public List<LanguageItem> languages = new List<LanguageItem>();
        }

        [Serializable]
        private class LanguageItem
        {
#pragma warning disable 0649
            public string language;
            public string language_name;
#pragma warning restore 0649
        }
    }
}