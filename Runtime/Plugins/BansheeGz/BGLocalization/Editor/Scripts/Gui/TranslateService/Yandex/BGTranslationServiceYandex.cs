/*
<copyright file="BGTranslationServiceYandex.cs" company="Origine">
    Copyright (c) 2018-2022 All Rights Reserved
</copyright>
*/

using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Origine.BGDatabase.Editor
{
    public partial class BGTranslationServiceYandex : BGTranslationServiceA
    {
        // public const string BaseUrl = "https://translate.yandex.net/api/v1.5/tr.json/";
        public const string BaseUrl = "https://translate.api.cloud.yandex.net/translate/v2/";

        private readonly BGYandexRequestGetLanguages getLanguages = new BGYandexRequestGetLanguages();
        private readonly BGYandexRequestTranslate translate = new BGYandexRequestTranslate();

        public override string Name => "Yandex";

        public override string ExecutionError => getLanguages.Error ?? translate.Error;

        public override string Error
        {
            get
            {
                var error = base.Error;
                if (error != null) return error;

                var settings = BGSettingsLocalization.Model;
                if (string.IsNullOrEmpty(settings.YandexAPIKey)) return "Yandex API key is not set";

                return null;
            }
        }

        public override string LanguageFieldName => "yandexLanguage";

        public override List<Language> Languages => getLanguages.Languages;

        public override void EntityViewGui()
        {
            var error = Error;
            if (error != null) BGEditorUtility.HelpBox(error, MessageType.Error);
        }

        public override void SettingsViewGui()
        {
            BGEditorUtility.HelpBox("Yandex service is no more recommended, cause they replaced free service and zero setup with paid service and overcomplicated setup", MessageType.Info);
            BGSettingsEditor.TextField(new GUIContent("API Key (*)", "API key must be obtained from Yandex"), BGSettingsLocalization.Model.YandexAPIKey, value =>
            {
                BGSettingsLocalization.Model.YandexAPIKey = value;
            });
            base.SettingsViewGui();
        }

        public override void Translate(TranslateRequest request, Action onComplete)
        {
            if (request.CountText == 0) return;
            translate.Request(request, onComplete);
        }

        public override void EntityViewTitleGui()
        {
            if (!BGEditorUtility.Button("Powered by Yandex.Translate", 200)) return;

            Application.OpenURL("http://translate.yandex.com/");
        }
    }
}